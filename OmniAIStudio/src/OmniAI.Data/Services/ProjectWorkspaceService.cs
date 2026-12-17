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
        var options = new DbContextOptionsBuilder<ProjectDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString())
            .Options;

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
