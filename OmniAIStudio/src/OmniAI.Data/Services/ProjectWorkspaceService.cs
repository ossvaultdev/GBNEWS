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

    public async Task<IReadOnlyList<WorkspaceProject>> GetProjectsAsync(
        CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(_projectsRoot))
        {
            return [];
        }

        var projects = new List<WorkspaceProject>();
        foreach (var projectDirectory in Directory.EnumerateDirectories(_projectsRoot))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var rootPath = projectDirectory;
            var databasePath = Path.Combine(rootPath, "project.sqlite3");
            if (!File.Exists(databasePath))
            {
                continue;
            }

            var options = CreateDatabaseOptions(databasePath);
            await using var database = new ProjectDbContext(options);
            var metadata = await database.ProjectMetadata
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);
            if (metadata is null ||
                !Guid.TryParseExact(metadata.ProjectId, "N", out var projectId))
            {
                continue;
            }

            projects.Add(CreateWorkspaceProject(
                projectId,
                metadata.Name,
                rootPath,
                metadata.CreatedAtUtc));
        }

        return projects.OrderByDescending(project => project.CreatedAtUtc).ToArray();
    }

    public async Task<WorkspaceProject> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default)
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

        Directory.CreateDirectory(rootPath);
        foreach (var family in ModelFamilies)
        {
            Directory.CreateDirectory(Path.Combine(dataLakePath, "raw_models", family));
        }

        foreach (var folder in DataLakeFolders)
        {
            Directory.CreateDirectory(Path.Combine(dataLakePath, folder));
        }

        var createdAtUtc = DateTimeOffset.UtcNow;
        var databasePath = Path.Combine(rootPath, "project.sqlite3");
        var options = CreateDatabaseOptions(databasePath);

        try
        {
            await using var database = new ProjectDbContext(options);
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
        catch (Exception exception) when (exception is DbUpdateException or SqliteException)
        {
            throw new ProjectWorkspaceException(
                $"Impossible d'initialiser la base SQLite du projet « {name} ».",
                exception);
        }

        return CreateWorkspaceProject(projectId, name, rootPath, createdAtUtc);
    }

    public async Task<WorkspaceProject> OpenProjectAsync(
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectPath);
        var rootPath = Path.GetFullPath(projectPath.Trim());
        var databasePath = Path.Combine(rootPath, "project.sqlite3");
        if (!File.Exists(databasePath))
        {
            throw new FileNotFoundException("Ce dossier ne contient pas de projet OmniAI Studio.", databasePath);
        }

        await using var database = new ProjectDbContext(CreateDatabaseOptions(databasePath));
        var metadata = await database.ProjectMetadata
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
        if (metadata is null ||
            !Guid.TryParseExact(metadata.ProjectId, "N", out var projectId))
        {
            throw new InvalidDataException("La base SQLite ne contient pas de métadonnées de projet valides.");
        }

        return CreateWorkspaceProject(projectId, metadata.Name, rootPath, metadata.CreatedAtUtc);
    }

    public Task<IReadOnlyList<ProjectFileItem>> GetFilesAsync(
        WorkspaceProject project,
        string dataLakeFolder,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        var folder = GetDataLakeFolder(project, dataLakeFolder);
        if (!Directory.Exists(folder))
        {
            return Task.FromResult<IReadOnlyList<ProjectFileItem>>([]);
        }

        var searchOption = dataLakeFolder == "raw_models"
            ? SearchOption.AllDirectories
            : SearchOption.TopDirectoryOnly;
        var files = Directory.EnumerateFiles(folder, "*", searchOption)
            .Select(path => new FileInfo(path))
            .Select(file => new ProjectFileItem(
                file.Name,
                file.FullName,
                file.Length,
                file.LastWriteTimeUtc))
            .OrderBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<ProjectFileItem>>(files);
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
        await using (var input = File.OpenRead(source))
        await using (var output = new FileStream(
            destination,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true))
        {
            await input.CopyToAsync(output, cancellationToken);
        }

        var file = new FileInfo(destination);
        return new ProjectFileItem(file.Name, file.FullName, file.Length, file.LastWriteTimeUtc);
    }

    private static DbContextOptions<ProjectDbContext> CreateDatabaseOptions(string databasePath) =>
        new DbContextOptionsBuilder<ProjectDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString())
            .Options;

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
