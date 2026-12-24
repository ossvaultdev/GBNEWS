using System.Text.Json;

namespace OmniAI.Engines.Clients;

internal static class HttpErrors
{
    /// <summary>Like EnsureSuccessStatusCode, but keeps the reason given by the server.</summary>
    public static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var reason = ReadReason(await response.Content.ReadAsStringAsync(cancellationToken));
        throw new HttpRequestException(
            $"{reason ?? response.ReasonPhrase} (HTTP {(int)response.StatusCode})",
            null,
            response.StatusCode);
    }

    // Ollama sends {"error":"..."} and ComfyUI {"error":{"message":"...","details":"..."}}.
    private static string? ReadReason(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty("error", out var error))
            {
                return null;
            }

            if (error.ValueKind == JsonValueKind.String)
            {
                return error.GetString();
            }

            if (error.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var parts = new[] { "message", "details" }
                .Select(name => error.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                    ? value.GetString()
                    : null)
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToArray();
            return parts.Length == 0 ? null : string.Join(" – ", parts);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
