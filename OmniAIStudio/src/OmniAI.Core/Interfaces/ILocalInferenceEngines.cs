using OmniAI.Core.DTOs;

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
    Task<TranscriptionResult> TranscribeAsync(
        string modelPath,
        string audioPath,
        TranscriptionOptions? options = null,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}

/// <param name="Type">The kind of its numbers, such as Float or Int64.</param>
/// <param name="Shape">Its sizes; -1 for a size that can change.</param>
public sealed record OnnxValue(string Name, string Type, IReadOnlyList<int> Shape);

public sealed record OnnxModelInfo(IReadOnlyList<OnnxValue> Inputs, IReadOnlyList<OnnxValue> Outputs, bool ReadsText);

public interface IOnnxInferenceEngine
{
    Task<OnnxModelInfo> DescribeAsync(string modelPath, CancellationToken cancellationToken = default);

    /// <param name="question">A text for a model made by this program, otherwise its numbers.</param>
    Task<string> AskAsync(string modelPath, string question, CancellationToken cancellationToken = default);
}
