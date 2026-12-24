using OmniAI.Core.DTOs;
using OmniAI.Data.Services;
using Microsoft.Data.Sqlite;

namespace OmniAI.Data.Tests;

public sealed class ProjectWorkspaceServiceTests : IDisposable
{
    private readonly string _temporaryRoot = Path.Combine(
        Path.GetTempPath(),
        $"omniai-tests-{Guid.NewGuid():N}");

    [Fact]
    public async Task CreateProject_CreatesDatabaseAndCategorizedDataLake()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);

        var project = await service.CreateProjectAsync(new CreateProjectRequest("Research project"));

        Assert.True(File.Exists(Path.Combine(project.RootPath, "project.sqlite3")));
        Assert.True(Directory.Exists(project.DataLake.DatasetsPath));
        Assert.True(Directory.Exists(project.DataLake.CheckpointsPath));
        Assert.True(Directory.Exists(project.DataLake.OutputsPath));
        foreach (var family in new[] { "llm", "vision", "audio", "image-video", "embeddings", "other" })
        {
            Assert.True(Directory.Exists(Path.Combine(project.DataLake.RawModelsPath, family)));
        }
    }

    [Fact]
    public async Task OpenProject_ListsProjectAndReadsMetadataFromSqlite()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);
        var created = await service.CreateProjectAsync(new CreateProjectRequest("Research project"));

        var opened = await service.OpenProjectAsync(created.RootPath);
        var projects = await service.GetProjectsAsync();

        Assert.Equal(created.Id, opened.Id);
        Assert.Equal("Research project", opened.Name);
        Assert.Contains(projects, project => project.Id == created.Id);
    }

    [Fact]
    public async Task ImportDataset_CopiesFileIntoTheActiveProject()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);
        var project = await service.CreateProjectAsync(new CreateProjectRequest("Dataset project"));
        var sourcePath = Path.Combine(_temporaryRoot, "corpus.txt");
        await File.WriteAllTextAsync(sourcePath, "sample corpus");

        var imported = await service.ImportDatasetAsync(project, sourcePath);
        var files = await service.GetFilesAsync(project, "datasets");

        Assert.Equal("sample corpus", await File.ReadAllTextAsync(imported.FullPath));
        Assert.Contains(files, file => file.FullPath == imported.FullPath);
        Assert.Equal("sample corpus", await File.ReadAllTextAsync(sourcePath));
    }

    [Fact]
    public async Task OpenProject_RejectsFolderWithoutProjectDatabase()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);
        Directory.CreateDirectory(_temporaryRoot);

        await Assert.ThrowsAsync<FileNotFoundException>(
            () => service.OpenProjectAsync(_temporaryRoot));
    }

    [Fact]
    public async Task GetProjects_IgnoresAnUnreadableProject()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);
        var created = await service.CreateProjectAsync(new CreateProjectRequest("Valid project"));
        var damaged = Directory.CreateDirectory(Path.Combine(_temporaryRoot, "damaged")).FullName;
        await File.WriteAllTextAsync(Path.Combine(damaged, "project.sqlite3"), new string('x', 5000));

        var projects = await service.GetProjectsAsync();

        Assert.Equal(created.Id, Assert.Single(projects).Id);
    }

    [Fact]
    public async Task Projects_AreNotLockedAfterUse()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);
        var project = await service.CreateProjectAsync(new CreateProjectRequest("Project"));
        await service.GetProjectsAsync();
        await service.OpenProjectAsync(project.RootPath);

        Directory.Delete(project.RootPath, recursive: true);

        Assert.False(Directory.Exists(project.RootPath));
    }

    [Fact]
    public async Task GetFiles_HidesUnfinishedDownloads()
    {
        var service = new ProjectWorkspaceService(_temporaryRoot);
        var project = await service.CreateProjectAsync(new CreateProjectRequest("Project"));
        var folder = Path.Combine(project.DataLake.RawModelsPath, "llm");
        await File.WriteAllTextAsync(Path.Combine(folder, "ready.gguf"), "model");
        await File.WriteAllTextAsync(Path.Combine(folder, "other.gguf.partial"), "partial");

        var files = await service.GetFilesAsync(project, "raw_models");

        Assert.Equal("ready.gguf", Assert.Single(files).Name);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_temporaryRoot))
        {
            Directory.Delete(_temporaryRoot, recursive: true);
        }
    }
}
