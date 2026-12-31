using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Engines.Clients;

public sealed class OllamaClient(HttpClient httpClient, StudioSettings settings) : IOllamaClient
{
    // Ollama writes every name in lower case; the options are named with underscores.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private Uri Address(string path) => new(StudioSettings.ServerUri(settings.OllamaAddress), path);

    public async Task<bool> IsRunningAsync(CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        try
        {
            using var response = await httpClient.GetAsync(Address("api/version"), timeout.Token);
            return response.IsSuccessStatusCode;
        }
        catch (Exception exception) when (
            exception is HttpRequestException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Address("api/tags"), cancellationToken);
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

        var messages = (request.History ?? []).Append(new OllamaChatMessage("user", request.Prompt, request.Images));
        if (!string.IsNullOrWhiteSpace(request.Options?.SystemPrompt))
        {
            messages = messages.Prepend(new OllamaChatMessage("system", request.Options.SystemPrompt));
        }

        using var response = await httpClient.PostAsJsonAsync(
            Address("api/chat"),
            new
            {
                request.Model,
                Messages = messages.ToArray(),
                Stream = false,
                Options = request.Options is not { } options ? null : new
                {
                    options.Temperature,
                    options.TopP,
                    NumCtx = options.ContextLength,
                    NumPredict = options.MaximumTokens
                }
            },
            JsonOptions,
            cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
            cancellationToken);
        if (result?.Message is null)
        {
            throw new InvalidDataException(UiText.T("The server sent an empty answer."));
        }

        return new OllamaGenerationResult(result.Model, result.Message.Content, result.Done);
    }

    public Task PullModelAsync(
        string modelName,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        return RunTaskAsync("api/pull", new { Model = modelName.Trim(), Stream = true }, progress, cancellationToken);
    }

    public async Task ImportModelAsync(
        string modelName,
        string filePath,
        string sha256,
        CancellationToken cancellationToken = default)
    {
        var digest = "sha256:" + sha256.ToLowerInvariant();
        using var question = new HttpRequestMessage(HttpMethod.Head, Address("api/blobs/" + digest));
        using var known = await httpClient.SendAsync(question, cancellationToken);
        if (known.StatusCode == HttpStatusCode.NotFound)
        {
            await using var file = File.OpenRead(filePath);
            using var content = new StreamContent(file, 1 << 20);
            using var sent = await httpClient.PostAsync(Address("api/blobs/" + digest), content, cancellationToken);
            await HttpErrors.EnsureSuccessAsync(sent, cancellationToken);
        }
        else
        {
            await HttpErrors.EnsureSuccessAsync(known, cancellationToken);
        }

        await RunTaskAsync(
            "api/create",
            new
            {
                Model = modelName,
                Files = new Dictionary<string, string> { [Path.GetFileName(filePath)] = digest },
                Stream = true
            },
            null,
            cancellationToken);
    }

    public Task CreateSpecialistAsync(
        string modelName,
        string from,
        string role,
        IReadOnlyList<OllamaChatMessage> examples,
        CancellationToken cancellationToken = default) => RunTaskAsync(
        "api/create",
        new
        {
            Model = modelName,
            From = from,
            System = role.Length > 0 ? role : null,
            Messages = examples.Count > 0 ? examples : null,
            Stream = true
        },
        null,
        cancellationToken);

    /// <summary>Follows a long task. Ollama answers 200 at once, then one line of JSON for each step.</summary>
    private async Task RunTaskAsync(
        string path, object body, IProgress<double>? progress, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Address(path))
        {
            Content = JsonContent.Create(body, body.GetType(), options: JsonOptions)
        };
        using var response = await httpClient.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);
        var finished = false;
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var step = JsonSerializer.Deserialize<OllamaStep>(line, JsonOptions);
            if (step?.Error is { } error)
            {
                throw new HttpRequestException(error);
            }

            finished = step?.Status == "success";
            // The small files that surround the model would make the bar go back to zero.
            if (step is { Total: > 10_000_000, Completed: not null })
            {
                progress?.Report((double)step.Completed.Value / step.Total.Value);
            }
        }

        if (!finished)
        {
            throw new IOException(UiText.T("Ollama stopped before the end. Try again: it resumes where it stopped."));
        }
    }

    private sealed record OllamaStep(string? Status, string? Error, long? Total, long? Completed);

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
