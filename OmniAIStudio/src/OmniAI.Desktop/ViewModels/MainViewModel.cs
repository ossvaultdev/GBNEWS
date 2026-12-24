using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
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

    private const string OllamaFailure = "Ollama ne répond pas correctement. Vérifiez qu'il est lancé sur localhost:11434";

    private readonly IProjectWorkspaceService _workspaceService;
    private readonly IOllamaClient _ollamaClient;
    private readonly IComfyUiClient _comfyUiClient;
    private readonly IModelDownloader _modelDownloader;
    private readonly ISpeechTranscriptionEngine _transcriptionEngine;

    public MainViewModel(
        IProjectWorkspaceService workspaceService,
        IOllamaClient ollamaClient,
        IComfyUiClient comfyUiClient,
        IModelDownloader modelDownloader,
        ISpeechTranscriptionEngine transcriptionEngine)
    {
        _workspaceService = workspaceService;
        _ollamaClient = ollamaClient;
        _comfyUiClient = comfyUiClient;
        _modelDownloader = modelDownloader;
        _transcriptionEngine = transcriptionEngine;
    }

    public ObservableCollection<WorkspaceProject> Projects { get; } = [];

    public ObservableCollection<OllamaModelInfo> OllamaModels { get; } = [];

    public ObservableCollection<ProjectFileItem> ModelFiles { get; } = [];

    public ObservableCollection<ProjectFileItem> DatasetFiles { get; } = [];

    public ObservableCollection<ChatTurn> ChatHistory { get; } = [];

    public string[] ModelFamilyOptions => ModelFamilies;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateProjectCommand))]
    private string projectName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateProjectCommand))]
    private bool isCreatingProject;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? statusMessage;

    [ObservableProperty]
    private string projectPath = string.Empty;

    [ObservableProperty]
    private WorkspaceProject? selectedProject;

    [ObservableProperty]
    private OllamaModelInfo? selectedModel;

    [ObservableProperty]
    private string modelToPull = string.Empty;

    [ObservableProperty]
    private string modelDownloadUrl = string.Empty;

    [ObservableProperty]
    private string modelDownloadFileName = string.Empty;

    [ObservableProperty]
    private string selectedModelFamily = "llm";

    [ObservableProperty]
    private string expectedSha256 = string.Empty;

    [ObservableProperty]
    private double downloadProgress;

    [ObservableProperty]
    private string prompt = string.Empty;

    [ObservableProperty]
    private string imagePath = string.Empty;

    [ObservableProperty]
    private string datasetSourcePath = string.Empty;

    [ObservableProperty]
    private string whisperModelPath = string.Empty;

    [ObservableProperty]
    private string audioFilePath = string.Empty;

    [ObservableProperty]
    private string? transcriptionResult;

    [ObservableProperty]
    private string comfyWorkflowPath = string.Empty;

    [ObservableProperty]
    private string? comfyPromptId;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public bool HasStatus => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool HasSelectedProject => SelectedProject is not null;

    public bool HasTranscriptionResult => !string.IsNullOrWhiteSpace(TranscriptionResult);

    public bool HasComfyPromptId => !string.IsNullOrWhiteSpace(ComfyPromptId);

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));

    partial void OnStatusMessageChanged(string? value) => OnPropertyChanged(nameof(HasStatus));

    partial void OnSelectedProjectChanged(WorkspaceProject? value)
    {
        ProjectPath = value?.RootPath ?? string.Empty;
        OnPropertyChanged(nameof(HasSelectedProject));
        // The lists must never show the files of the previous project.
        ModelFiles.Clear();
        DatasetFiles.Clear();
        if (value is not null)
        {
            _ = RunAsync("Impossible de lire les fichiers du projet", RefreshProjectFilesAsync);
        }
    }

    partial void OnTranscriptionResultChanged(string? value) =>
        OnPropertyChanged(nameof(HasTranscriptionResult));

    partial void OnComfyPromptIdChanged(string? value) =>
        OnPropertyChanged(nameof(HasComfyPromptId));

    private bool CanCreateProject() =>
        !IsCreatingProject && !string.IsNullOrWhiteSpace(ProjectName);

    [RelayCommand]
    private Task LoadProjectsAsync() => RunAsync("Impossible de lire la liste des projets", async () =>
    {
        var unreadable = new List<string>();
        var projects = await _workspaceService.GetProjectsAsync(unreadable);

        // Emptying the list resets the selection of the ComboBox, so the active project is restored afterwards.
        var active = SelectedProject;
        var listed = projects.FirstOrDefault(project => IsSameFolder(project, active));
        Projects.Clear();
        foreach (var project in projects)
        {
            Projects.Add(project);
        }

        if (active is not null)
        {
            if (listed is null)
            {
                // Opened from another folder.
                Projects.Add(active);
            }

            SelectedProject = listed ?? active;
        }

        StatusMessage = Projects.Count == 0
            ? "Aucun projet enregistré. Créez-en un ou ouvrez un dossier existant."
            : $"{Projects.Count} projet(s) trouvé(s).";
        if (unreadable.Count > 0)
        {
            ErrorMessage = $"Projet(s) illisible(s) : {string.Join(", ", unreadable)}";
        }
    });

    [RelayCommand]
    private Task OpenSelectedProjectAsync() => SelectedProject is null
        ? ShowErrorAsync("Sélectionnez un projet dans la liste.")
        : OpenProjectAtPathAsync(SelectedProject.RootPath);

    [RelayCommand]
    private Task OpenProjectFromPathAsync() => string.IsNullOrWhiteSpace(ProjectPath)
        ? ShowErrorAsync("Indiquez le chemin du dossier du projet.")
        : OpenProjectAtPathAsync(CleanPath(ProjectPath));

    private Task OpenProjectAtPathAsync(string path) => RunAsync("Impossible d'ouvrir le projet", async () =>
    {
        var opened = await _workspaceService.OpenProjectAsync(path);
        var project = Projects.FirstOrDefault(item => IsSameFolder(item, opened));
        if (project is null)
        {
            // The ComboBox rejects a selection that is not in its list.
            project = opened;
            Projects.Insert(0, project);
        }

        SelectedProject = project;
        await RefreshProjectFilesAsync();
        StatusMessage = $"Projet « {project.Name} » ouvert.";
    });

    [RelayCommand(CanExecute = nameof(CanCreateProject))]
    private async Task CreateProjectAsync()
    {
        IsCreatingProject = true;
        await RunAsync("Impossible de créer le projet", async () =>
        {
            var project = await _workspaceService.CreateProjectAsync(
                new CreateProjectRequest(ProjectName));
            Projects.Insert(0, project);
            SelectedProject = project;
            ProjectName = string.Empty;
            StatusMessage = $"Projet « {project.Name} » créé et ouvert.";
        });
        IsCreatingProject = false;
    }

    [RelayCommand]
    private Task RefreshOllamaModelsAsync() => RunAsync(OllamaFailure, LoadOllamaModelsAsync);

    private async Task LoadOllamaModelsAsync()
    {
        var models = await _ollamaClient.GetModelsAsync();
        var selectedModelName = SelectedModel?.Name;
        OllamaModels.Clear();
        foreach (var model in models)
        {
            OllamaModels.Add(model);
        }

        SelectedModel = OllamaModels.FirstOrDefault(model => model.Name == selectedModelName)
            ?? OllamaModels.FirstOrDefault();
        StatusMessage = $"{OllamaModels.Count} modèle(s) Ollama disponible(s).";
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task PullOllamaModelAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ModelToPull))
        {
            return ShowErrorAsync("Saisissez le nom d'un modèle Ollama, par exemple llama3.2.");
        }

        return RunAsync("Ollama n'a pas pu télécharger le modèle", async () =>
        {
            var modelName = ModelToPull.Trim();
            StatusMessage = $"Téléchargement de « {modelName} » par Ollama…";
            await _ollamaClient.PullModelAsync(modelName, cancellationToken);
            ModelToPull = string.Empty;
            await LoadOllamaModelsAsync();
            StatusMessage = "Téléchargement Ollama terminé.";
        }, cancellationToken);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task DownloadModelAsync(CancellationToken cancellationToken)
    {
        if (SelectedProject is null)
        {
            return ShowErrorAsync("Ouvrez d'abord un projet pour choisir l'emplacement du modèle.");
        }

        if (!Uri.TryCreate(ModelDownloadUrl.Trim(), UriKind.Absolute, out var source) ||
            source.Scheme is not ("http" or "https"))
        {
            return ShowErrorAsync("Saisissez une URL HTTP ou HTTPS valide.");
        }

        var fileName = ModelDownloadFileName.Trim();
        if (fileName.Length == 0 || Path.GetFileName(fileName) != fileName)
        {
            return ShowErrorAsync("Saisissez un nom de fichier simple, par exemple modele.gguf.");
        }

        if (!ModelFamilies.Contains(SelectedModelFamily, StringComparer.Ordinal))
        {
            return ShowErrorAsync("Choisissez une famille de modèle valide.");
        }

        var target = Path.Combine(SelectedProject.DataLake.RawModelsPath, SelectedModelFamily);
        return RunAsync("Le téléchargement a échoué", async () =>
        {
            DownloadProgress = 0;
            StatusMessage = "Téléchargement du modèle…";
            var progress = new Progress<double>(value => DownloadProgress = value * 100);
            var result = await _modelDownloader.DownloadAsync(
                source,
                target,
                fileName,
                string.IsNullOrWhiteSpace(ExpectedSha256) ? null : ExpectedSha256,
                progress,
                cancellationToken);
            ModelDownloadUrl = string.Empty;
            ExpectedSha256 = string.Empty;
            await RefreshProjectFilesAsync();
            StatusMessage = $"Modèle téléchargé. SHA-256 : {result.Sha256}";
        }, cancellationToken);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task SendPromptAsync(CancellationToken cancellationToken)
    {
        if (SelectedModel is not { } model)
        {
            return ShowErrorAsync("Actualisez les modèles puis sélectionnez un modèle Ollama.");
        }

        if (string.IsNullOrWhiteSpace(Prompt))
        {
            return ShowErrorAsync("Saisissez une question ou une instruction.");
        }

        // The fields can be edited while the answer is being generated.
        var prompt = Prompt;
        var imagePath = ImagePath;
        return RunAsync("Échec de la génération Ollama", async () =>
        {
            var images = string.IsNullOrWhiteSpace(imagePath)
                ? null
                : new[] { await ReadImageAsync(CleanPath(imagePath), cancellationToken) };
            StatusMessage = "Génération en cours…";
            var history = ChatHistory
                .Select(turn => new OllamaChatMessage(turn.Role, turn.Content, turn.Images))
                .ToArray();
            var result = await _ollamaClient.GenerateAsync(
                new OllamaGenerationRequest(model.Name, prompt, images, history),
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

            StatusMessage = $"Réponse générée par {result.Model}.";
        }, cancellationToken);
    }

    private static async Task<string> ReadImageAsync(string path, CancellationToken cancellationToken)
    {
        var image = new FileInfo(path);
        if (!image.Exists)
        {
            throw new FileNotFoundException("Le fichier image indiqué est introuvable.");
        }

        if (image.Length > 20 * 1024 * 1024)
        {
            throw new IOException("L'image dépasse la limite de 20 Mo.");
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
        StatusMessage = "Conversation effacée.";
    }

    [RelayCommand]
    private Task ImportDatasetAsync()
    {
        if (SelectedProject is not { } project)
        {
            return ShowErrorAsync("Ouvrez d'abord un projet.");
        }

        if (string.IsNullOrWhiteSpace(DatasetSourcePath))
        {
            return ShowErrorAsync("Choisissez un fichier à importer.");
        }

        return RunAsync("Impossible d'importer le fichier", async () =>
        {
            StatusMessage = "Import du fichier…";
            var imported = await _workspaceService.ImportDatasetAsync(project, CleanPath(DatasetSourcePath));
            DatasetSourcePath = string.Empty;
            await RefreshProjectFilesAsync();
            StatusMessage = $"Fichier importé : {imported.Name}";
        });
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task TranscribeAudioAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(WhisperModelPath) || string.IsNullOrWhiteSpace(AudioFilePath))
        {
            return ShowErrorAsync("Choisissez un modèle Whisper et un fichier audio.");
        }

        return RunAsync("La transcription a échoué", async () =>
        {
            StatusMessage = "Transcription audio en cours…";
            TranscriptionResult = null;
            var text = await _transcriptionEngine.TranscribeAsync(
                CleanPath(WhisperModelPath),
                CleanPath(AudioFilePath),
                cancellationToken);
            TranscriptionResult = text;
            StatusMessage = string.IsNullOrWhiteSpace(text)
                ? "Transcription terminée : aucune parole détectée."
                : "Transcription terminée.";
        }, cancellationToken);
    }

    [RelayCommand]
    private Task QueueComfyWorkflowAsync()
    {
        if (string.IsNullOrWhiteSpace(ComfyWorkflowPath))
        {
            return ShowErrorAsync("Choisissez un fichier de workflow ComfyUI.");
        }

        return RunAsync("Impossible d'envoyer le workflow à ComfyUI (localhost:8188)", async () =>
        {
            ComfyPromptId = null;
            var workflowJson = await File.ReadAllTextAsync(CleanPath(ComfyWorkflowPath));
            using var document = JsonDocument.Parse(workflowJson);
            var result = await _comfyUiClient.QueuePromptAsync(
                new ComfyPromptRequest(document.RootElement.Clone()));
            ComfyPromptId = result.PromptId;
            StatusMessage = $"Workflow envoyé à ComfyUI. ID : {result.PromptId}";
        });
    }

    private async Task RefreshProjectFilesAsync()
    {
        if (SelectedProject is not { } project)
        {
            return;
        }

        var models = await _workspaceService.GetFilesAsync(project, "raw_models");
        var datasets = await _workspaceService.GetFilesAsync(project, "datasets");
        if (!ReferenceEquals(project, SelectedProject))
        {
            // Another project was selected in the meantime.
            return;
        }

        Replace(ModelFiles, models);
        Replace(DatasetFiles, datasets);
    }

    private static void Replace(ObservableCollection<ProjectFileItem> target, IReadOnlyList<ProjectFileItem> files)
    {
        target.Clear();
        foreach (var file in files)
        {
            target.Add(file);
        }
    }

    /// <summary>
    /// Runs an operation and shows its failure. Every exception is caught: one that escapes a command
    /// closes the application.
    /// </summary>
    private async Task RunAsync(
        string failure,
        Func<Task> operation,
        CancellationToken cancellationToken = default)
    {
        ErrorMessage = null;
        try
        {
            await operation();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            StatusMessage = "Opération annulée.";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = null;
            ErrorMessage = $"{failure} : le délai d'attente est dépassé.";
        }
        catch (Exception exception)
        {
            StatusMessage = null;
            ErrorMessage = $"{failure} : {exception.Message}";
        }
    }

    private Task ShowErrorAsync(string message)
    {
        ErrorMessage = message;
        return Task.CompletedTask;
    }

    private static bool IsSameFolder(WorkspaceProject project, WorkspaceProject? other) =>
        string.Equals(project.RootPath, other?.RootPath, StringComparison.OrdinalIgnoreCase);

    // The Windows "Copy as path" command adds quotation marks.
    private static string CleanPath(string path) => path.Trim().Trim('"');
}
