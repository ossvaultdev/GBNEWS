using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;
using OmniAI.Engines.Creation;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IProjectWorkspaceService _workspaceService;
    private readonly IOllamaClient _ollamaClient;
    private readonly ICompatibleChatClient _compatibleClient;
    private readonly IOllamaLauncher _launcher;
    private readonly IComfyUiClient _comfyUiClient;
    private readonly IModelDownloader _modelDownloader;
    private readonly ISpeechTranscriptionEngine _transcriptionEngine;

    public MainViewModel(
        IProjectWorkspaceService workspaceService,
        IOllamaClient ollamaClient,
        ICompatibleChatClient compatibleClient,
        IOllamaLauncher launcher,
        IComfyUiClient comfyUiClient,
        IModelDownloader modelDownloader,
        ISpeechTranscriptionEngine transcriptionEngine,
        CreationRunner creationRunner,
        CreationServer creationServer,
        StudioSettings settings)
    {
        _workspaceService = workspaceService;
        _ollamaClient = ollamaClient;
        _compatibleClient = compatibleClient;
        _launcher = launcher;
        _comfyUiClient = comfyUiClient;
        _modelDownloader = modelDownloader;
        _transcriptionEngine = transcriptionEngine;
        Settings = settings;
        selectedProvider = ChatProvider.Find(settings);
        Creation = new CreationViewModel(this, ollamaClient, creationRunner, creationServer);
        FilterCatalog();
        RefreshSuggestions();
    }

    public StudioSettings Settings { get; }

    /// <summary>The CREATION tab.</summary>
    public CreationViewModel Creation { get; }

    public bool IsFrench => UiText.IsFrench;

    public bool IsEnglish => !UiText.IsFrench;

    /// <summary>Changes the language at once; the views follow by themselves.</summary>
    [RelayCommand]
    private void SetLanguage(string language)
    {
        UiText.SetLanguage(language);
        Settings.Language = UiText.Language;
        SaveSettings();

        // These messages were written in the other language.
        ErrorMessage = null;
        StatusMessage = null;
        FilterCatalog();
        RefreshSuggestions();
        Replace(ModelFiles, [.. ModelFiles]);
        Replace(DatasetFiles, [.. DatasetFiles]);
        var turns = ChatHistory.ToArray();
        ChatHistory.Clear();
        foreach (var turn in turns)
        {
            ChatHistory.Add(turn);
        }

        // Every text computed here is read again. A list that receives new texts forgets its selection.
        var choices = (CatalogFamily, DatasetType, AudioLanguage, TranscriptFormat);
        OnPropertyChanged(string.Empty);
        (CatalogFamily, DatasetType, AudioLanguage, TranscriptFormat) = choices;
        Creation.ChangeLanguage();
    }

    public void SaveSettings()
    {
        try
        {
            Settings.Save();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = UiText.F("The settings cannot be saved: {0}", exception.Message);
        }
    }

    public ObservableCollection<WorkspaceProject> Projects { get; } = [];

    public ObservableCollection<ProjectFileItem> ModelFiles { get; } = [];

    public ObservableCollection<ProjectFileItem> DatasetFiles { get; } = [];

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

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public bool HasStatus => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool HasSelectedProject => SelectedProject is not null;

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));

    partial void OnStatusMessageChanged(string? value) => OnPropertyChanged(nameof(HasStatus));

    partial void OnSelectedProjectChanged(WorkspaceProject? value)
    {
        ProjectPath = value?.RootPath ?? string.Empty;
        OnPropertyChanged(nameof(HasSelectedProject));
        // The lists must never show the files of the previous project.
        ModelFiles.Clear();
        DatasetFiles.Clear();
        AudioModels.Clear();
        Collections.Clear();
        FilterCatalog();
        Creation.ChangeProject();
        if (value is not null)
        {
            _ = RunAsync(UiText.T("The files of the project cannot be read"), RefreshProjectFilesAsync);
        }
    }

    private bool CanCreateProject() =>
        !IsCreatingProject && !string.IsNullOrWhiteSpace(ProjectName);

    [RelayCommand]
    private Task LoadProjectsAsync() => RunAsync(UiText.T("The list of the projects cannot be read"), async () =>
    {
        // The active project is captured before the list is read: a refresh running in
        // parallel can reset the selection meanwhile, and it must be restored afterwards.
        var active = SelectedProject;

        var unreadable = new List<string>();
        var projects = await _workspaceService.GetProjectsAsync(unreadable);

        // Emptying the list resets the selection of the ComboBox, so the active project is restored afterwards.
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
            ? UiText.T("No project yet. Create one, or open an existing folder.")
            : UiText.F("{0} project(s) found.", Projects.Count);
        if (unreadable.Count > 0)
        {
            ErrorMessage = UiText.F("Unreadable project(s): {0}", string.Join(", ", unreadable));
        }
    });

    [RelayCommand]
    private Task OpenSelectedProjectAsync() => SelectedProject is null
        ? ShowErrorAsync(UiText.T("Choose a project in the list."))
        : OpenProjectAtPathAsync(SelectedProject.RootPath);

    [RelayCommand]
    private Task OpenProjectFromPathAsync() => string.IsNullOrWhiteSpace(ProjectPath)
        ? ShowErrorAsync(UiText.T("Give the folder of the project."))
        : OpenProjectAtPathAsync(CleanPath(ProjectPath));

    private Task OpenProjectAtPathAsync(string path) => RunAsync(UiText.T("The project cannot be opened"), async () =>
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
        StatusMessage = UiText.F("Project “{0}” opened.", project.Name);
    });

    [RelayCommand(CanExecute = nameof(CanCreateProject))]
    private async Task CreateProjectAsync()
    {
        IsCreatingProject = true;
        await RunAsync(UiText.T("The project cannot be created"), async () =>
        {
            var project = await _workspaceService.CreateProjectAsync(
                new CreateProjectRequest(ProjectName));
            Projects.Insert(0, project);
            SelectedProject = project;
            ProjectName = string.Empty;
            StatusMessage = UiText.F("Project “{0}” created and opened.", project.Name);
        });
        IsCreatingProject = false;
    }

    private int _refreshToken;

    private async Task RefreshProjectFilesAsync()
    {
        if (SelectedProject is not { } project)
        {
            return;
        }

        // Two refreshes can overlap (e.g. the one started when the project opens and the one after a
        // download). Only the most recent one may apply its file lists, so a slower, older read cannot
        // overwrite a newer one with a list taken before a file was added.
        var token = Interlocked.Increment(ref _refreshToken);
        var models = await _workspaceService.GetFilesAsync(project, "raw_models");
        var datasets = await _workspaceService.GetFilesAsync(project, "datasets");
        if (token != Volatile.Read(ref _refreshToken) || !ReferenceEquals(project, SelectedProject))
        {
            // A newer refresh has started, or another project was selected in the meantime.
            return;
        }

        Replace(ModelFiles, models);
        Replace(DatasetFiles, datasets);
        RefreshFileChoices(project);
    }

    /// <summary>The lists that depend on the files of the project.</summary>
    private void RefreshFileChoices(WorkspaceProject project)
    {
        var audioFolder = Path.Combine(project.DataLake.RawModelsPath, "audio");
        Replace(AudioModels, ModelFiles.Where(file => file.FullPath.StartsWith(audioFolder, StringComparison.OrdinalIgnoreCase)).ToArray());
        if (string.IsNullOrWhiteSpace(WhisperModelPath) && AudioModels.Count > 0)
        {
            WhisperModelPath = AudioModels[0].FullPath;
        }

        // Keep the chosen model in step with the path against the list that was just rebuilt, whatever
        // the order in which the path and the list were set.
        SelectAudioModelFromPath();

        Replace(
            Collections,
            DatasetFiles
                .Select(file => Path.GetRelativePath(project.DataLake.DatasetsPath, file.FullPath))
                .Where(path => path.Contains(Path.DirectorySeparatorChar))
                .Select(path => path[..path.IndexOf(Path.DirectorySeparatorChar)])
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray());
        OnPropertyChanged(nameof(DatasetSummary));
        FilterCatalog();
    }

    /// <summary>Opens a folder or a web page with the usual program of the computer.</summary>
    [RelayCommand]
    private void OpenOutside(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            ErrorMessage = UiText.T("Open a project first.");
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(address) { UseShellExecute = true })?.Dispose();
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            ErrorMessage = UiText.F("{0} cannot be opened: {1}", address, exception.Message);
        }
    }

    private static void Replace<T>(ObservableCollection<T> target, IReadOnlyList<T> items)
    {
        target.Clear();
        foreach (var item in items)
        {
            target.Add(item);
        }
    }

    private static int Whole(decimal value) => (int)Math.Clamp(value, int.MinValue, int.MaxValue);

    /// <summary>
    /// Runs an operation and shows its failure. Every exception is caught: one that escapes a command
    /// closes the application.
    /// </summary>
    internal async Task RunAsync(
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
            StatusMessage = UiText.T("Operation cancelled.");
        }
        catch (OperationCanceledException)
        {
            StatusMessage = null;
            ErrorMessage = UiText.F("{0}: the server took too long to answer.", failure);
        }
        catch (Exception exception)
        {
            StatusMessage = null;
            ErrorMessage = UiText.F("{0}: {1}", failure, exception.Message);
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
    internal static string CleanPath(string path) => path.Trim().Trim('"');
}
