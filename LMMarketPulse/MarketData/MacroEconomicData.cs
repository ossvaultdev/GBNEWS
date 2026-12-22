using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.MarketData;

public sealed record MacroEconomicSeries(
    string Name,
    string Code,
    string Provider,
    string Category,
    string Unit);

public sealed record MacroEconomicObservation(DateTimeOffset Timestamp, double Value);

public sealed class MacroEconomicClient
{
    private static readonly HttpClient HttpClient = CreateHttpClient();

    public static IReadOnlyList<MacroEconomicSeries> Catalog { get; } =
    [
        new("US GDP", "GDP", "FRED", "Growth", "USD billions"),
        new("US Consumer Price Index", "CPIAUCSL", "FRED", "Inflation", "Index"),
        new("US Unemployment Rate", "UNRATE", "FRED", "Labor", "Percent"),
        new("Federal Funds Rate", "FEDFUNDS", "FRED", "Monetary policy", "Percent"),
        new("10-Year Treasury Yield", "DGS10", "FRED", "Interest rates", "Percent"),
        new("US PCE Price Index", "PCEPI", "FRED", "Inflation", "Index"),
        new("US Industrial Production", "INDPRO", "FRED", "Production", "Index"),
        new("US Trade Balance", "BOPGSTB", "FRED", "External sector", "USD millions"),
        new("S&P 500", "^GSPC", "YahooFinance", "Equity market", "Index"),
        new("US Dollar Index", "DX-Y.NYB", "YahooFinance", "Currency", "Index"),
        new("Crude Oil (WTI)", "CL=F", "YahooFinance", "Commodity", "USD/barrel"),
        new("Gold", "GC=F", "YahooFinance", "Commodity", "USD/troy ounce"),
        new("EUR/USD", "EURUSD=X", "YahooFinance", "Currency", "USD")
    ];

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(45) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GBNEWS-LMMarketPulse/1.0");
        return client;
    }

    public async Task<IReadOnlyList<MacroEconomicObservation>> DownloadAsync(
        MacroEconomicSeries series,
        CancellationToken cancellationToken = default)
    {
        return series.Provider == "FRED"
            ? await DownloadFredAsync(series.Code, cancellationToken)
            : await DownloadYahooAsync(series.Code, cancellationToken);
    }

    private static async Task<IReadOnlyList<MacroEconomicObservation>> DownloadFredAsync(
        string code,
        CancellationToken cancellationToken)
    {
        var uri = new Uri(
            $"https://fred.stlouisfed.org/graph/fredgraph.csv?id={Uri.EscapeDataString(code)}");
        HttpResponseMessage? response = null;
        for (var attempt = 0; attempt < 2; attempt++)
        {
            response = await HttpClient.GetAsync(uri, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                break;
            }
            response.Dispose();
            response = null;
        }
        if (response is null)
        {
            throw new InvalidOperationException($"FRED n’a pas pu fournir la série {code}."); 
        }
        using (response)
        {
            response.EnsureSuccessStatusCode();
            using var reader = new StringReader(
                await response.Content.ReadAsStringAsync(cancellationToken));

            var header = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(header))
            {
                throw new InvalidOperationException("FRED a retourné une réponse vide.");
            }

            var observations = new List<MacroEconomicObservation>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var columns = line.Split(',');
                if (columns.Length < 2
                    || !DateTime.TryParse(columns[0].Trim().Trim('"'), CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var date)
                    || !double.TryParse(columns[1].Trim().Trim('"'), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out var value)
                    || !double.IsFinite(value)
                    || string.Equals(columns[1].Trim().Trim('"'), ".", StringComparison.Ordinal))
                {
                    continue;
                }

                observations.Add(new MacroEconomicObservation(
                    new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Utc)),
                    value));
            }

            if (observations.Count == 0)
            {
                throw new InvalidOperationException($"Aucune observation macroéconomique trouvée pour {code}.");
            }

            return observations;
        }
    }

    private static async Task<IReadOnlyList<MacroEconomicObservation>> DownloadYahooAsync(
        string symbol,
        CancellationToken cancellationToken)
    {
        var uri = new Uri(
            $"https://query1.finance.yahoo.com/v8/finance/chart/{Uri.EscapeDataString(symbol)}" +
            "?range=5y&interval=1d");
        using var response = await HttpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));

        var chart = document.RootElement.GetProperty("chart");
        var result = chart.GetProperty("result")[0];
        var timestamps = result.GetProperty("timestamp").EnumerateArray()
            .Select(value => value.GetInt64()).ToArray();
        var closes = result.GetProperty("indicators").GetProperty("quote")[0]
            .GetProperty("close").EnumerateArray().ToArray();

        var observations = new List<MacroEconomicObservation>();
        for (var index = 0; index < timestamps.Length && index < closes.Length; index++)
        {
            var close = closes[index];
            if (close.ValueKind == JsonValueKind.Number
                && close.TryGetDouble(out var value)
                && double.IsFinite(value))
            {
                observations.Add(new MacroEconomicObservation(
                    DateTimeOffset.FromUnixTimeSeconds(timestamps[index]),
                    value));
            }
        }

        if (observations.Count == 0)
        {
            throw new InvalidOperationException($"Aucune donnée macro Yahoo trouvée pour {symbol}.");
        }
        return observations;
    }
}
