using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Exceptions;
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
    }

    partial void OnTranscriptionResultChanged(string? value) =>
        OnPropertyChanged(nameof(HasTranscriptionResult));

    partial void OnComfyPromptIdChanged(string? value) =>
        OnPropertyChanged(nameof(HasComfyPromptId));

    private bool CanCreateProject() =>
        !IsCreatingProject && !string.IsNullOrWhiteSpace(ProjectName);

    [RelayCommand]
    private async Task LoadProjectsAsync()
    {
        try
        {
            Projects.Clear();
            foreach (var project in await _workspaceService.GetProjectsAsync())
            {
                Projects.Add(project);
            }

            StatusMessage = Projects.Count == 0
                ? "Aucun projet enregistré. Créez-en un ou ouvrez un dossier existant."
                : $"{Projects.Count} projet(s) trouvé(s).";
            ErrorMessage = null;
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible de lire la liste des projets : {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Accès à la liste des projets refusé : {exception.Message}";
        }
        catch (Microsoft.Data.Sqlite.SqliteException exception)
        {
            ErrorMessage = $"Une base de projet est illisible : {exception.Message}";
        }
    }

    [RelayCommand]
    private async Task OpenSelectedProjectAsync()
    {
        if (SelectedProject is null)
        {
            ErrorMessage = "Sélectionnez un projet dans la liste.";
            return;
        }

        await OpenProjectAtPathAsync(SelectedProject.RootPath);
    }

    [RelayCommand]
    private async Task OpenProjectFromPathAsync()
    {
        if (string.IsNullOrWhiteSpace(ProjectPath))
        {
            ErrorMessage = "Indiquez le chemin du dossier du projet.";
            return;
        }

        await OpenProjectAtPathAsync(ProjectPath);
    }

    private async Task OpenProjectAtPathAsync(string path)
    {
        try
        {
            SelectedProject = await _workspaceService.OpenProjectAsync(path);
            await RefreshProjectFilesAsync();
            StatusMessage = $"Projet « {SelectedProject.Name} » ouvert.";
            ErrorMessage = null;
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible d'ouvrir le projet : {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Accès au projet refusé : {exception.Message}";
        }
        catch (Microsoft.Data.Sqlite.SqliteException exception)
        {
            ErrorMessage = $"La base SQLite du projet est illisible : {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
    }

    [RelayCommand(CanExecute = nameof(CanCreateProject))]
    private async Task CreateProjectAsync()
    {
        IsCreatingProject = true;
        ErrorMessage = null;
        StatusMessage = null;

        try
        {
            var project = await _workspaceService.CreateProjectAsync(
                new CreateProjectRequest(ProjectName));
            Projects.Insert(0, project);
            SelectedProject = project;
            ProjectName = string.Empty;
            await RefreshProjectFilesAsync();
            StatusMessage = $"Projet « {project.Name} » créé et ouvert.";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (ProjectWorkspaceException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible de créer le dossier du projet : {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Accès au dossier de projets refusé : {exception.Message}";
        }
        finally
        {
            IsCreatingProject = false;
        }
    }

    [RelayCommand]
    private async Task RefreshOllamaModelsAsync()
    {
        try
        {
            var selectedModelName = SelectedModel?.Name;
            OllamaModels.Clear();
            foreach (var model in await _ollamaClient.GetModelsAsync())
            {
                OllamaModels.Add(model);
            }

            SelectedModel = OllamaModels.FirstOrDefault(model => model.Name == selectedModelName)
                ?? OllamaModels.FirstOrDefault();
            StatusMessage = $"{OllamaModels.Count} modèle(s) Ollama disponible(s).";
            ErrorMessage = null;
        }
        catch (HttpRequestException exception)
        {
            ErrorMessage = $"Ollama ne répond pas. Vérifiez qu'il est lancé sur localhost:11434. {exception.Message}";
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible de lire les modèles Ollama : {exception.Message}";
        }
    }

    [RelayCommand]
    private async Task PullOllamaModelAsync()
    {
        if (string.IsNullOrWhiteSpace(ModelToPull))
        {
            ErrorMessage = "Saisissez le nom d'un modèle Ollama, par exemple llama3.2.";
            return;
        }

        try
        {
            StatusMessage = $"Téléchargement de « {ModelToPull} » par Ollama…";
            ErrorMessage = null;
            await _ollamaClient.PullModelAsync(ModelToPull);
            ModelToPull = string.Empty;
            await RefreshOllamaModelsAsync();
            if (!HasError)
            {
                StatusMessage = "Téléchargement Ollama terminé.";
            }
        }
        catch (HttpRequestException exception)
        {
            ErrorMessage = $"Ollama n'a pas pu télécharger le modèle : {exception.Message}";
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Erreur pendant le téléchargement Ollama : {exception.Message}";
        }
    }

    [RelayCommand]
    private async Task DownloadModelAsync()
    {
        if (SelectedProject is null)
        {
            ErrorMessage = "Ouvrez d'abord un projet pour choisir l'emplacement du modèle.";
            return;
        }

        if (!Uri.TryCreate(ModelDownloadUrl, UriKind.Absolute, out var source) ||
            source.Scheme is not ("http" or "https"))
        {
            ErrorMessage = "Saisissez une URL HTTP ou HTTPS valide.";
            return;
        }

        if (string.IsNullOrWhiteSpace(ModelDownloadFileName) ||
            Path.GetFileName(ModelDownloadFileName) != ModelDownloadFileName)
        {
            ErrorMessage = "Saisissez un nom de fichier simple, par exemple modele.gguf.";
            return;
        }

        if (!ModelFamilies.Contains(SelectedModelFamily, StringComparer.Ordinal))
        {
            ErrorMessage = "Choisissez une famille de modèle valide.";
            return;
        }

        var target = Path.Combine(SelectedProject.DataLake.RawModelsPath, SelectedModelFamily);
        try
        {
            DownloadProgress = 0;
            ErrorMessage = null;
            StatusMessage = "Téléchargement du modèle…";
            var progress = new Progress<double>(value => DownloadProgress = value * 100);
            var result = await _modelDownloader.DownloadAsync(
                source,
                target,
                ModelDownloadFileName,
                string.IsNullOrWhiteSpace(ExpectedSha256) ? null : ExpectedSha256,
                progress);
            StatusMessage = $"Modèle téléchargé. SHA-256 : {result.Sha256}";
            ModelDownloadUrl = string.Empty;
            ExpectedSha256 = string.Empty;
            await RefreshProjectFilesAsync();
        }
        catch (HttpRequestException exception)
        {
            ErrorMessage = $"Le téléchargement a échoué : {exception.Message}";
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible d'enregistrer le modèle : {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
    }

    [RelayCommand]
    private async Task SendPromptAsync()
    {
        if (SelectedModel is null)
        {
            ErrorMessage = "Actualisez les modèles puis sélectionnez un modèle Ollama.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Prompt))
        {
            ErrorMessage = "Saisissez une question ou une instruction.";
            return;
        }

        try
        {
            string[]? images = null;
            if (!string.IsNullOrWhiteSpace(ImagePath))
            {
                var image = Path.GetFullPath(ImagePath.Trim());
                if (!File.Exists(image))
                {
                    ErrorMessage = "Le fichier image indiqué est introuvable.";
                    return;
                }

                if (new FileInfo(image).Length > 20 * 1024 * 1024)
                {
                    ErrorMessage = "L'image dépasse la limite de 20 Mo.";
                    return;
                }

                images = [Convert.ToBase64String(await File.ReadAllBytesAsync(image))];
            }

            StatusMessage = "Génération en cours…";
            ErrorMessage = null;
            var history = ChatHistory
                .Select(turn => new OllamaChatMessage(turn.Role, turn.Content, turn.Images))
                .ToArray();
            var result = await _ollamaClient.GenerateAsync(
                new OllamaGenerationRequest(SelectedModel.Name, Prompt, images, history));
            ChatHistory.Add(new ChatTurn("user", Prompt, images));
            ChatHistory.Add(new ChatTurn("assistant", result.Response));
            Prompt = string.Empty;
            StatusMessage = $"Réponse générée par {result.Model}.";
        }
        catch (HttpRequestException exception)
        {
            ErrorMessage = $"Échec de la génération Ollama : {exception.Message}";
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible de lire le fichier image : {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
    }

    [RelayCommand]
    private void ClearChat()
    {
        ChatHistory.Clear();
        StatusMessage = "Conversation effacée.";
    }

    [RelayCommand]
    private async Task ImportDatasetAsync()
    {
        if (SelectedProject is null)
        {
            ErrorMessage = "Ouvrez d'abord un projet.";
            return;
        }

        try
        {
            var imported = await _workspaceService.ImportDatasetAsync(
                SelectedProject,
                DatasetSourcePath);
            DatasetSourcePath = string.Empty;
            DatasetFiles.Insert(0, imported);
            StatusMessage = $"Fichier importé : {imported.Name}";
            ErrorMessage = null;
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible d'importer le fichier : {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Accès au fichier refusé : {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
    }

    [RelayCommand]
    private async Task TranscribeAudioAsync()
    {
        try
        {
            StatusMessage = "Transcription audio en cours…";
            ErrorMessage = null;
            TranscriptionResult = await _transcriptionEngine.TranscribeAsync(
                WhisperModelPath,
                AudioFilePath);
            StatusMessage = "Transcription terminée.";
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible d'ouvrir le modèle Whisper ou le fichier audio : {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = $"Whisper n'a pas pu traiter ce fichier audio : {exception.Message}";
        }
    }

    [RelayCommand]
    private async Task QueueComfyWorkflowAsync()
    {
        try
        {
            var workflowPath = Path.GetFullPath(ComfyWorkflowPath.Trim());
            var workflowJson = await File.ReadAllTextAsync(workflowPath);
            using var document = JsonDocument.Parse(workflowJson);
            var result = await _comfyUiClient.QueuePromptAsync(
                new ComfyPromptRequest(document.RootElement.Clone()));
            ComfyPromptId = result.PromptId;
            StatusMessage = $"Workflow envoyé à ComfyUI. ID : {result.PromptId}";
            ErrorMessage = null;
        }
        catch (HttpRequestException exception)
        {
            ErrorMessage = $"ComfyUI ne répond pas sur localhost:8188 : {exception.Message}";
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Impossible de lire le fichier de workflow : {exception.Message}";
        }
        catch (JsonException exception)
        {
            ErrorMessage = $"Le workflow ou la réponse de ComfyUI contient un JSON invalide : {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = exception.Message;
        }
    }

    private async Task RefreshProjectFilesAsync()
    {
        if (SelectedProject is null)
        {
            return;
        }

        ModelFiles.Clear();
        DatasetFiles.Clear();
        foreach (var file in await _workspaceService.GetFilesAsync(SelectedProject, "raw_models"))
        {
            ModelFiles.Add(file);
        }

        foreach (var file in await _workspaceService.GetFilesAsync(SelectedProject, "datasets"))
        {
            DatasetFiles.Add(file);
        }
    }
}
