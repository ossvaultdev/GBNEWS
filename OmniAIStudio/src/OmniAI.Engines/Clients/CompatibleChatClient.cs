using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Engines.Clients;

/// <summary>Talks to the servers that follow the OpenAI protocol: LM Studio, Jan, llama.cpp or an online service.</summary>
public sealed class CompatibleChatClient(HttpClient httpClient, StudioSettings settings) : ICompatibleChatClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, "models");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
        var list = await response.Content.ReadFromJsonAsync<ModelList>(JsonOptions, cancellationToken);
        return list?.Data?.Select(model => new OllamaModelInfo(model.Id, 0, null)).ToArray() ?? [];
    }

    public async Task<OllamaGenerationResult> GenerateAsync(
        OllamaGenerationRequest request,
        CancellationToken cancellationToken = default)
    {
        var messages = (request.History ?? [])
            .Append(new OllamaChatMessage("user", request.Prompt, request.Images))
            .Select(message => new { message.Role, Content = Content(message) });
        if (!string.IsNullOrWhiteSpace(request.Options?.SystemPrompt))
        {
            messages = messages.Prepend(new { Role = "system", Content = (object)request.Options.SystemPrompt });
        }

        using var message = CreateRequest(HttpMethod.Post, "chat/completions");
        message.Content = JsonContent.Create(
            new
            {
                request.Model,
                Messages = messages.ToArray(),
                Stream = false,
                request.Options?.Temperature,
                request.Options?.TopP,
                MaxTokens = request.Options?.MaximumTokens
            },
            options: JsonOptions);
        using var response = await httpClient.SendAsync(message, cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<Completion>(JsonOptions, cancellationToken);
        return result?.Choices is [{ Message.Content: { } text }, ..]
            ? new OllamaGenerationResult(result.Model ?? request.Model, text, true)
            : throw new InvalidDataException(UiText.T("The server sent an empty answer."));
    }

    private static object Content(OllamaChatMessage message) => message.Images is not { Count: > 0 }
        ? message.Content
        : message.Images
            .Select(image => (object)new { Type = "image_url", ImageUrl = new { Url = $"data:{MediaType(image)};base64,{image}" } })
            .Prepend(new { Type = "text", Text = message.Content })
            .ToArray();

    // The first characters of the base64 text tell the format of the picture.
    private static string MediaType(string image) =>
        image.StartsWith("/9j/", StringComparison.Ordinal) ? "image/jpeg"
        : image.StartsWith("UklGR", StringComparison.Ordinal) ? "image/webp"
        : image.StartsWith("Qk", StringComparison.Ordinal) ? "image/bmp"
        : "image/png";

    private HttpRequestMessage CreateRequest(HttpMethod method, string path)
    {
        var address = new Uri(StudioSettings.ServerUri(settings.CompatibleAddress), path);
        var request = new HttpRequestMessage(method, address);
        if (!string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            if (address.Scheme != "https" && !address.IsLoopback)
            {
                throw new InvalidOperationException(
                    UiText.T("The key would travel unprotected: use an https:// address for a server outside this computer."));
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey.Trim());
        }

        return request;
    }

    private sealed record ModelList(ModelEntry[]? Data);

    private sealed record ModelEntry(string Id);

    private sealed record Completion(string? Model, Choice[]? Choices);

    private sealed record Choice(ChoiceMessage? Message);

    private sealed record ChoiceMessage(string? Content);
}
