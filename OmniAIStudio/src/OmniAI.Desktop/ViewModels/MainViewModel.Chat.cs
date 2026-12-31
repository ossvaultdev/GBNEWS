using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Catalog;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel
{
    public const string OllamaDownloadPage = "https://ollama.com/download";

    public ObservableCollection<OllamaModelInfo> OllamaModels { get; } = [];

    public ObservableCollection<ChatTurn> ChatHistory { get; } = [];

    public ObservableCollection<SuggestionRow> Suggestions { get; } = [];

    /// <summary>Raised when the user must choose something in the configuration window.</summary>
    public event Action? ConfigurationRequested;

    [ObservableProperty]
    private OllamaModelInfo? selectedModel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOllama), nameof(IsCompatible), nameof(ProviderDescription), nameof(ServerState), nameof(CompatibleAddress), nameof(ApiKey))]
    private ChatProvider selectedProvider;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ServerState))]
    private bool? isServerRunning;

    [ObservableProperty]
    private string modelToPull = string.Empty;

    [ObservableProperty]
    private double pullProgress;

    [ObservableProperty]
    private string prompt = string.Empty;

    [ObservableProperty]
    private string imagePath = string.Empty;

    public bool IsOllama => SelectedProvider.IsOllama;

    public bool IsCompatible => !SelectedProvider.IsOllama;

    public string ProviderDescription => SelectedProvider.Description;

    public string CompatibleAddress
    {
        get => Settings.CompatibleAddress;
        set => Settings.CompatibleAddress = value;
    }

    public string ApiKey
    {
        get => Settings.ApiKey;
        set => Settings.ApiKey = value;
    }

    public bool CanStopOllama => _launcher.CanStop;

    public bool IsOllamaMissing => IsOllama && _launcher.FindProgram() is null;

    public string ServerState => (IsServerRunning, IsOllama && IsServerRunning != true && _launcher.FindProgram() is null) switch
    {
        (true, _) => UiText.F("{0} is running", SelectedProvider.Name),
        (_, true) => UiText.T("Ollama is not installed"),
        (false, _) => UiText.F("{0} does not answer", SelectedProvider.Name),
        _ => UiText.F("{0} was not checked yet", SelectedProvider.Name)
    };

    private IChatClient ChatServer => IsOllama ? _ollamaClient : _compatibleClient;

    private string ServerFailure => IsOllama
        ? UiText.T("Ollama does not answer. Press START OLLAMA")
        : UiText.F("{0} does not answer. Start its local server and check the address", SelectedProvider.Name);

    partial void OnSelectedProviderChanged(ChatProvider value)
    {
        Settings.ChatProvider = value.IsOllama ? StudioSettings.OllamaProvider : StudioSettings.CompatibleProvider;
        if (!value.IsOllama)
        {
            Settings.CompatibleAddress = value.Address;
            // The key of a service must never be sent to another one.
            Settings.ApiKey = string.Empty;
        }

        OllamaModels.Clear();
        SelectedModel = null;
        IsServerRunning = null;
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task StartOllamaAsync(CancellationToken cancellationToken)
    {
        if (IsOllamaMissing && !await _ollamaClient.IsRunningAsync(cancellationToken))
        {
            RefreshServerState(false);
            ErrorMessage = UiText.T("Ollama is not installed on this computer. Install it from the configuration window, then press START OLLAMA.");
            ConfigurationRequested?.Invoke();
            return;
        }

        await RunAsync(UiText.T("Ollama cannot be started"), async () =>
        {
            StatusMessage = UiText.T("Starting Ollama…");
            await _launcher.StartAsync(cancellationToken);
            await LoadOllamaModelsAsync();
            if (OllamaModels.Count == 0)
            {
                StatusMessage = UiText.T("Ollama is running, without any model yet. Install one from the configuration window.");
                ConfigurationRequested?.Invoke();
            }
        }, cancellationToken);
        RefreshServerState(ErrorMessage is null);
    }

    [RelayCommand]
    private void StopOllama()
    {
        SendPromptCancelCommand.Execute(null);
        _launcher.Stop();
        OllamaModels.Clear();
        SelectedModel = null;
        RefreshServerState(false);
        StatusMessage = UiText.T("Ollama stopped.");
    }

    private void RefreshServerState(bool running)
    {
        IsServerRunning = running;
        OnPropertyChanged(nameof(ServerState));
        OnPropertyChanged(nameof(CanStopOllama));
        OnPropertyChanged(nameof(IsOllamaMissing));
    }

    [RelayCommand]
    private async Task RefreshOllamaModelsAsync()
    {
        await RunAsync(ServerFailure, LoadOllamaModelsAsync);
        RefreshServerState(ErrorMessage is null);
    }

    private async Task LoadOllamaModelsAsync()
    {
        var models = await ChatServer.GetModelsAsync();
        var selectedModelName = SelectedModel?.Name;
        Replace(OllamaModels, models);
        SelectedModel = OllamaModels.FirstOrDefault(model => model.Name == selectedModelName)
            ?? OllamaModels.FirstOrDefault();
        RefreshSuggestions();
        StatusMessage = UiText.F("{0} model(s) available in {1}.", OllamaModels.Count, SelectedProvider.Name);
    }

    private void RefreshSuggestions() => Replace(
        Suggestions,
        ModelCatalog.Ollama
            .Select(model => new SuggestionRow(
                model.Name,
                model.Publisher,
                UiText.T(model.Description),
                // Ollama adds ":latest" to a name without version.
                IsOllama && OllamaModels.Any(installed =>
                    installed.Name == model.Name || installed.Name == model.Name + ":latest")))
            .ToArray());

    [RelayCommand]
    private Task InstallSuggestionAsync(string name)
    {
        ModelToPull = name;
        return PullOllamaModelCommand.ExecuteAsync(null);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task PullOllamaModelAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ModelToPull))
        {
            return ShowErrorAsync(UiText.T("Type the name of an Ollama model, for example phi4-mini."));
        }

        return RunAsync(UiText.T("Ollama could not install the model"), async () =>
        {
            var modelName = ModelToPull.Trim();
            PullProgress = 0;
            StatusMessage = UiText.F("Ollama installs “{0}”…", modelName);
            await _ollamaClient.PullModelAsync(
                modelName, new Progress<double>(value => PullProgress = value * 100), cancellationToken);
            ModelToPull = string.Empty;
            if (IsOllama)
            {
                await LoadOllamaModelsAsync();
                SelectModel(modelName);
            }

            StatusMessage = UiText.F("“{0}” is installed and ready in the chat.", modelName);
        }, cancellationToken);
    }

    private void SelectModel(string name) =>
        SelectedModel = OllamaModels.FirstOrDefault(model => model.Name == name || model.Name == name + ":latest")
            ?? SelectedModel;

    [RelayCommand(IncludeCancelCommand = true)]
    private Task SendPromptAsync(CancellationToken cancellationToken)
    {
        if (SelectedModel is not { } model)
        {
            return ShowErrorAsync(UiText.T("Press START OLLAMA or REFRESH, then choose a model."));
        }

        if (string.IsNullOrWhiteSpace(Prompt))
        {
            return ShowErrorAsync(UiText.T("Type a question or an instruction."));
        }

        // The fields can be edited while the answer is being generated.
        var prompt = Prompt;
        var imagePath = ImagePath;
        var options = new ChatOptions(
            Settings.SystemPrompt,
            (double)Settings.Temperature,
            (double)Settings.TopP,
            Whole(Settings.ContextLength),
            Whole(Settings.MaximumTokens));
        return RunAsync(UiText.T("The model could not answer"), async () =>
        {
            var images = string.IsNullOrWhiteSpace(imagePath)
                ? null
                : new[] { await ReadImageAsync(CleanPath(imagePath), cancellationToken) };
            StatusMessage = UiText.T("The model is writing…");
            var history = ChatHistory
                .Select(turn => new OllamaChatMessage(turn.Role, turn.Content, turn.Images))
                .ToArray();
            var result = await ChatServer.GenerateAsync(
                new OllamaGenerationRequest(model.Name, prompt, images, history, options),
                cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            ChatHistory.Add(new ChatTurn("user", prompt, images));
            ChatHistory.Add(new ChatTurn("assistant", result.Response));
            if (Prompt == prompt)
            {
                Prompt = string.Empty;
            }

            if (ImagePath == imagePath)
            {
                // The image stays in the conversation: it must not be sent again with each message.
                ImagePath = string.Empty;
            }

            StatusMessage = UiText.F("Answer written by {0}.", result.Model);
        }, cancellationToken);
    }

    private static async Task<string> ReadImageAsync(string path, CancellationToken cancellationToken)
    {
        var image = new FileInfo(path);
        if (!image.Exists)
        {
            throw new FileNotFoundException(UiText.T("The image file does not exist."));
        }

        if (image.Length > 20 * 1024 * 1024)
        {
            throw new IOException(UiText.T("The image is larger than 20 MB."));
        }

        return Convert.ToBase64String(await File.ReadAllBytesAsync(path, cancellationToken));
    }

    [RelayCommand]
    private void ClearChat()
    {
        // An answer still being generated belongs to the erased conversation.
        SendPromptCancelCommand.Execute(null);
        ChatHistory.Clear();
        ErrorMessage = null;
        StatusMessage = UiText.T("Conversation erased.");
    }
}
