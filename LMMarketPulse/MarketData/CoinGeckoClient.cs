using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.MarketData;

public sealed class CoinGeckoClient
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
        string coinId,
        string range,
        CancellationToken cancellationToken = default)
    {
        var days = range switch
        {
            "1mo" => 30,
            "3mo" => 90,
            "6mo" => 180,
            "1y" => 365,
            _ => throw new InvalidOperationException("La période d’historique sélectionnée n’est pas prise en charge.")
        };
        var uri = new Uri(
            $"https://api.coingecko.com/api/v3/coins/{Uri.EscapeDataString(coinId)}" +
            $"/market_chart?vs_currency=usd&days={days.ToString(CultureInfo.InvariantCulture)}");

        using var response = await HttpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("prices", out var prices)
            || prices.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("La réponse CoinGecko ne contient pas l’historique des cours attendu.");
        }

        var dailyPrices = new SortedDictionary<DateOnly, (long Timestamp, double Price)>();
        foreach (var point in prices.EnumerateArray())
        {
            if (point.ValueKind != JsonValueKind.Array
                || point.GetArrayLength() != 2
                || !point[0].TryGetInt64(out var timestamp)
                || !point[1].TryGetDouble(out var price)
                || !double.IsFinite(price)
                || price <= 0)
            {
                throw new InvalidOperationException("CoinGecko a retourné un cours historique invalide.");
            }

            var date = DateOnly.FromDateTime(
                DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime);
            if (!dailyPrices.TryGetValue(date, out var existing)
                || timestamp > existing.Timestamp)
            {
                dailyPrices[date] = (timestamp, price);
            }
        }

        var closingPrices = dailyPrices.Values.Select(value => value.Price).ToArray();
        if (closingPrices.Length < 2)
        {
            throw new InvalidOperationException("Il faut au moins deux cours quotidiens pour effectuer une prévision.");
        }

        return closingPrices;
    }
}
