using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Exceptions;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Data.Entities;
using OmniAI.Data.Persistence;

namespace OmniAI.Data.Services;

public sealed class ProjectWorkspaceService : IProjectWorkspaceService
{
    private const string DatabaseFileName = "project.sqlite3";

    private static readonly string[] ModelFamilies =
    [
        "llm",
        "vision",
        "audio",
        "image-video",
        "embeddings",
        "other"
    ];

    private static readonly string[] DataLakeFolders =
    [
        "datasets",
        "checkpoints",
        "outputs"
    ];

    private readonly string _projectsRoot;

    public ProjectWorkspaceService(string? projectsRoot = null)
    {
        _projectsRoot = projectsRoot
            ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "OmniAI Studio",
                "Projects");
    }

    // SQLite has no real asynchronous API: the work runs on another thread to keep the interface responsive.
    public Task<IReadOnlyList<WorkspaceProject>> GetProjectsAsync(
        ICollection<string>? unreadableProjects = null,
        CancellationToken cancellationToken = default) =>
        Task.Run<IReadOnlyList<WorkspaceProject>>(
            () =>
            {
                if (!Directory.Exists(_projectsRoot))
                {
                    return [];
                }

                var projects = new List<WorkspaceProject>();
                foreach (var rootPath in Directory.EnumerateDirectories(_projectsRoot))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (!File.Exists(Path.Combine(rootPath, DatabaseFileName)))
                    {
                        continue;
                    }

                    try
                    {
                        projects.Add(ReadProject(rootPath));
                    }
                    catch (Exception exception) when (
                        exception is SqliteException or InvalidDataException or IOException or UnauthorizedAccessException)
                    {
                        // One damaged project must not hide the others.
                        unreadableProjects?.Add(rootPath);
                    }
                }

                return projects.OrderByDescending(project => project.CreatedAtUtc).ToArray();
            },
            cancellationToken);

    public Task<WorkspaceProject> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => CreateProjectCoreAsync(request, cancellationToken), cancellationToken);

    private async Task<WorkspaceProject> CreateProjectCoreAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException(UiText.T("The project needs a name."), nameof(request));
        }

        var name = request.Name.Trim();
        if (name.Length is < 1 or > 80)
        {
            throw new ArgumentException(UiText.T("The name must have between 1 and 80 characters."), nameof(request));
        }

        var projectId = Guid.NewGuid();
        var rootPath = Path.Combine(_projectsRoot, $"{CreateDirectoryName(name)}-{projectId:N}");
        var dataLakePath = Path.Combine(rootPath, "datalake");

        var createdAtUtc = DateTimeOffset.UtcNow;
        try
        {
            foreach (var family in ModelFamilies)
            {
                Directory.CreateDirectory(Path.Combine(dataLakePath, "raw_models", family));
            }

            foreach (var folder in DataLakeFolders)
            {
                Directory.CreateDirectory(Path.Combine(dataLakePath, folder));
            }

            await using var database = new ProjectDbContext(
                CreateDatabaseOptions(Path.Combine(rootPath, DatabaseFileName)));
            await database.Database.EnsureCreatedAsync(cancellationToken);
            database.ProjectMetadata.Add(new ProjectMetadataEntity
            {
                Id = 1,
                Name = name,
                ProjectId = projectId.ToString("N"),
                CreatedAtUtc = createdAtUtc
            });
            await database.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            DeleteUnfinishedProject(rootPath);
            if (exception is DbUpdateException or SqliteException)
            {
                throw new ProjectWorkspaceException(
                    UiText.F("The SQLite database of the project “{0}” cannot be created.", name),
                    exception);
            }

            throw;
        }

        return CreateWorkspaceProject(projectId, name, rootPath, createdAtUtc);
    }

    public Task<WorkspaceProject> OpenProjectAsync(
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectPath);
        return Task.Run(
            () =>
            {
                var rootPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(projectPath.Trim()));
                var databasePath = Path.Combine(rootPath, DatabaseFileName);
                return File.Exists(databasePath)
                    ? ReadProject(rootPath)
                    : throw new FileNotFoundException(UiText.T("This folder does not hold an OmniAI Studio project."), databasePath);
            },
            cancellationToken);
    }

    public Task<IReadOnlyList<ProjectFileItem>> GetFilesAsync(
        WorkspaceProject project,
        string dataLakeFolder,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        var folder = GetDataLakeFolder(project, dataLakeFolder);
        return Task.Run<IReadOnlyList<ProjectFileItem>>(
            () => !Directory.Exists(folder)
                ? []
                : new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories)
                    .Where(file => dataLakeFolder != "raw_models" || !IsUnfinishedDownload(file.Name))
                    .Select(file => new ProjectFileItem(
                        file.Name,
                        file.FullName,
                        file.Length,
                        file.LastWriteTimeUtc))
                    .OrderBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
                    .ToArray(),
            cancellationToken);
    }

    public Task<DatasetImportResult> ImportDatasetAsync(
        WorkspaceProject project,
        DatasetImportOptions options,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(options);
        return Task.Run(
            () => new DatasetImporter(GetDataLakeFolder(project, "datasets"), options).RunAsync(progress, cancellationToken),
            cancellationToken);
    }

    private static DbContextOptions<ProjectDbContext> CreateDatabaseOptions(string databasePath) =>
        new DbContextOptionsBuilder<ProjectDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = databasePath, Pooling = false }.ToString())
            .Options;

    // Reading one row directly avoids building the whole Entity Framework model at startup.
    // Without pooling, the folder can be moved or deleted while the application is running.
    private static WorkspaceProject ReadProject(string rootPath)
    {
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(rootPath, DatabaseFileName),
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        }.ToString());
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT ProjectId, Name, CreatedAtUtc FROM ProjectMetadata ORDER BY Id LIMIT 1;";
        using var reader = command.ExecuteReader();
        if (!reader.Read()
            || !Guid.TryParseExact(reader.GetString(0), "N", out var projectId)
            || !DateTimeOffset.TryParse(
                reader.GetString(2),
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out var createdAtUtc))
        {
            throw new InvalidDataException(UiText.T("The SQLite database does not hold a valid project."));
        }

        return CreateWorkspaceProject(projectId, reader.GetString(1), rootPath, createdAtUtc);
    }

    private static bool IsUnfinishedDownload(string fileName) =>
        fileName.EndsWith(".partial", StringComparison.OrdinalIgnoreCase)
        || fileName.EndsWith(".partial.origin", StringComparison.OrdinalIgnoreCase);

    // The folder has just been created under a unique name, so it holds nothing from the user.
    private static void DeleteUnfinishedProject(string rootPath)
    {
        try
        {
            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, recursive: true);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The original error matters more.
        }
    }

    private static WorkspaceProject CreateWorkspaceProject(
        Guid projectId,
        string name,
        string rootPath,
        DateTimeOffset createdAtUtc)
    {
        var dataLakePath = Path.Combine(rootPath, "datalake");
        return new WorkspaceProject(
            projectId,
            name,
            rootPath,
            createdAtUtc,
            new ProjectDataLake(
                Path.Combine(dataLakePath, "raw_models"),
                Path.Combine(dataLakePath, "datasets"),
                Path.Combine(dataLakePath, "checkpoints"),
                Path.Combine(dataLakePath, "outputs")));
    }

    private static string GetDataLakeFolder(WorkspaceProject project, string folder) =>
        folder switch
        {
            "datasets" => project.DataLake.DatasetsPath,
            "raw_models" => project.DataLake.RawModelsPath,
            "checkpoints" => project.DataLake.CheckpointsPath,
            "outputs" => project.DataLake.OutputsPath,
            _ => throw new ArgumentException("Unknown datalake folder.", nameof(folder))
        };

    private static string CreateDirectoryName(string name)
    {
        var characters = name
            .Select(character =>
                char.IsLetterOrDigit(character) || character is '-' or '_'
                    ? char.ToLowerInvariant(character)
                    : '-')
            .ToArray();

        var directoryName = new string(characters).Trim('-');
        return string.IsNullOrWhiteSpace(directoryName) ? "project" : directoryName;
    }
}
