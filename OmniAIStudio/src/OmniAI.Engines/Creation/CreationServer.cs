using System.Net;
using System.Text;
using System.Text.Json;
using OmniAI.Core.Creation;
using OmniAI.Core.Localization;

namespace OmniAI.Engines.Creation;

/// <summary>
/// Gives the created models to the other programs of this computer, and to them only.
/// GET /models lists them; POST /models/{name} with { "question": "…" } answers { "answer": "…" }.
/// </summary>
public sealed class CreationServer(CreationRunner runner) : IDisposable
{
    private const int MostBytes = 20_000_000;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private HttpListener? _listener;
    private CancellationTokenSource? _stop;

    public bool IsRunning => _listener?.IsListening == true;

    public string Address { get; private set; } = string.Empty;

    public void Start(CreationStore store, int port)
    {
        Stop();
        var address = $"http://127.0.0.1:{port}";
        var listener = new HttpListener();
        listener.Prefixes.Add(address + "/");
        try
        {
            listener.Start();
        }
        catch (HttpListenerException exception)
        {
            throw new InvalidOperationException(UiText.F("The port {0} cannot be used: {1}", port, exception.Message), exception);
        }

        (_listener, _stop, Address) = (listener, new CancellationTokenSource(), address);
        _ = ListenAsync(listener, store, _stop.Token);
    }

    public void Stop()
    {
        _stop?.Cancel();
        _stop = null;
        _listener?.Close();
        _listener = null;
    }

    public void Dispose() => Stop();

    private async Task ListenAsync(HttpListener listener, CreationStore store, CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                var context = await listener.GetContextAsync();
                _ = Task.Run(() => AnswerAsync(context, store, stop), CancellationToken.None);
            }
            catch (Exception exception) when (exception is HttpListenerException or ObjectDisposedException or InvalidOperationException)
            {
                if (!listener.IsListening)
                {
                    return;
                }
            }
        }
    }

    private async Task AnswerAsync(HttpListenerContext context, CreationStore store, CancellationToken stop)
    {
        try
        {
            var (status, body) = await ReplyAsync(context.Request, store, stop);
            var bytes = JsonSerializer.SerializeToUtf8Bytes(body, Json);
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes, stop);
            context.Response.Close();
        }
        catch (Exception exception) when (exception is HttpListenerException or ObjectDisposedException or InvalidOperationException or IOException or OperationCanceledException)
        {
            // The caller left, or the server stops.
            context.Response.Abort();
        }
    }

    private async Task<(HttpStatusCode Status, object Body)> ReplyAsync(HttpListenerRequest request, CreationStore store, CancellationToken stop)
    {
        try
        {
            var path = request.Url!.AbsolutePath.Trim('/').Split('/').Select(Uri.UnescapeDataString).ToArray();
            if (request.HttpMethod == "GET" && path is ["" or "models"])
            {
                return (HttpStatusCode.OK, store.List().Select(card => new { card.Name, card.Kind, card.Purpose, card.Version, card.Example }));
            }

            if (path is not ["models", var name])
            {
                return (HttpStatusCode.NotFound, new { error = UiText.T("Use GET /models, or POST /models/name.") });
            }

            if (request.HttpMethod != "POST")
            {
                return (HttpStatusCode.MethodNotAllowed, new { error = UiText.T("Use GET /models, or POST /models/name.") });
            }

            // A web page cannot send this type to another site without permission: the models stay private.
            if (request.ContentType?.Split(';')[0].Trim().Equals("application/json", StringComparison.OrdinalIgnoreCase) != true)
            {
                return (HttpStatusCode.UnsupportedMediaType, new { error = UiText.T("Send the question as application/json.") });
            }

            if (await ReadAsync(request, stop) is not { } content)
            {
                return (HttpStatusCode.RequestEntityTooLarge, new { error = UiText.T("The question is too long.") });
            }

            var question = JsonSerializer.Deserialize<Question>(content, Json);
            var card = store.Find(name);
            var answer = await runner.AskAsync(
                store, card, question?.Text ?? string.Empty, question?.Image is { Length: > 0 } image ? Convert.FromBase64String(image) : null, cancellationToken: stop);
            return (HttpStatusCode.OK, new { model = card.Name, answer });
        }
        catch (KeyNotFoundException exception)
        {
            return (HttpStatusCode.NotFound, new { error = exception.Message });
        }
        catch (Exception exception) when (exception is JsonException or FormatException)
        {
            return (HttpStatusCode.BadRequest, new { error = UiText.T("Send a JSON object with the field “question”.") });
        }
        catch (InvalidDataException exception)
        {
            return (HttpStatusCode.BadRequest, new { error = exception.Message });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return (HttpStatusCode.InternalServerError, new { error = exception.Message });
        }
    }

    private static async Task<byte[]?> ReadAsync(HttpListenerRequest request, CancellationToken stop)
    {
        using var content = new MemoryStream();
        var block = new byte[16_384];
        int read;
        while ((read = await request.InputStream.ReadAsync(block, stop)) > 0)
        {
            if (content.Length + read > MostBytes)
            {
                return null;
            }

            content.Write(block, 0, read);
        }

        return content.ToArray();
    }

    private sealed record Question(
        [property: System.Text.Json.Serialization.JsonPropertyName("question")] string? Text,
        string? Image);
}
