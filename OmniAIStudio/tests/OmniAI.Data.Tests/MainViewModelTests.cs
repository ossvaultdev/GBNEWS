using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Images;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Settings;
using OmniAI.Data.Services;
using OmniAI.Desktop.ViewModels;
using OmniAI.Desktop.Views;
using OmniAI.Engines.Creation;
using OmniAI.Engines.Services;

namespace OmniAI.Data.Tests;

public sealed class MainViewModelTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"omniai-tests-{Guid.NewGuid():N}");
    private readonly ProjectWorkspaceService _workspace;
    private readonly FakeEngines _engines = new();
    private readonly CreationServer _server;
    private readonly MainViewModel _viewModel;

    public MainViewModelTests()
    {
        _workspace = new ProjectWorkspaceService(_root);
        _server = new CreationServer(new CreationRunner(_engines, new OnnxInferenceEngine()));
        _viewModel = new MainViewModel(_workspace, _engines, _engines, _engines, _engines, _engines, _engines, new CreationRunner(_engines, new OnnxInferenceEngine()), _server, new StudioSettings())
        {
            ComfyPollInterval = TimeSpan.FromMilliseconds(5)
        };
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<OmniAI.Desktop.App>()
        .UseSkia()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
        .WithInterFont();

    /// <summary>Every text of the sections and of the windows can be read. With OMNIAI_IMAGES, their pictures are written there.</summary>
    [Fact]
    public async Task EveryText_CanBeRead()
    {
        var project = await CreateProjectAsync("Customer analysis");
        // Not disposed: the end of this test runs on its thread, which cannot wait for itself.
        var session = HeadlessUnitTestSession.StartNew(typeof(MainViewModelTests));
        await session.Dispatch(async () =>
        {
            var pale = new SortedSet<string>();
            // Without the constructor of the program: closing the window would save the settings of this user.
            var window = new MainWindow { DataContext = _viewModel, Width = 1400, Height = 900 };
            window.Show();
            await _viewModel.LoadProjectsCommand.ExecuteAsync(null);
            Look(window, "start");
            _viewModel.SelectedProject = _viewModel.Projects.First(item => item.Id == project.Id);
            await _viewModel.RefreshOllamaModelsCommand.ExecuteAsync(null);
            var tabs = window.GetVisualDescendants().OfType<TabControl>().First();
            for (var i = 0; i < tabs.ItemCount; i++)
            {
                tabs.SelectedIndex = i;
                Look(window, $"section-{i + 1}");
            }

            foreach (var dialog in new Window[] { new CatalogWindow { DataContext = _viewModel }, new ConfigurationWindow { DataContext = _viewModel } })
            {
                dialog.Show();
                Look(dialog, dialog.GetType().Name);
                dialog.Close();
            }

            window.Close();
            Assert.True(pale.Count == 0, string.Join('\n', pale));
            return true;

            void Look(Window shown, string place)
            {
                for (var i = 0; i < 3; i++)
                {
                    Dispatcher.UIThread.RunJobs();
                    AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                }

                pale.UnionWith(TextContrast.Look(shown, place).Pale);
                if (Environment.GetEnvironmentVariable("OMNIAI_IMAGES") is { Length: > 0 } images)
                {
                    shown.CaptureRenderedFrame()!.Save(Path.Combine(Directory.CreateDirectory(images).FullName, place + ".png"), new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
                }
            }
        }, CancellationToken.None);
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
    public async Task Picture_IsDrawnWithTheSettingsAndSavedInTheProject()
    {
        await _viewModel.QueueComfyWorkflowCommand.ExecuteAsync(null);
        Assert.Equal("Open a project first: the pictures are saved in it.", _viewModel.ErrorMessage);

        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        _viewModel.ComfyPrompt = "a lighthouse";
        _viewModel.ComfyWidth = 517;
        await _viewModel.QueueComfyWorkflowCommand.ExecuteAsync(null);

        Assert.Null(_viewModel.ErrorMessage);
        var sent = ComfyWorkflow.Read(ComfyWorkflow.Parse(_engines.LastWorkflow!));
        Assert.Equal(("a lighthouse", 512, "model.safetensors"), (sent.Prompt, sent.Width, sent.Checkpoint));
        Assert.Equal((long)_viewModel.ComfySeed, sent.Seed);
        var picture = Assert.Single(_viewModel.ComfyImages);
        // The name sent by the server must not choose the folder.
        Assert.Equal(Path.Combine(_viewModel.SelectedProject.DataLake.OutputsPath, "images"), Path.GetDirectoryName(picture));
        Assert.Equal([1, 2, 3], await File.ReadAllBytesAsync(picture));
    }

    [Fact]
    public async Task CancelledPicture_IsAlsoCancelledInComfyUi()
    {
        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        _viewModel.ComfyPrompt = "a lighthouse";
        _engines.PicturePending = int.MaxValue;
        var drawing = _viewModel.QueueComfyWorkflowCommand.ExecuteAsync(null);
        await WaitAsync(() => _engines.LastWorkflow is not null);
        _viewModel.QueueComfyWorkflowCancelCommand.Execute(null);
        await drawing;
        Assert.Equal("task", _engines.Cancelled);
        Assert.False(_viewModel.HasError);
    }

    [Fact]
    public async Task CatalogModel_IsDownloadedCheckedAndAddedToTheChat()
    {
        _viewModel.CatalogFamily = 1;
        Assert.All(_viewModel.CatalogRows, row => Assert.Equal("Microsoft", row.Model.Publisher));
        await _viewModel.DownloadCatalogModelCommand.ExecuteAsync(null);
        Assert.StartsWith("Open or create a project first", _viewModel.ErrorMessage);

        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        _engines.DownloadWorks = true;
        var model = _viewModel.SelectedCatalogRow!.Model;
        await _viewModel.DownloadCatalogModelCommand.ExecuteAsync(null);

        Assert.Null(_viewModel.ErrorMessage);
        Assert.Equal(model.Sha256, _engines.ExpectedHash);
        Assert.True(_engines.IsStarted);
        Assert.Equal(model.OllamaName, _viewModel.SelectedModel?.Name);
    }

    [Fact]
    public async Task CatalogModel_StaysInTheProjectWithoutOllama()
    {
        _engines.Program = null;
        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        _engines.DownloadWorks = true;
        await _viewModel.DownloadCatalogModelCommand.ExecuteAsync(null);
        Assert.Null(_viewModel.ErrorMessage);
        Assert.Contains("install Ollama", _viewModel.StatusMessage);
        Assert.Single(_viewModel.ModelFiles);
    }

    [Fact]
    public async Task WhisperModelOfTheCatalog_IsChosenInTheAudioTab()
    {
        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        _engines.DownloadWorks = true;
        _viewModel.CatalogFamily = 3;
        await _viewModel.DownloadCatalogModelCommand.ExecuteAsync(null);
        Assert.EndsWith("ggml-tiny.bin", _viewModel.WhisperModelPath);
        Assert.Equal("ggml-tiny.bin", _viewModel.SelectedAudioModel?.Name);

        _viewModel.AudioFilePath = Path.Combine(_root, "interview.wav");
        _viewModel.TranscriptFormat = 2;
        await _viewModel.TranscribeAudioCommand.ExecuteAsync(null);
        Assert.StartsWith("1", _viewModel.TranscriptionResult);
        Assert.Equal(
            _viewModel.TranscriptionResult,
            await File.ReadAllTextAsync(Assert.Single(Directory.GetFiles(
                Path.Combine(_viewModel.SelectedProject.DataLake.OutputsPath, "transcriptions"), "interview-*.srt"))));
        _viewModel.TranscriptFormat = 0;
        Assert.Equal("text", _viewModel.TranscriptionResult);
    }

    [Fact]
    public async Task StartOllama_ListsTheModelsOrAsksForTheInstallation()
    {
        var asked = 0;
        _viewModel.ConfigurationRequested += () => asked++;
        await _viewModel.StartOllamaCommand.ExecuteAsync(null);
        Assert.Equal((true, "llava", 0), (_viewModel.IsServerRunning, _viewModel.SelectedModel?.Name, asked));

        _engines.IsStarted = false;
        _engines.Program = null;
        await _viewModel.StartOllamaCommand.ExecuteAsync(null);
        Assert.Equal(1, asked);
        Assert.Contains("not installed", _viewModel.ErrorMessage);
    }

    [Fact]
    public void AnotherServer_NeverReceivesTheKeyOfThePreviousOne()
    {
        _viewModel.SelectedProvider = ChatProvider.All[5];
        _viewModel.ApiKey = "secret";
        _viewModel.SelectedProvider = ChatProvider.All[6];
        Assert.Equal(string.Empty, _viewModel.ApiKey);
        Assert.Equal("https://api.mistral.ai/v1", _viewModel.Settings.CompatibleAddress);
    }

    [Fact]
    public async Task Creation_GoesFromTheDataToAModelOfTheProject()
    {
        var creation = _viewModel.Creation;
        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        var file = Path.Combine(_root, "messages.csv");
        await File.WriteAllLinesAsync(file, ["Subject,Message", .. CreationTests.Messages().Select(m => $"{m.Label},{m.Text}")]);

        creation.KindIndex = 1;
        await creation.NextCommand.ExecuteAsync(null);
        await creation.NextCommand.ExecuteAsync(null);
        Assert.Equal((1, true), (creation.Step, _viewModel.HasError));
        creation.SourcePath = $"\"{file}\"";
        await creation.NextCommand.ExecuteAsync(null);
        Assert.Equal((2, "Message", "Subject"), (creation.Step, creation.TextColumn, creation.ResultColumn));
        await creation.TrainCommand.ExecuteAsync(null);
        Assert.Null(_viewModel.ErrorMessage);
        Assert.Equal(3, creation.Step);
        creation.TryText = "my printer is broken";
        await creation.TryCommand.ExecuteAsync(null);
        Assert.StartsWith("support", creation.Answer);
        creation.Name = "two words";
        await creation.SaveCommand.ExecuteAsync(null);
        Assert.True(_viewModel.HasError);
        creation.Name = "MessageSorter";
        await creation.SaveCommand.ExecuteAsync(null);
        Assert.Null(_viewModel.ErrorMessage);
        Assert.Contains("messages.csv", creation.CardPage);

        // The saved model answers, learns again, then works in a combined model.
        creation.TryModelCommand.Execute(creation.Items.Single());
        creation.TryText = "the invoice is wrong";
        await creation.TryCommand.ExecuteAsync(null);
        Assert.StartsWith("accounts", creation.Answer);
        creation.ChangeModelCommand.Execute(creation.Items.Single());
        Assert.True(creation.IsAgain);
        creation.SourcePath = file;
        await creation.TrainCommand.ExecuteAsync(null);
        await creation.SaveCommand.ExecuteAsync(null);
        Assert.Equal(2, creation.Items.Single().Card.Version);

        creation.NewModelCommand.Execute(null);
        creation.KindIndex = 7;
        creation.Step = 1;
        await creation.NextCommand.ExecuteAsync(null);
        Assert.True(_viewModel.HasError);
        creation.Combine.AddCommand.Execute("MessageSorter");
        creation.Combine.Connect(0, 1);
        creation.Combine.Connect(1, 2);
        await creation.NextCommand.ExecuteAsync(null);
        Assert.Null(_viewModel.ErrorMessage);
        creation.TryText = "my keyboard is broken";
        await creation.TryCommand.ExecuteAsync(null);
        Assert.StartsWith("support", creation.Answer);
        Assert.Contains("MessageSorter: support", creation.Answer);
        creation.Name = "Desk";
        await creation.SaveCommand.ExecuteAsync(null);

        // A model that another one uses stays.
        creation.AskDeletionCommand.Execute(creation.Items.Single(item => item.Name == "MessageSorter"));
        await creation.DeleteModelCommand.ExecuteAsync(null);
        Assert.Contains("Desk", _viewModel.ErrorMessage);
        creation.AskDeletionCommand.Execute(creation.Items.Single(item => item.Name == "Desk"));
        await creation.DeleteModelCommand.ExecuteAsync(null);
        Assert.Equal("MessageSorter", Assert.Single(creation.Items).Name);

        creation.Port = CreationTests.FreePort();
        await creation.ToggleServerCommand.ExecuteAsync(null);
        Assert.True(_server.IsRunning);
        _viewModel.SelectedProject = await CreateProjectAsync("Other");
        Assert.False(_server.IsRunning);
        Assert.Empty(creation.Items);
    }

    [Fact]
    public void Creation_KeepsItsChoicesInTheOtherLanguage()
    {
        var creation = _viewModel.Creation;

        // As the ListBox does: a new list has no selected item.
        var shown = creation.Kinds;
        creation.PropertyChanged += (_, change) =>
        {
            if (string.IsNullOrEmpty(change.PropertyName) && !ReferenceEquals(shown, creation.Kinds))
            {
                shown = creation.Kinds;
                creation.KindIndex = -1;
            }
        };
        creation.KindIndex = 3;
        creation.SourcePath = "homes.csv";
        creation.ChangeLanguage();
        Assert.Equal((3, "homes.csv", true), (creation.KindIndex, creation.SourcePath, creation.HasEffort));
    }

    [Fact]
    public async Task Specialist_IsSavedAndAddedToOllama()
    {
        var creation = _viewModel.Creation;
        _viewModel.SelectedProject = await CreateProjectAsync("Project");
        creation.KindIndex = 5;
        await creation.ListOllamaCommand.ExecuteAsync(null);
        Assert.Equal("llava", creation.Engine);
        (creation.Name, creation.Role, creation.RoleExamples) = ("BookSeller", "You sell books.", "a novel? | Yes.\nopen? | From 9.");
        await creation.AddToOllamaCommand.ExecuteAsync(null);
        Assert.Null(_viewModel.ErrorMessage);
        Assert.Equal(("bookseller", "llava", "You sell books.", 4), _engines.Specialist);
        await creation.SaveCommand.ExecuteAsync(null);
        creation.NewModelCommand.Execute(null);
        creation.ChangeModelCommand.Execute(creation.Items.Single());
        Assert.Equal("a novel? | Yes.\nopen? | From 9.", creation.RoleExamples);
        creation.RoleExamples = "no answer";
        await creation.SaveCommand.ExecuteAsync(null);
        Assert.Contains("question | answer", _viewModel.ErrorMessage);
    }

    public void Dispose()
    {
        _server.Dispose();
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

    private sealed class FakeEngines : IOllamaClient, ICompatibleChatClient, IOllamaLauncher, IComfyUiClient, IModelDownloader, ISpeechTranscriptionEngine
    {
        public Exception? Failure { get; set; }

        public OllamaGenerationRequest? LastRequest { get; private set; }

        public TaskCompletionSource<OllamaGenerationResult> Answer { get; set; } = new();

        public Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(CancellationToken cancellationToken = default) =>
            Failure is null
                ? Task.FromResult<IReadOnlyList<OllamaModelInfo>>([new OllamaModelInfo("llava", 1, null), .. Added])
                : Task.FromException<IReadOnlyList<OllamaModelInfo>>(Failure);

        public Task<OllamaGenerationResult> GenerateAsync(
            OllamaGenerationRequest request,
            CancellationToken cancellationToken = default)
        {
            LastRequest = request;
            return Answer.Task;
        }

        public List<OllamaModelInfo> Added { get; } = [];

        public string? Program { get; set; } = "ollama";

        public bool IsStarted { get; set; }

        public bool DownloadWorks { get; set; }

        public string? ExpectedHash { get; private set; }

        public string? LastWorkflow { get; private set; }

        public string? Cancelled { get; private set; }

        public int PicturePending { get; set; } = 2;

        public bool CanStop => IsStarted;

        public string? FindProgram() => Program;

        public Task StartAsync(CancellationToken cancellationToken = default)
        {
            IsStarted = true;
            return Task.CompletedTask;
        }

        public void Stop() => IsStarted = false;

        public Task<bool> IsRunningAsync(CancellationToken cancellationToken = default) => Task.FromResult(IsStarted);

        public Task PullModelAsync(string modelName, IProgress<double>? progress = null, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task ImportModelAsync(string modelName, string filePath, string sha256, CancellationToken cancellationToken = default)
        {
            Assert.True(File.Exists(filePath));
            Added.Add(new OllamaModelInfo(modelName, 1, null));
            return Task.CompletedTask;
        }

        public (string Name, string From, string Role, int Examples)? Specialist { get; private set; }

        public Task CreateSpecialistAsync(string modelName, string from, string role, IReadOnlyList<OllamaChatMessage> examples, CancellationToken cancellationToken = default)
        {
            Specialist = (modelName, from, role, examples.Count);
            Added.Add(new OllamaModelInfo(modelName, 1, null));
            return Task.CompletedTask;
        }

        public Task<ComfyServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ComfyServerInfo("1", "cpu"));

        public Task<IReadOnlyList<string>> GetCheckpointsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>(["model.safetensors"]);

        public Task<ComfyPromptResult> QueuePromptAsync(ComfyPromptRequest request, CancellationToken cancellationToken = default)
        {
            LastWorkflow = request.Workflow.GetRawText();
            return Task.FromResult(new ComfyPromptResult("task"));
        }

        public Task<ComfyOutcome?> GetOutcomeAsync(string promptId, CancellationToken cancellationToken = default) =>
            Task.FromResult(PicturePending-- > 0 ? null : new ComfyOutcome([new ComfyImage("../../picture.png", "", "output")]));

        public Task<byte[]> DownloadImageAsync(ComfyImage image, CancellationToken cancellationToken = default) =>
            Task.FromResult<byte[]>([1, 2, 3]);

        public Task CancelAsync(string promptId, CancellationToken cancellationToken = default)
        {
            Cancelled = promptId;
            return Task.CompletedTask;
        }

        public async Task<ModelDownloadResult> DownloadAsync(
            Uri source,
            string destinationDirectory,
            string fileName,
            string? expectedSha256 = null,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (!DownloadWorks)
            {
                throw Failure ?? new NotSupportedException();
            }

            ExpectedHash = expectedSha256;
            var path = Path.Combine(destinationDirectory, fileName);
            await File.WriteAllTextAsync(path, "model", cancellationToken);
            return new ModelDownloadResult(path, 5, expectedSha256!);
        }

        public Task<TranscriptionResult> TranscribeAsync(
            string modelPath,
            string audioPath,
            TranscriptionOptions? options = null,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new TranscriptionResult(
                [new TranscriptionSegment(TimeSpan.Zero, TimeSpan.FromSeconds(1.5), " text")], "en", TimeSpan.FromSeconds(2)));
    }
}
