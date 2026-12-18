using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.MarketData;

public sealed class YahooFinanceClient
{
    private static readonly HttpClient HttpClient = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GBNEWS-LMMarketPulse/1.0");
        return client;
    }

    public async Task<IReadOnlyList<double>> GetDailyClosingPricesAsync(
        string symbol,
        string range,
        CancellationToken cancellationToken = default)
    {
        var uri = new Uri(
            $"https://query1.finance.yahoo.com/v8/finance/chart/{Uri.EscapeDataString(symbol)}" +
            $"?range={Uri.EscapeDataString(range)}&interval=1d");
        using var response = await HttpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (!root.TryGetProperty("chart", out var chart))
        {
            throw new InvalidOperationException("La réponse du fournisseur ne contient pas de données de marché.");
        }

        if (chart.TryGetProperty("error", out var error) && error.ValueKind != JsonValueKind.Null)
        {
            var message = error.TryGetProperty("description", out var description)
                ? description.GetString()
                : null;
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(message)
                    ? "Le fournisseur n’a pas pu récupérer ce symbole boursier."
                    : $"Le fournisseur a refusé la demande : {message}");
        }

        if (!chart.TryGetProperty("result", out var results)
            || results.ValueKind != JsonValueKind.Array
            || results.GetArrayLength() == 0)
        {
            throw new InvalidOperationException("Aucune donnée historique n’a été trouvée pour ce symbole.");
        }

        var result = results[0];
        if (!result.TryGetProperty("indicators", out var indicators)
            || !indicators.TryGetProperty("quote", out var quotes)
            || quotes.ValueKind != JsonValueKind.Array
            || quotes.GetArrayLength() == 0
            || !quotes[0].TryGetProperty("close", out var closes)
            || closes.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("La réponse du fournisseur ne contient pas les cours de clôture attendus.");
        }

        var prices = new List<double>();
        foreach (var close in closes.EnumerateArray())
        {
            if (close.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            if (close.ValueKind != JsonValueKind.Number
                || !close.TryGetDouble(out var price)
                || !double.IsFinite(price))
            {
                throw new InvalidOperationException("Le fournisseur a retourné un cours de clôture invalide.");
            }

            prices.Add(price);
        }

        if (prices.Count < 2)
        {
            throw new InvalidOperationException("Il faut au moins deux cours de clôture pour effectuer une prévision.");
        }

        return prices;
    }
}
