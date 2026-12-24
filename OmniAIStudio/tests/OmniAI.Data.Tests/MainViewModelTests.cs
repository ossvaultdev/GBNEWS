using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Data.Services;
using OmniAI.Desktop.ViewModels;

namespace OmniAI.Data.Tests;

public sealed class MainViewModelTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"omniai-tests-{Guid.NewGuid():N}");
    private readonly ProjectWorkspaceService _workspace;
    private readonly FakeEngines _engines = new();
    private readonly MainViewModel _viewModel;

    public MainViewModelTests()
    {
        _workspace = new ProjectWorkspaceService(_root);
        _viewModel = new MainViewModel(_workspace, _engines, _engines, _engines, _engines);
    }

    [Fact]
    public async Task DownloadFailure_IsShownInsteadOfCrashing()
    {
        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        _viewModel.ModelDownloadUrl = "https://example.test/model.gguf";
        _viewModel.ModelDownloadFileName = "model.gguf";
        _engines.Failure = new InvalidDataException("bad hash");

        await _viewModel.DownloadModelCommand.ExecuteAsync(null);

        Assert.Contains("bad hash", _viewModel.ErrorMessage);
        Assert.False(_viewModel.HasStatus);
    }

    [Fact]
    public async Task Timeout_IsShownInsteadOfCrashing()
    {
        _engines.Failure = new TaskCanceledException("timeout");

        await _viewModel.RefreshOllamaModelsCommand.ExecuteAsync(null);

        Assert.True(_viewModel.HasError);
    }

    [Fact]
    public async Task RefreshFailure_KeepsTheModelsAlreadyListed()
    {
        await _viewModel.RefreshOllamaModelsCommand.ExecuteAsync(null);
        _engines.Failure = new HttpRequestException("offline");

        await _viewModel.RefreshOllamaModelsCommand.ExecuteAsync(null);

        Assert.True(_viewModel.HasError);
        Assert.Equal("llava", _viewModel.SelectedModel?.Name);
    }

    [Fact]
    public async Task ReloadingProjects_KeepsTheActiveProject()
    {
        var project = await CreateProjectAsync("Project");
        await _viewModel.LoadProjectsCommand.ExecuteAsync(null);
        _viewModel.SelectedProject = _viewModel.Projects.Single();
        // The ComboBox clears its selection when the item leaves the list.
        _viewModel.Projects.CollectionChanged += (_, _) =>
        {
            if (_viewModel.SelectedProject is { } selected && !_viewModel.Projects.Contains(selected))
            {
                _viewModel.SelectedProject = null;
            }
        };

        await _viewModel.LoadProjectsCommand.ExecuteAsync(null);

        Assert.Equal(project.Id, _viewModel.SelectedProject?.Id);
    }

    [Fact]
    public async Task OpeningAProjectFromAnotherFolder_AddsItToTheList()
    {
        var other = await new ProjectWorkspaceService(Path.Combine(_root, "elsewhere"))
            .CreateProjectAsync(new CreateProjectRequest("External"));
        _viewModel.ProjectPath = other.RootPath + Path.DirectorySeparatorChar;

        await _viewModel.OpenProjectFromPathCommand.ExecuteAsync(null);
        await _viewModel.OpenProjectFromPathCommand.ExecuteAsync(null);

        Assert.Equal(other.Id, _viewModel.SelectedProject?.Id);
        Assert.Equal(_viewModel.SelectedProject, Assert.Single(_viewModel.Projects));
    }

    [Fact]
    public async Task SelectingAProject_ShowsItsOwnFiles()
    {
        var first = await CreateProjectAsync("First", "first.txt");
        var second = await CreateProjectAsync("Second", "second.txt");
        await _viewModel.LoadProjectsCommand.ExecuteAsync(null);

        _viewModel.SelectedProject = _viewModel.Projects.Single(project => project.Id == first.Id);
        _viewModel.SelectedProject = _viewModel.Projects.Single(project => project.Id == second.Id);
        await WaitAsync(() => _viewModel.DatasetFiles.Count > 0);
        await Task.Delay(100);

        Assert.StartsWith("second", Assert.Single(_viewModel.DatasetFiles).Name);
    }

    [Fact]
    public async Task Chat_RecordsWhatWasSentAndKeepsWhatIsBeingTyped()
    {
        await _viewModel.RefreshOllamaModelsCommand.ExecuteAsync(null);
        var image = Path.Combine(_root, "image.png");
        Directory.CreateDirectory(_root);
        await File.WriteAllBytesAsync(image, [1, 2, 3]);
        _viewModel.Prompt = "Question";
        _viewModel.ImagePath = $"\"{image}\"";
        _engines.Answer = new TaskCompletionSource<OllamaGenerationResult>();

        var sending = _viewModel.SendPromptCommand.ExecuteAsync(null);
        await WaitAsync(() => _engines.LastRequest is not null);
        _viewModel.Prompt = "Next question";
        _engines.Answer.SetResult(new OllamaGenerationResult("llava", "Answer", true));
        await sending;

        Assert.Null(_viewModel.ErrorMessage);
        Assert.Equal(["Question", "Answer"], _viewModel.ChatHistory.Select(turn => turn.Content));
        Assert.Equal("Next question", _viewModel.Prompt);
        // Otherwise the image would be sent again with every message.
        Assert.Equal(string.Empty, _viewModel.ImagePath);
    }

    [Fact]
    public async Task EmptyWorkflowPath_ShowsAClearMessage()
    {
        await _viewModel.QueueComfyWorkflowCommand.ExecuteAsync(null);

        Assert.Equal("Choisissez un fichier de workflow ComfyUI.", _viewModel.ErrorMessage);
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    private async Task<WorkspaceProject> CreateProjectAsync(string name, string? dataset = null)
    {
        var project = await _workspace.CreateProjectAsync(new CreateProjectRequest(name));
        if (dataset is not null)
        {
            await File.WriteAllTextAsync(Path.Combine(project.DataLake.DatasetsPath, dataset), name);
        }
        return project;
    }

    private static async Task WaitAsync(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 200 && !condition(); attempt++)
        {
            await Task.Delay(10);
        }
    }

    private sealed class FakeEngines : IOllamaClient, IComfyUiClient, IModelDownloader, ISpeechTranscriptionEngine
    {
        public Exception? Failure { get; set; }

        public OllamaGenerationRequest? LastRequest { get; private set; }

        public TaskCompletionSource<OllamaGenerationResult> Answer { get; set; } = new();

        public Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(CancellationToken cancellationToken = default) =>
            Failure is null
                ? Task.FromResult<IReadOnlyList<OllamaModelInfo>>([new OllamaModelInfo("llava", 1, null)])
                : Task.FromException<IReadOnlyList<OllamaModelInfo>>(Failure);

        public Task<OllamaGenerationResult> GenerateAsync(
            OllamaGenerationRequest request,
            CancellationToken cancellationToken = default)
        {
            LastRequest = request;
            return Answer.Task;
        }

        public Task PullModelAsync(string modelName, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<ComfyPromptResult> QueuePromptAsync(
            ComfyPromptRequest request,
            CancellationToken cancellationToken = default) => Task.FromResult(new ComfyPromptResult("id"));

        public Task<ModelDownloadResult> DownloadAsync(
            Uri source,
            string destinationDirectory,
            string fileName,
            string? expectedSha256 = null,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default) =>
            Task.FromException<ModelDownloadResult>(Failure ?? new NotSupportedException());

        public Task<string> TranscribeAsync(
            string modelPath,
            string audioPath,
            CancellationToken cancellationToken = default) => Task.FromResult("text");
    }
}
