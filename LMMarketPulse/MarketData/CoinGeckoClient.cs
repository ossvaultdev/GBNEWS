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

    public async Task<IReadOnlyList<MarketBar>> GetDailyMarketDataAsync(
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
        var baseUri = $"https://api.coingecko.com/api/v3/coins/{Uri.EscapeDataString(coinId)}";

        using var ohlcResponse = await HttpClient.GetAsync(
            new Uri($"{baseUri}/ohlc?vs_currency=usd&days={days.ToString(CultureInfo.InvariantCulture)}"),
            cancellationToken);
        ohlcResponse.EnsureSuccessStatusCode();
        using var ohlcDocument = JsonDocument.Parse(
            await ohlcResponse.Content.ReadAsStringAsync(cancellationToken));

        using var marketResponse = await HttpClient.GetAsync(
            new Uri($"{baseUri}/market_chart?vs_currency=usd&days={days.ToString(CultureInfo.InvariantCulture)}"),
            cancellationToken);
        marketResponse.EnsureSuccessStatusCode();
        using var marketDocument = JsonDocument.Parse(
            await marketResponse.Content.ReadAsStringAsync(cancellationToken));

        if (ohlcDocument.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("La réponse CoinGecko ne contient pas les données OHLC attendues.");
        }

        if (!marketDocument.RootElement.TryGetProperty("total_volumes", out var volumePoints)
            || volumePoints.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("La réponse CoinGecko ne contient pas les volumes attendus.");
        }

        var volumeByDate = new SortedDictionary<DateOnly, (long Timestamp, double Volume)>();
        foreach (var point in volumePoints.EnumerateArray())
        {
            if (point.ValueKind != JsonValueKind.Array
                || point.GetArrayLength() != 2
                || !point[0].TryGetInt64(out var timestamp)
                || !point[1].TryGetDouble(out var volume)
                || !double.IsFinite(volume)
                || volume < 0)
            {
                throw new InvalidOperationException("CoinGecko a retourné un volume historique invalide.");
            }

            var date = DateOnly.FromDateTime(
                DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime);
            if (!volumeByDate.TryGetValue(date, out var existing)
                || timestamp > existing.Timestamp)
            {
                volumeByDate[date] = (timestamp, volume);
            }
        }

        var ohlcByDate = new SortedDictionary<DateOnly, List<CoinGeckoOhlc>>();
        foreach (var point in ohlcDocument.RootElement.EnumerateArray())
        {
            if (point.ValueKind != JsonValueKind.Array
                || point.GetArrayLength() != 5
                || !point[0].TryGetInt64(out var timestamp)
                || !point[1].TryGetDouble(out var open)
                || !point[2].TryGetDouble(out var high)
                || !point[3].TryGetDouble(out var low)
                || !point[4].TryGetDouble(out var close)
                || !double.IsFinite(open)
                || !double.IsFinite(high)
                || !double.IsFinite(low)
                || !double.IsFinite(close))
            {
                throw new InvalidOperationException("CoinGecko a retourné une valeur OHLC invalide.");
            }

            var date = DateOnly.FromDateTime(
                DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime);
            if (!ohlcByDate.TryGetValue(date, out var dailyPoints))
            {
                dailyPoints = new List<CoinGeckoOhlc>();
                ohlcByDate.Add(date, dailyPoints);
            }

            dailyPoints.Add(new CoinGeckoOhlc(timestamp, open, high, low, close));
        }

        var bars = new List<MarketBar>(ohlcByDate.Count);
        foreach (var (date, points) in ohlcByDate)
        {
            var orderedPoints = points.OrderBy(point => point.Timestamp).ToArray();
            var volume = volumeByDate.TryGetValue(date, out var dailyVolume)
                ? dailyVolume.Volume
                : (double?)null;

            bars.Add(new MarketBar(
                DateTimeOffset.FromUnixTimeMilliseconds(orderedPoints[^1].Timestamp),
                orderedPoints[0].Open,
                orderedPoints.Max(point => point.High),
                orderedPoints.Min(point => point.Low),
                orderedPoints[^1].Close,
                volume));
        }

        if (bars.Count < 2)
        {
            throw new InvalidOperationException("Il faut au moins deux cours quotidiens pour effectuer une prévision.");
        }

        return bars;
    }

    private sealed record CoinGeckoOhlc(long Timestamp, double Open, double High, double Low, double Close);
}
