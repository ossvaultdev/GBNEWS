using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

public interface IComfyUiClient
{
    Task<ComfyPromptResult> QueuePromptAsync(
        ComfyPromptRequest request,
        CancellationToken cancellationToken = default);
}
