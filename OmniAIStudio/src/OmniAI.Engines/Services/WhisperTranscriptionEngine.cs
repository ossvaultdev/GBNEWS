using OmniAI.Core.Interfaces;
using Whisper.net;
using Whisper.net.Wave;

namespace OmniAI.Engines.Services;

public sealed class WhisperTranscriptionEngine : ISpeechTranscriptionEngine
{
    public async Task<string> TranscribeAsync(
        string modelPath,
        string audioPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException("Le modèle Whisper est introuvable.", modelPath);
        }

        if (!File.Exists(audioPath))
        {
            throw new FileNotFoundException("Le fichier audio est introuvable.", audioPath);
        }

        try
        {
            return await Task.Run(async () =>
            {
                using var whisperFactory = WhisperFactory.FromPath(modelPath);
                // A cancelled transcription can only be released asynchronously.
                await using var processor = whisperFactory.CreateBuilder()
                    .WithLanguage("auto")
                    .Build();
                await using var audio = File.OpenRead(audioPath);
                var transcript = new System.Text.StringBuilder();
                await foreach (var segment in processor
                                   .ProcessAsync(audio, cancellationToken)
                                   .WithCancellation(cancellationToken))
                {
                    transcript.Append(segment.Text);
                }

                return transcript.ToString().Trim();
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
                "Whisper n'a pas pu charger son modèle ou traiter cet audio. Vérifiez le modèle GGML, le format WAV et les prérequis natifs.",
                exception);
        }
    }
}
