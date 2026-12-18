using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.Forecasting;

public sealed class OllamaForecastClient
{
    private static readonly HttpClient HttpClient = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:11434/"),
            Timeout = TimeSpan.FromMinutes(2)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GBNEWS-LMMarketPulse/1.0");
        return client;
    }

    public async Task<IReadOnlyList<string>> GetModelsAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await HttpClient.GetAsync("api/tags", cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaTagsResponse>(
            cancellationToken: cancellationToken);
        if (result?.Models is null)
        {
            throw new InvalidOperationException("Ollama n’a pas retourné sa liste de modèles.");
        }

        return result.Models
            .Select(model => model.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .ToArray();
    }

    public async Task<IReadOnlyList<double>> ForecastAsync(
        string model,
        IReadOnlyList<double> observations,
        int horizon,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Count < 2)
        {
            throw new InvalidOperationException("Le modèle LLM nécessite au moins deux observations.");
        }

        if (horizon is < 1 or > 24)
        {
            throw new InvalidOperationException("L’horizon doit être compris entre 1 et 24.");
        }

        var values = string.Join(
            ", ",
            observations.Select(value => value.ToString("R", CultureInfo.InvariantCulture)));
        var prompt =
            $"À partir uniquement de cette série chronologique numérique ({values}), prévois exactement {horizon} valeurs suivantes. " +
            "La série est ordonnée de la plus ancienne à la plus récente. " +
            "Retourne exclusivement un objet JSON de la forme {\"forecasts\":[nombre,...]} avec exactement le nombre demandé de nombres finis.";

        using var response = await HttpClient.PostAsJsonAsync(
            "api/chat",
            new
            {
                model,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "Tu es un assistant d’analyse de séries temporelles. Réponds uniquement au format JSON demandé."
                    },
                    new { role = "user", content = prompt }
                },
                stream = false,
                format = "json",
                options = new { temperature = 0 }
            },
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
            cancellationToken: cancellationToken);
        if (string.IsNullOrWhiteSpace(result?.Message?.Content))
        {
            throw new InvalidOperationException("Ollama a retourné une prévision vide.");
        }

        using var document = JsonDocument.Parse(result.Message.Content);
        if (!document.RootElement.TryGetProperty("forecasts", out var forecasts)
            || forecasts.ValueKind != JsonValueKind.Array
            || forecasts.GetArrayLength() != horizon)
        {
            throw new InvalidOperationException(
                $"Ollama doit retourner exactement {horizon} valeurs dans le champ « forecasts ».");
        }

        var valuesResult = new List<double>(horizon);
        foreach (var forecast in forecasts.EnumerateArray())
        {
            if (forecast.ValueKind != JsonValueKind.Number
                || !forecast.TryGetDouble(out var value)
                || !double.IsFinite(value))
            {
                throw new InvalidOperationException("Ollama a retourné une valeur de prévision invalide.");
            }

            valuesResult.Add(value);
        }

        return valuesResult;
    }

    private sealed record OllamaTagsResponse(
        [property: JsonPropertyName("models")] OllamaModelResponse[]? Models);

    private sealed record OllamaModelResponse(
        [property: JsonPropertyName("name")] string Name);

    private sealed record OllamaChatResponse(
        [property: JsonPropertyName("message")] OllamaChatMessageResponse? Message);

    private sealed record OllamaChatMessageResponse(
        [property: JsonPropertyName("content")] string? Content);
}
