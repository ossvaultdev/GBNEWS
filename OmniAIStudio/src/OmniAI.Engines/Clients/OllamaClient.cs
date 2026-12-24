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
        using var response = await httpClient.GetAsync("api/tags", cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
        var tags = await response.Content.ReadFromJsonAsync<OllamaTagsResponse>(cancellationToken);

        // Ollama sends null when no model is installed.
        return tags?.Models?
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

        var messages = (request.History ?? [])
            .Select(message => new
            {
                message.Role,
                message.Content,
                message.Images
            })
            .Append(new
            {
                Role = "user",
                Content = request.Prompt,
                Images = request.Images
            })
            .ToArray();

        using var response = await httpClient.PostAsJsonAsync(
            "api/chat",
            new
            {
                request.Model,
                messages,
                stream = false
            },
            cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
            cancellationToken);
        if (result?.Message is null)
        {
            throw new InvalidDataException("Ollama a renvoyé une réponse vide.");
        }

        return new OllamaGenerationResult(result.Model, result.Message.Content, result.Done);
    }

    public async Task PullModelAsync(
        string modelName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        using var response = await httpClient.PostAsJsonAsync(
            "api/pull",
            new { model = modelName.Trim(), stream = false },
            cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
    }

    private sealed record OllamaTagsResponse(
        [property: JsonPropertyName("models")] OllamaModelResponse[]? Models);

    private sealed record OllamaModelResponse(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("size")] long Size,
        [property: JsonPropertyName("modified_at")] DateTimeOffset? ModifiedAt);

    private sealed record OllamaChatResponse(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("message")] OllamaChatMessageResponse? Message,
        [property: JsonPropertyName("done")] bool Done);

    private sealed record OllamaChatMessageResponse(
        [property: JsonPropertyName("content")] string Content);
}
