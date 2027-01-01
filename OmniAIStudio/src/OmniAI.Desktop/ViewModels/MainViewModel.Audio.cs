using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.Audio;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel
{
    private static readonly string[] AudioLanguageCodes =
        ["auto", "fr", "en", "de", "it", "es", "pt", "nl", "pl", "ru", "uk", "tr", "ar", "zh", "ja", "ko"];

    private TranscriptionResult? _transcription;

    public ObservableCollection<ProjectFileItem> AudioModels { get; } = [];

    public string[] AudioLanguages =>
    [
        UiText.T("Detect automatically"), UiText.T("French"), UiText.T("English"), UiText.T("German"), UiText.T("Italian"),
        UiText.T("Spanish"), UiText.T("Portuguese"), UiText.T("Dutch"), UiText.T("Polish"), UiText.T("Russian"),
        UiText.T("Ukrainian"), UiText.T("Turkish"), UiText.T("Arabic"), UiText.T("Chinese"), UiText.T("Japanese"), UiText.T("Korean")
    ];

    public string[] TranscriptFormats =>
    [
        UiText.T("Text"), UiText.T("Text with times"), UiText.T("SRT subtitles"), UiText.T("WebVTT subtitles"), UiText.T("JSON data")
    ];

    public int ProcessorCount => Environment.ProcessorCount;

    [ObservableProperty]
    private string whisperModelPath = string.Empty;

    [ObservableProperty]
    private ProjectFileItem? selectedAudioModel;

    [ObservableProperty]
    private string audioFilePath = string.Empty;

    [ObservableProperty]
    private string audioDetails = string.Empty;

    [ObservableProperty]
    private int audioLanguage;

    [ObservableProperty]
    private bool audioTranslate;

    [ObservableProperty]
    private decimal audioThreads = Math.Max(1, Environment.ProcessorCount / 2);

    [ObservableProperty]
    private decimal audioTemperature;

    [ObservableProperty]
    private string audioPrompt = string.Empty;

    [ObservableProperty]
    private int transcriptFormat;

    [ObservableProperty]
    private bool saveTranscript = true;

    [ObservableProperty]
    private double transcriptionProgress;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasTranscriptionResult))]
    private string? transcriptionResult;

    public bool HasTranscriptionResult => !string.IsNullOrWhiteSpace(TranscriptionResult);

    private string TranscriptFormatName => TranscriptWriter.Formats[Math.Max(0, TranscriptFormat)];

    public string SuggestedTranscriptName =>
        Path.GetFileNameWithoutExtension(CleanPath(AudioFilePath)) + TranscriptWriter.Extension(TranscriptFormatName);

    partial void OnSelectedAudioModelChanged(ProjectFileItem? value)
    {
        if (value is not null)
        {
            WhisperModelPath = value.FullPath;
        }
    }

    partial void OnWhisperModelPathChanged(string value) => SelectAudioModelFromPath();

    /// <summary>Keeps the chosen audio model in step with the Whisper path, against the current list.</summary>
    private void SelectAudioModelFromPath() =>
        SelectedAudioModel = AudioModels.FirstOrDefault(
            model => string.Equals(model.FullPath, CleanPath(WhisperModelPath), StringComparison.OrdinalIgnoreCase));

    partial void OnAudioFilePathChanged(string value)
    {
        var path = CleanPath(value);
        if (!File.Exists(path))
        {
            AudioDetails = string.Empty;
            return;
        }

        try
        {
            var recording = WaveFile.Open(path);
            AudioDetails = UiText.F(
                "Duration {0} · {1} Hz · {2} channel(s) · {3} bits",
                recording.Duration.ToString(@"h\:mm\:ss"), recording.SampleRate, recording.Channels, recording.BitsPerSample);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            AudioDetails = exception.Message;
        }
    }

    partial void OnTranscriptFormatChanged(int value)
    {
        // The same transcription, without a second calculation.
        if (_transcription is not null && value >= 0)
        {
            TranscriptionResult = TranscriptWriter.Write(_transcription, TranscriptFormatName);
        }
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task TranscribeAudioAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(WhisperModelPath) || string.IsNullOrWhiteSpace(AudioFilePath))
        {
            return ShowErrorAsync(UiText.T("Choose a Whisper model and an audio file."));
        }

        var project = SelectedProject;
        var audioPath = CleanPath(AudioFilePath);
        var options = new TranscriptionOptions(
            AudioLanguageCodes[Math.Max(0, AudioLanguage)],
            AudioTranslate,
            Whole(AudioThreads),
            (double)AudioTemperature,
            AudioPrompt);
        return RunAsync(UiText.T("The transcription failed"), async () =>
        {
            StatusMessage = UiText.T("Transcribing…");
            TranscriptionResult = null;
            _transcription = null;
            TranscriptionProgress = 0;
            var result = await _transcriptionEngine.TranscribeAsync(
                CleanPath(WhisperModelPath),
                audioPath,
                options,
                new Progress<double>(value => TranscriptionProgress = value * 100),
                cancellationToken);
            TranscriptionProgress = 100;
            if (result.Text.Length == 0)
            {
                StatusMessage = UiText.T("Transcription finished: no speech was found.");
                return;
            }

            _transcription = result;
            TranscriptionResult = TranscriptWriter.Write(result, TranscriptFormatName);
            if (SaveTranscript && project is not null)
            {
                var folder = Path.Combine(project.DataLake.OutputsPath, "transcriptions");
                Directory.CreateDirectory(folder);
                var path = Path.Combine(
                    folder,
                    $"{Path.GetFileNameWithoutExtension(audioPath)}-{DateTime.Now:yyyyMMdd-HHmmss}{TranscriptWriter.Extension(TranscriptFormatName)}");
                await File.WriteAllTextAsync(path, TranscriptionResult, cancellationToken);
                StatusMessage = UiText.F("Transcription finished ({0}), saved in {1}", result.Language ?? "?", path);
            }
            else
            {
                StatusMessage = UiText.F("Transcription finished ({0}).", result.Language ?? "?");
            }
        }, cancellationToken);
    }

    public Task SaveTranscriptAsync(string path) => RunAsync(UiText.T("The transcription cannot be saved"), async () =>
    {
        await File.WriteAllTextAsync(path, TranscriptionResult);
        StatusMessage = UiText.F("Transcription saved in {0}", path);
    });
}
