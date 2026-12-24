using System.Net.Http.Json;
using System.Text.Json.Serialization;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;

namespace OmniAI.Engines.Clients;

public sealed class ComfyUiClient(HttpClient httpClient) : IComfyUiClient
{
    public async Task<ComfyPromptResult> QueuePromptAsync(
        ComfyPromptRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "prompt",
            new { prompt = request.Workflow },
            cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ComfyPromptResponse>(
            cancellationToken);
        if (result is null || string.IsNullOrWhiteSpace(result.PromptId))
        {
            throw new InvalidDataException("ComfyUI n'a pas renvoyé d'identifiant de tâche.");
        }

        return new ComfyPromptResult(result.PromptId);
    }

    private sealed record ComfyPromptResponse(
        [property: JsonPropertyName("prompt_id")] string PromptId);
}
