using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel
{
    private static readonly string[] ImageExtensions = [".png", ".jpg", ".jpeg", ".webp", ".bmp", ".gif"];

    private static readonly string[] BinaryExtensions = [".pdf", ".docx", ".xlsx", ".zip", ".wav", ".mp3", ".mp4", ".parquet"];

    /// <summary>The filters of the "file types" list, in the order of <see cref="DatasetTypes"/>.</summary>
    private static readonly string[] TypeFilters =
    [
        "",
        ".txt;.md;.html;.htm;.xml;.log",
        ".csv;.tsv;.json;.jsonl",
        ".png;.jpg;.jpeg;.webp;.bmp;.gif",
        ".wav;.mp3;.flac;.ogg;.m4a"
    ];

    public ObservableCollection<string> Collections { get; } = [];

    public string[] DatasetTypes =>
    [
        UiText.T("Every file"),
        UiText.T("Texts"),
        UiText.T("Tables and JSON"),
        UiText.T("Images"),
        UiText.T("Sounds"),
        UiText.T("My own list")
    ];

    [ObservableProperty]
    private string datasetSourcePath = string.Empty;

    [ObservableProperty]
    private string datasetCollection = string.Empty;

    [ObservableProperty]
    private string datasetDescription = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasOwnExtensions))]
    private int datasetType;

    [ObservableProperty]
    private string datasetExtensions = string.Empty;

    [ObservableProperty]
    private bool datasetSubfolders = true;

    [ObservableProperty]
    private bool datasetSkipDuplicates = true;

    [ObservableProperty]
    private bool datasetChunk;

    [ObservableProperty]
    private decimal datasetChunkSize = 1000;

    [ObservableProperty]
    private decimal datasetChunkOverlap = 100;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DatasetTrainText))]
    private decimal datasetValidation;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DatasetTrainText))]
    private decimal datasetTest;

    [ObservableProperty]
    private double datasetProgress;

    [ObservableProperty]
    private ProjectFileItem? selectedDataset;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDatasetPreview))]
    private string? datasetPreview;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDatasetPicture))]
    private string? datasetPicture;

    public bool HasOwnExtensions => DatasetType == TypeFilters.Length;

    public bool HasDatasetPreview => DatasetPreview is not null;

    public bool HasDatasetPicture => DatasetPicture is not null;

    public string DatasetTrainText => DatasetValidation + DatasetTest == 0
        ? UiText.T("No split: every file stays together.")
        : UiText.F("Training: {0}% of the files.", 100 - DatasetValidation - DatasetTest);

    public string DatasetSummary => UiText.F(
        "{0} file(s), {1}", DatasetFiles.Count, UiText.Size(DatasetFiles.Sum(file => file.SizeInBytes)));

    [RelayCommand(IncludeCancelCommand = true)]
    private Task ImportDatasetAsync(CancellationToken cancellationToken)
    {
        if (SelectedProject is not { } project)
        {
            return ShowErrorAsync(UiText.T("Open a project first."));
        }

        if (string.IsNullOrWhiteSpace(DatasetSourcePath))
        {
            return ShowErrorAsync(UiText.T("Choose a file or a folder to import."));
        }

        var options = new DatasetImportOptions(
            CleanPath(DatasetSourcePath),
            DatasetCollection,
            DatasetDescription,
            DatasetSubfolders,
            HasOwnExtensions ? DatasetExtensions : TypeFilters[Math.Max(0, DatasetType)],
            DatasetSkipDuplicates,
            DatasetChunk,
            Whole(DatasetChunkSize),
            Whole(DatasetChunkOverlap),
            Whole(DatasetValidation),
            Whole(DatasetTest));
        return RunAsync(UiText.T("The import failed"), async () =>
        {
            DatasetProgress = 0;
            StatusMessage = UiText.T("Importing…");
            var result = await _workspaceService.ImportDatasetAsync(
                project, options, new Progress<double>(value => DatasetProgress = value * 100), cancellationToken);
            DatasetSourcePath = string.Empty;
            await RefreshProjectFilesAsync();
            StatusMessage = UiText.F(
                "{0} file(s) imported, {1} duplicate(s) ignored, {2} chunk(s) written.",
                result.Imported, result.Duplicates, result.Chunks);
        }, cancellationToken);
    }

    partial void OnSelectedDatasetChanged(ProjectFileItem? value)
    {
        DatasetPreview = null;
        DatasetPicture = null;
        if (value is not null)
        {
            _ = RunAsync(UiText.T("The file cannot be shown"), () => ShowDatasetAsync(value));
        }
    }

    private async Task ShowDatasetAsync(ProjectFileItem file)
    {
        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        if (ImageExtensions.Contains(extension))
        {
            DatasetPicture = file.FullPath;
            return;
        }

        string text;
        if (BinaryExtensions.Contains(extension))
        {
            text = UiText.T("This type of file has no preview.");
        }
        else
        {
            using var reader = new StreamReader(file.FullPath, Encoding.UTF8);
            var buffer = new char[4000];
            var length = await reader.ReadBlockAsync(buffer);
            text = new string(buffer, 0, length);
            text = text.Contains('\0')
                ? UiText.T("This type of file has no preview.")
                : length == buffer.Length ? text + "…" : text;
        }

        if (ReferenceEquals(SelectedDataset, file))
        {
            DatasetPreview = text;
        }
    }
}
