using System.Net.Http.Json;
using System.Text.Json;

namespace MCPSoftMaker.Core.Portable;

/// <summary>Talks to a large language model run by Ollama (https://ollama.com), on this computer by default.</summary>
public sealed class OllamaChat(string model, string address = "http://127.0.0.1:11434/") : IDisposable
{
    private const int RememberedMessages = 40;
    private readonly HttpClient _client = new() { BaseAddress = new Uri(address), Timeout = Timeout.InfiniteTimeSpan };
    private readonly List<object> _messages = [];

    public string Model { get; } = model;

    /// <summary>Asks a question. The previous questions and answers of this object are remembered.</summary>
    /// <param name="imagePath">A picture, for a model that can see (multimodal), such as llava or gemma3.</param>
    public async Task<string> AskAsync(string question, string? imagePath = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);
        object message = imagePath is null
            ? new { role = "user", content = question }
            : new { role = "user", content = question, images = new[] { Convert.ToBase64String(await File.ReadAllBytesAsync(imagePath, cancellationToken)) } };
        var answer = await SendAsync(_client, "api/chat", new { model = Model, messages = _messages.Append(message).ToArray(), stream = false }, cancellationToken);
        var text = answer.GetProperty("message").GetProperty("content").GetString() ?? "";
        _messages.Add(message);
        _messages.Add(new { role = "assistant", content = text });
        if (_messages.Count > RememberedMessages) _messages.RemoveRange(0, 2);
        return text;
    }

    public void Forget() => _messages.Clear();

    /// <summary>The models installed in Ollama.</summary>
    public static async Task<IReadOnlyList<string>> ListModelsAsync(string address = "http://127.0.0.1:11434/", CancellationToken cancellationToken = default)
    {
        using var client = new HttpClient { BaseAddress = new Uri(address), Timeout = TimeSpan.FromSeconds(10) };
        var answer = await SendAsync(client, "api/tags", null, cancellationToken);
        return answer.TryGetProperty("models", out var models) && models.ValueKind == JsonValueKind.Array
            ? models.EnumerateArray().Select(m => m.GetProperty("name").GetString() ?? "").Where(n => n.Length > 0).ToArray()
            : [];
    }

    /// <summary>Downloads a model into Ollama. This can take several gigabytes.</summary>
    public static async Task InstallModelAsync(string model, string address = "http://127.0.0.1:11434/", CancellationToken cancellationToken = default)
    {
        using var client = new HttpClient { BaseAddress = new Uri(address), Timeout = Timeout.InfiniteTimeSpan };
        await SendAsync(client, "api/pull", new { model, stream = false }, cancellationToken);
    }

    public void Dispose() => _client.Dispose();

    private static async Task<JsonElement> SendAsync(HttpClient client, string path, object? body, CancellationToken cancellationToken)
    {
        try
        {
            using var response = body is null
                ? await client.GetAsync(path, cancellationToken)
                : await client.PostAsJsonAsync(path, body, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Ollama refused the request: {text}");
            return JsonSerializer.Deserialize<JsonElement>(text);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException
                                          || exception is TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new InvalidOperationException($"Ollama does not answer at {client.BaseAddress}. Start it, then try again.", exception);
        }
    }
}
