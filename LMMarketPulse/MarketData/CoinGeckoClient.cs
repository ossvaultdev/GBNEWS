using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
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
    private static readonly MarketDataRepository Repository = new();
    private static readonly ConcurrentDictionary<string, (DateTimeOffset Expiry, IReadOnlyList<MarketBar> Bars)> Cache = new();
    private static readonly SemaphoreSlim FetchGate = new(1, 1);
    private static readonly SemaphoreSlim RequestGate = new(1, 1);
    private static DateTimeOffset _nextRequestTime;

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
        var now = DateTimeOffset.UtcNow;
        if (string.Equals(range, "all", StringComparison.OrdinalIgnoreCase))
        {
            var stored = Repository.GetBars("CoinGecko", coinId);
            if (stored.Count == 0)
            {
                var downloaded = await FetchRangeWithCacheAsync(coinId, "1y", cancellationToken);
                Repository.SaveBars("CoinGecko", coinId, downloaded);
            }
            else if ((now.Date - stored[^1].Timestamp.Date) > TimeSpan.FromDays(2))
            {
                var downloaded = await FetchRangeWithCacheAsync(coinId, "1mo", cancellationToken);
                Repository.SaveBars("CoinGecko", coinId, downloaded);
            }

            return Repository.GetBars("CoinGecko", coinId);
        }

        var months = range switch
        {
            "1mo" => 1,
            "3mo" => 3,
            "6mo" => 6,
            "1y" => 12,
            _ => throw new InvalidOperationException("La période d’historique sélectionnée n’est pas prise en charge.")
        };
        var start = now.AddMonths(-months);
        var end = now;
        foreach (var segment in Repository.GetMissingSegments("CoinGecko", coinId, start, end))
        {
            var age = now - segment.Start;
            var providerRange = age <= TimeSpan.FromDays(45)
                ? "1mo"
                : age <= TimeSpan.FromDays(100)
                    ? "3mo"
                    : age <= TimeSpan.FromDays(200)
                        ? "6mo"
                        : "1y";
            var downloaded = await FetchRangeWithCacheAsync(coinId, providerRange, cancellationToken);
            Repository.SaveBars("CoinGecko", coinId, downloaded);
        }

        return Repository.GetBars("CoinGecko", coinId, start, end);
    }

    private async Task<IReadOnlyList<MarketBar>> FetchRangeWithCacheAsync(
        string coinId,
        string range,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"{coinId.Trim().ToLowerInvariant()}|{range}";
        if (Cache.TryGetValue(cacheKey, out var cached)
            && cached.Expiry > DateTimeOffset.UtcNow)
        {
            return cached.Bars;
        }

        await FetchGate.WaitAsync(cancellationToken);
        try
        {
            if (Cache.TryGetValue(cacheKey, out cached)
                && cached.Expiry > DateTimeOffset.UtcNow)
            {
                return cached.Bars;
            }

            var bars = await FetchDailyMarketDataAsync(coinId, range, cancellationToken);
            Cache[cacheKey] = (DateTimeOffset.UtcNow.AddMinutes(10), bars);
            return bars;
        }
        finally
        {
            FetchGate.Release();
        }
    }

    private async Task<IReadOnlyList<MarketBar>> FetchDailyMarketDataAsync(
        string coinId,
        string range,
        CancellationToken cancellationToken)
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

        using var ohlcDocument = JsonDocument.Parse(await GetJsonAsync(
            new Uri($"{baseUri}/ohlc?vs_currency=usd&days={days.ToString(CultureInfo.InvariantCulture)}"),
            cancellationToken));
        using var marketDocument = JsonDocument.Parse(await GetJsonAsync(
            new Uri($"{baseUri}/market_chart?vs_currency=usd&days={days.ToString(CultureInfo.InvariantCulture)}"),
            cancellationToken));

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

    private static async Task<string> GetJsonAsync(Uri uri, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 4; attempt++)
        {
            await RequestGate.WaitAsync(cancellationToken);
            try
            {
                var wait = _nextRequestTime - DateTimeOffset.UtcNow;
                if (wait > TimeSpan.Zero)
                {
                    await Task.Delay(wait, cancellationToken);
                }

                _nextRequestTime = DateTimeOffset.UtcNow.AddMilliseconds(1200);
            }
            finally
            {
                RequestGate.Release();
            }

            using var response = await HttpClient.GetAsync(uri, cancellationToken);
            if ((int)response.StatusCode == 429
                || (int)response.StatusCode >= 500)
            {
                if (attempt == 3)
                {
                    response.EnsureSuccessStatusCode();
                }

                var retryAfter = response.Headers.RetryAfter?.Delta
                    ?? TimeSpan.FromSeconds(Math.Pow(2, attempt + 2));
                await Task.Delay(retryAfter, cancellationToken);
                continue;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }

        throw new InvalidOperationException("CoinGecko n’a pas répondu après plusieurs tentatives.");
    }

    private sealed record CoinGeckoOhlc(long Timestamp, double Open, double High, double Low, double Close);
}
