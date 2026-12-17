using System.Net.Http.Json;
using System.Text.Json.Serialization;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;

namespace OmniAI.Engines.Clients;

public sealed class OllamaClient(HttpClient httpClient) : IOllamaClient
{
    public async Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetFromJsonAsync<OllamaTagsResponse>(
            "api/tags",
            cancellationToken);

        return response?.Models
            .Select(model => new OllamaModelInfo(model.Name, model.Size, model.ModifiedAt))
            .ToArray()
            ?? [];
    }

    public async Task<OllamaGenerationResult> GenerateAsync(
        OllamaGenerationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Model);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Prompt);

        using var response = await httpClient.PostAsJsonAsync(
            "api/generate",
            new { request.Model, request.Prompt, stream = false },
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(
            cancellationToken);
        if (result is null)
        {
            throw new InvalidDataException("Ollama a renvoyé une réponse vide.");
        }

        return new OllamaGenerationResult(result.Model, result.Response, result.Done);
    }

    private sealed record OllamaTagsResponse(
        [property: JsonPropertyName("models")] OllamaModelResponse[] Models);

    private sealed record OllamaModelResponse(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("size")] long Size,
        [property: JsonPropertyName("modified_at")] DateTimeOffset? ModifiedAt);

    private sealed record OllamaGenerateResponse(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("response")] string Response,
        [property: JsonPropertyName("done")] bool Done);
}
