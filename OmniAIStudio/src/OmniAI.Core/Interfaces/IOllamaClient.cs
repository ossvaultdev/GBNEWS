using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

public interface IOllamaClient
{
    Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(
        CancellationToken cancellationToken = default);

    Task<OllamaGenerationResult> GenerateAsync(
        OllamaGenerationRequest request,
        CancellationToken cancellationToken = default);

    Task PullModelAsync(
        string modelName,
        CancellationToken cancellationToken = default);
}
