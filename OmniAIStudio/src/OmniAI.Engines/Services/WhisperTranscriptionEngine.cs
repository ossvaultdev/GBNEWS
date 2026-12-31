using OmniAI.Core.Audio;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using Whisper.net;
using Whisper.net.Wave;

namespace OmniAI.Engines.Services;

public sealed class WhisperTranscriptionEngine : ISpeechTranscriptionEngine
{
    public async Task<TranscriptionResult> TranscribeAsync(
        string modelPath,
        string audioPath,
        TranscriptionOptions? options = null,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        options ??= new TranscriptionOptions();
        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException(UiText.T("The Whisper model does not exist."), modelPath);
        }

        if (!File.Exists(audioPath))
        {
            throw new FileNotFoundException(UiText.T("The audio file does not exist."), audioPath);
        }

        try
        {
            return await Task.Run(async () =>
            {
                var recording = WaveFile.Open(audioPath);
                var samples = recording.ReadForWhisper(cancellationToken);
                using var whisperFactory = WhisperFactory.FromPath(modelPath);
                var builder = whisperFactory.CreateBuilder()
                    .WithLanguage(options.Language)
                    .WithTemperature((float)options.Temperature)
                    .WithProgressHandler(percent => progress?.Report(percent / 100d));
                if (options.Threads > 0)
                {
                    builder.WithThreads(options.Threads);
                }

                if (options.TranslateToEnglish)
                {
                    builder.WithTranslate();
                }

                if (!string.IsNullOrWhiteSpace(options.Prompt))
                {
                    builder.WithPrompt(options.Prompt.Trim());
                }

                // A cancelled transcription can only be released asynchronously.
                await using var processor = builder.Build();
                var segments = new List<TranscriptionSegment>();
                string? language = null;
                await foreach (var segment in processor
                                   .ProcessAsync(samples, cancellationToken)
                                   .WithCancellation(cancellationToken))
                {
                    language ??= segment.Language;
                    segments.Add(new TranscriptionSegment(segment.Start, segment.End, segment.Text));
                }

                return new TranscriptionResult(segments, language, recording.Duration);
            }, cancellationToken);
        }
        catch (Exception exception) when (
            exception is WhisperModelLoadException or
                CorruptedWaveException or
                NotSupportedWaveException or
                DllNotFoundException or
                BadImageFormatException)
        {
            throw new InvalidOperationException(
                UiText.T("Whisper could not load its model. Choose a GGML model file such as ggml-base.bin."),
                exception);
        }
    }
}
