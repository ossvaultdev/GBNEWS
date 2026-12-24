using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.MarketData;

/// <summary>
/// Daily cryptocurrency prices in USD: Yahoo Finance first (price and volume of the whole market),
/// then the public Binance data when Yahoo is unavailable and nothing is stored locally.
/// </summary>
public sealed class CryptoMarketDataClient
{
    private const int BinancePageSize = 1000;
    private readonly YahooFinanceClient _yahoo = new();
    private static readonly HttpClient HttpClient = CreateHttpClient();
    private static readonly MarketDataRepository Repository = new();
    private static readonly DateTimeOffset BinanceStart = new(2017, 8, 1, 0, 0, 0, TimeSpan.Zero);

    // The other coins of the catalog are not, or no longer, traded against USDT on Binance.
    private static readonly HashSet<string> BinanceSymbols =
    [
        "BTC", "ETH", "USDC", "BNB", "XRP", "SOL", "TRX", "HYPE", "ZEC", "USDS", "DOGE", "LINK", "USDe", "ADA"
    ];

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; MarketDataClient/1.0)");
        return client;
    }

    public async Task<IReadOnlyList<MarketBar>> GetDailyMarketDataAsync(
        string symbol,
        string yahooSymbol,
        string range,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _yahoo.GetDailyMarketDataAsync(yahooSymbol, range, cancellationToken);
        }
        catch (Exception exception) when (
            BinanceSymbols.Contains(symbol)
            && MarketHistoryLoader.IsProviderFailure(exception, cancellationToken))
        {
            return await GetBinanceMarketDataAsync(symbol, range, cancellationToken);
        }
    }

    // Stored under its own provider name: the prices of one exchange are never mixed with Yahoo's.
    internal static Task<IReadOnlyList<MarketBar>> GetBinanceMarketDataAsync(
        string symbol,
        string range,
        CancellationToken cancellationToken) =>
        MarketHistoryLoader.LoadAsync(
            Repository,
            "Binance",
            symbol,
            range,
            BinanceStart,
            (start, _, token) => FetchBinanceAsync(symbol, start, token),
            cancellationToken);

    private static async Task<IReadOnlyList<MarketBar>> FetchBinanceAsync(
        string symbol,
        DateTimeOffset start,
        CancellationToken cancellationToken)
    {
        var bars = new List<MarketBar>();
        var next = start.ToUnixTimeMilliseconds();
        while (true)
        {
            var uri = string.Create(
                CultureInfo.InvariantCulture,
                $"https://data-api.binance.vision/api/v3/klines?symbol={symbol.ToUpperInvariant()}USDT&interval=1d&startTime={next}&limit={BinancePageSize}");
            using var document = JsonDocument.Parse(await HttpClient.GetStringAsync(uri, cancellationToken));
            var page = document.RootElement;
            foreach (var candle in page.EnumerateArray())
            {
                // [open time, open, high, low, close, volume in coins, close time, volume in USDT, ...]
                next = candle[0].GetInt64();
                bars.Add(new MarketBar(
                    DateTimeOffset.FromUnixTimeMilliseconds(next),
                    Number(candle[1]),
                    Number(candle[2]),
                    Number(candle[3]),
                    Number(candle[4]),
                    Number(candle[7])));
            }

            if (page.GetArrayLength() < BinancePageSize)
            {
                return bars;
            }
            next++;
        }
    }

    private static double? Number(JsonElement element) =>
        double.TryParse(element.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
        && double.IsFinite(value)
            ? value
            : null;
}
