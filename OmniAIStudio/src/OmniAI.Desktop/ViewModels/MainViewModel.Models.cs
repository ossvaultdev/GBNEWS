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
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.ViewModels;

/// <summary>A model of the catalog, as shown in the download window.</summary>
public sealed record CatalogRow(CatalogModel Model, bool IsInProject)
{
    public string Name => Model.Name;

    public string Summary => string.Join(
        " · ", Model.Publisher, FamilyName(Model.Family), UiText.Size(Model.SizeInBytes));

    public string Description => UiText.T(Model.Description);

    public string Use => Model.Family switch
    {
        "llm" => UiText.T("Used in the Chat tab, through Ollama."),
        "audio" => UiText.T("Used in the Audio tab, without any other program."),
        _ => UiText.T("Kept in the project for your own programs.")
    };

    public string Requirements => UiText.F(
        "Licence: {0} · about {1} GB of free memory", Model.License, Model.MemoryInGigabytes.ToString("0.#", UiText.Culture));

    public string Page => Model.Page.AbsoluteUri;

    public static string FamilyName(string family) => family switch
    {
        "llm" => UiText.T("Chat"),
        "audio" => UiText.T("Speech to text"),
        "embeddings" => UiText.T("Text search"),
        _ => family
    };
}

public partial class MainViewModel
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

    public string[] ModelFamilyOptions => ModelFamilies;

    public ObservableCollection<CatalogRow> CatalogRows { get; } = [];

    public string[] CatalogFamilies =>
    [
        UiText.T("All the models"),
        "Microsoft",
        CatalogRow.FamilyName("llm"),
        CatalogRow.FamilyName("audio"),
        CatalogRow.FamilyName("embeddings")
    ];

    [ObservableProperty]
    private int catalogFamily;

    [ObservableProperty]
    private string catalogSearch = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCatalogModel), nameof(IsCatalogChatModel))]
    private CatalogRow? selectedCatalogRow;

    [ObservableProperty]
    private bool addToChat = true;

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

    public bool HasCatalogModel => SelectedCatalogRow is not null;

    public bool IsCatalogChatModel => SelectedCatalogRow?.Model.Family == "llm";

    partial void OnCatalogFamilyChanged(int value) => FilterCatalog();

    partial void OnCatalogSearchChanged(string value) => FilterCatalog();

    private void FilterCatalog()
    {
        var selected = SelectedCatalogRow?.Model;
        var words = CatalogSearch.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Replace(
            CatalogRows,
            ModelCatalog.Files
                .Where(model => CatalogFamily switch
                {
                    1 => model.Publisher == "Microsoft",
                    2 => model.Family == "llm",
                    3 => model.Family == "audio",
                    4 => model.Family == "embeddings",
                    _ => true
                })
                .Select(model => new CatalogRow(model, FindInProject(model) is not null))
                .Where(row => words.All(word =>
                    $"{row.Name} {row.Summary} {row.Description}".Contains(word, StringComparison.CurrentCultureIgnoreCase)))
                .ToArray());
        SelectedCatalogRow = CatalogRows.FirstOrDefault(row => row.Model == selected) ?? CatalogRows.FirstOrDefault();
    }

    private static string TargetFolder(WorkspaceProject project, string family) =>
        Path.Combine(project.DataLake.RawModelsPath, family);

    private string? FindInProject(CatalogModel model)
    {
        if (SelectedProject is not { } project)
        {
            return null;
        }

        var file = new FileInfo(Path.Combine(TargetFolder(project, model.Family), model.FileName));
        return file.Exists && file.Length == model.SizeInBytes ? file.FullName : null;
    }

    /// <summary>Downloads the chosen model into the project, checks it, and prepares it for the tab that uses it.</summary>
    [RelayCommand(IncludeCancelCommand = true)]
    private Task DownloadCatalogModelAsync(CancellationToken cancellationToken)
    {
        if (SelectedProject is not { } project)
        {
            return ShowErrorAsync(UiText.T("Open or create a project first, in the Projects tab: the model is stored in it."));
        }

        if (SelectedCatalogRow is not { Model: var model })
        {
            return ShowErrorAsync(UiText.T("Choose a model in the list."));
        }

        var addToChat = AddToChat && model.Family == "llm";
        return RunAsync(UiText.F("“{0}” cannot be added", model.Name), async () =>
        {
            var path = FindInProject(model);
            if (path is null)
            {
                var folder = TargetFolder(project, model.Family);
                CheckFreeSpace(folder, model.SizeInBytes);
                DownloadProgress = 0;
                StatusMessage = UiText.F("Downloading {0} ({1})…", model.Name, UiText.Size(model.SizeInBytes));
                var result = await _modelDownloader.DownloadAsync(
                    model.Source,
                    folder,
                    model.FileName,
                    model.Sha256,
                    new Progress<double>(value => DownloadProgress = value * 100),
                    cancellationToken);
                path = result.FilePath;
                await RefreshProjectFilesAsync();
            }

            if (model.Family == "audio")
            {
                WhisperModelPath = path;
                StatusMessage = UiText.F("“{0}” is in the project and chosen in the Audio tab.", model.Name);
            }
            else if (addToChat)
            {
                await AddFileToOllamaAsync(model, path, cancellationToken);
            }
            else
            {
                StatusMessage = UiText.F("“{0}” is in the project.", model.Name);
            }
        }, cancellationToken);
    }

    private async Task AddFileToOllamaAsync(CatalogModel model, string path, CancellationToken cancellationToken)
    {
        if (_launcher.FindProgram() is null && !await _ollamaClient.IsRunningAsync(cancellationToken))
        {
            StatusMessage = UiText.F(
                "“{0}” is in the project. To use it in the chat, install Ollama, then press the same button again.", model.Name);
            return;
        }

        StatusMessage = UiText.F("Adding “{0}” to Ollama…", model.Name);
        await _launcher.StartAsync(cancellationToken);
        await _ollamaClient.ImportModelAsync(model.OllamaName, path, model.Sha256, cancellationToken);
        if (!IsOllama)
        {
            SelectedProvider = ChatProvider.All[0];
        }

        await LoadOllamaModelsAsync();
        RefreshServerState(true);
        SelectModel(model.OllamaName);
        StatusMessage = UiText.F("“{0}” is in the project and chosen in the Chat tab.", model.Name);
    }

    private static void CheckFreeSpace(string folder, long needed)
    {
        long free;
        try
        {
            free = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(folder))!).AvailableFreeSpace;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
        {
            // A network folder does not tell its free space.
            return;
        }

        if (free < needed)
        {
            throw new IOException(UiText.F(
                "the disk has only {0} free, the model needs {1}.", UiText.Size(free), UiText.Size(needed)));
        }
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task DownloadModelAsync(CancellationToken cancellationToken)
    {
        if (SelectedProject is null)
        {
            return ShowErrorAsync(UiText.T("Open or create a project first, in the Projects tab: the model is stored in it."));
        }

        if (!Uri.TryCreate(ModelDownloadUrl.Trim(), UriKind.Absolute, out var source) ||
            source.Scheme is not ("http" or "https"))
        {
            return ShowErrorAsync(UiText.T("Type a valid HTTP or HTTPS address."));
        }

        var fileName = ModelDownloadFileName.Trim();
        if (fileName.Length == 0)
        {
            fileName = Path.GetFileName(source.LocalPath);
        }

        if (fileName.Length == 0 || Path.GetFileName(fileName) != fileName)
        {
            return ShowErrorAsync(UiText.T("Type a simple file name, for example model.gguf."));
        }

        if (!ModelFamilies.Contains(SelectedModelFamily, StringComparer.Ordinal))
        {
            return ShowErrorAsync(UiText.T("Choose a family of models."));
        }

        var target = TargetFolder(SelectedProject, SelectedModelFamily);
        return RunAsync(UiText.T("The download failed"), async () =>
        {
            DownloadProgress = 0;
            StatusMessage = UiText.T("Downloading the model…");
            var progress = new Progress<double>(value => DownloadProgress = value * 100);
            var result = await _modelDownloader.DownloadAsync(
                source,
                target,
                fileName,
                string.IsNullOrWhiteSpace(ExpectedSha256) ? null : ExpectedSha256,
                progress,
                cancellationToken);
            ModelDownloadUrl = string.Empty;
            ModelDownloadFileName = string.Empty;
            ExpectedSha256 = string.Empty;
            await RefreshProjectFilesAsync();
            StatusMessage = UiText.F("Model downloaded. SHA-256: {0}", result.Sha256);
        }, cancellationToken);
    }
}
