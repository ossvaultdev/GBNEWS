using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Exceptions;
using OmniAI.Core.Interfaces;
using OmniAI.Data.Entities;
using OmniAI.Data.Persistence;

namespace OmniAI.Data.Services;

public sealed class ProjectWorkspaceService : IProjectWorkspaceService
{
    private const string DatabaseFileName = "project.sqlite3";
    private const int CopyBufferSize = 1024 * 1024;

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
            throw new ArgumentException("Le nom du projet est obligatoire.", nameof(request));
        }

        var name = request.Name.Trim();
        if (name.Length is < 1 or > 80)
        {
            throw new ArgumentException("Le nom doit contenir entre 1 et 80 caractères.", nameof(request));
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
                    $"Impossible d'initialiser la base SQLite du projet « {name} ».",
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
                    : throw new FileNotFoundException("Ce dossier ne contient pas de projet OmniAI Studio.", databasePath);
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
        var searchOption = dataLakeFolder == "raw_models"
            ? SearchOption.AllDirectories
            : SearchOption.TopDirectoryOnly;
        return Task.Run<IReadOnlyList<ProjectFileItem>>(
            () => !Directory.Exists(folder)
                ? []
                : new DirectoryInfo(folder).EnumerateFiles("*", searchOption)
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

    public async Task<ProjectFileItem> ImportDatasetAsync(
        WorkspaceProject project,
        string sourcePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        var source = Path.GetFullPath(sourcePath.Trim());
        if (!File.Exists(source))
        {
            throw new FileNotFoundException("Le fichier source est introuvable.", source);
        }

        var destinationDirectory = GetDataLakeFolder(project, "datasets");
        Directory.CreateDirectory(destinationDirectory);
        var destination = Path.Combine(
            destinationDirectory,
            $"{Path.GetFileNameWithoutExtension(source)}-{Guid.NewGuid():N}{Path.GetExtension(source)}");
        try
        {
            await using var input = new FileStream(
                source, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 0, useAsync: true);
            await using var output = new FileStream(
                destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 0, useAsync: true);
            await input.CopyToAsync(output, CopyBufferSize, cancellationToken);
        }
        catch
        {
            // An incomplete copy would look like a valid dataset.
            File.Delete(destination);
            throw;
        }

        var file = new FileInfo(destination);
        return new ProjectFileItem(file.Name, file.FullName, file.Length, file.LastWriteTimeUtc);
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
            throw new InvalidDataException("La base SQLite ne contient pas de métadonnées de projet valides.");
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
            _ => throw new ArgumentException("Dossier de datalake non pris en charge.", nameof(folder))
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
