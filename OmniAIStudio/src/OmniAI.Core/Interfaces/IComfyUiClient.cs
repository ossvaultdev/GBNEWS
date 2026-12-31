using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

public interface IComfyUiClient
{
    Task<ComfyServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>The image models installed in ComfyUI.</summary>
    Task<IReadOnlyList<string>> GetCheckpointsAsync(CancellationToken cancellationToken = default);

    Task<ComfyPromptResult> QueuePromptAsync(
        ComfyPromptRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Null while the task waits or runs.</summary>
    Task<ComfyOutcome?> GetOutcomeAsync(string promptId, CancellationToken cancellationToken = default);

    Task<byte[]> DownloadImageAsync(ComfyImage image, CancellationToken cancellationToken = default);

    Task CancelAsync(string promptId, CancellationToken cancellationToken = default);
}
