namespace OmniAI.Core.Interfaces;

public interface ILlamaInferenceEngine
{
    Task<string> GenerateAsync(
        string modelPath,
        string prompt,
        CancellationToken cancellationToken = default);
}

public interface ISpeechTranscriptionEngine
{
    Task<string> TranscribeAsync(
        string modelPath,
        string audioPath,
        CancellationToken cancellationToken = default);
}

public interface IOnnxInferenceEngine
{
    Task<IReadOnlyList<float>> RunAsync(
        string modelPath,
        string inputPath,
        CancellationToken cancellationToken = default);
}
