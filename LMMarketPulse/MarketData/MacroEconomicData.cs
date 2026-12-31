using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

namespace LMMarketPulse.MarketData;

public sealed record MacroEconomicSeries(
    string Name,
    string Code,
    string Provider,
    string Category,
    string Unit)
{
    // The official sources publish the same series as FRED, with the same codes, dates and units:
    // the history already saved under the FRED name stays valid.
    public string StorageProvider => Provider == "YahooFinance" ? Provider : "FRED";
}

public sealed record MacroEconomicObservation(DateTimeOffset Timestamp, double Value);

public sealed class MacroEconomicClient
{
    private static readonly HttpClient HttpClient = CreateHttpClient();

    public static IReadOnlyList<MacroEconomicSeries> Catalog { get; } =
    [
        new("US GDP", "GDP", "BEA", "Growth", "USD billions"),
        new("US Consumer Price Index", "CPIAUCSL", "BLS", "Inflation", "Index"),
        new("US Core CPI", "CPILFESL", "BLS", "Inflation", "Index"),
        new("US PCE Price Index", "PCEPI", "BEA", "Inflation", "Index"),
        new("US 10-Year Breakeven Inflation Rate", "T10YIE", "Federal Reserve", "Inflation", "Percent"),
        new("US 5-Year Breakeven Inflation Rate", "T5YIE", "Federal Reserve", "Inflation", "Percent"),
        new("US Unemployment Rate", "UNRATE", "BLS", "Labor", "Percent"),
        new("US Nonfarm Payrolls", "PAYEMS", "BLS", "Labor", "Thousands of persons"),
        new("US Labor Force Participation Rate", "CIVPART", "BLS", "Labor", "Percent"),
        new("US Initial Jobless Claims", "ICSA", "FRED", "Labor", "Persons"),
        new("US Employment-Population Ratio", "EMRATIO", "BLS", "Labor", "Percent"),
        new("Federal Funds Effective Rate", "DFF", "Federal Reserve", "Monetary Policy", "Percent"),
        new("Federal Funds Target Range - Upper Limit", "DFEDTARU", "New York Fed", "Monetary Policy", "Percent"),
        new("Federal Reserve Balance Sheet", "WALCL", "Federal Reserve", "Monetary Policy", "USD millions"),
        new("US 3-Month Treasury Yield", "DGS3MO", "Federal Reserve", "Interest Rate", "Percent"),
        new("US 2-Year Treasury Yield", "DGS2", "Federal Reserve", "Interest Rate", "Percent"),
        new("US 10-Year Treasury Yield", "DGS10", "Federal Reserve", "Interest Rate", "Percent"),
        new("US 10-Year minus 2-Year Treasury Spread", "T10Y2Y", "Federal Reserve", "Interest Rate", "Percent"),
        new("US Industrial Production", "INDPRO", "Federal Reserve", "Production", "Index"),
        new("US Manufacturing Industrial Production", "IPMAN", "Federal Reserve", "Production", "Index"),
        new("US Housing Starts", "HOUST", "Census", "Production", "Thousands of units"),
        new("US Trade Balance", "BOPGSTB", "Census", "External Sector", "USD millions"),
        new("US Net Exports", "NETEXP", "BEA", "External Sector", "USD billions"),
        new("US Real Exports (Goods and Services)", "EXPGSC1", "BEA", "External Sector", "Billions of chained 2017 USD"),
        new("US Real Imports (Goods and Services)", "IMPGSC1", "BEA", "External Sector", "Billions of chained 2017 USD"),
        new("US Trade Weighted U.S. Dollar Index", "DTWEXBGS", "Federal Reserve", "External Sector", "Index"),
        new("S&P 500", "^GSPC", "YahooFinance", "Equity market", "Index"),
        new("US Dollar Index", "DX-Y.NYB", "YahooFinance", "Currency", "Index"),
        new("Crude Oil (WTI)", "CL=F", "YahooFinance", "Commodity", "USD/barrel"),
        new("Gold", "GC=F", "YahooFinance", "Commodity", "USD/troy ounce"),
        new("EUR/USD", "EURUSD=X", "YahooFinance", "Currency", "USD")
    ];

    private static HttpClient CreateHttpClient()
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = System.Net.DecompressionMethods.All
        };
        var client = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(45)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GBNEWS-LMMarketPulse/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("text/csv,text/plain,*/*");
        return client;
    }

    public async Task<IReadOnlyList<MacroEconomicObservation>> DownloadAsync(
        MacroEconomicSeries series,
        CancellationToken cancellationToken = default)
    {
        if (series.Provider == "YahooFinance")
        {
            return await DownloadYahooAsync(series.Code, cancellationToken);
        }

        if (!OfficialMacroSources.Supports(series.Code))
        {
            return await DownloadFredAsync(series.Code, cancellationToken);
        }

        try
        {
            return await OfficialMacroSources.DownloadAsync(series.Code, cancellationToken);
        }
        catch (Exception officialFailure) when (!cancellationToken.IsCancellationRequested)
        {
            // FRED is only the backup.
            try
            {
                return await DownloadFredAsync(series.Code, cancellationToken);
            }
            catch (Exception fredFailure) when (!cancellationToken.IsCancellationRequested)
            {
                throw new InvalidOperationException(
                    $"{series.Provider}: {officialFailure.Message} FRED: {fredFailure.Message}",
                    officialFailure);
            }
        }
    }

    private static async Task<IReadOnlyList<MacroEconomicObservation>> DownloadFredAsync(
        string code,
        CancellationToken cancellationToken)
    {
        var uri = new Uri(
            $"https://fred.stlouisfed.org/graph/fredgraph.csv?id={Uri.EscapeDataString(code)}");
        string? csv = null;

        if (OperatingSystem.IsWindows())
        {
            csv = await DownloadFredWithCurlAsync(uri, cancellationToken);
        }

        if (string.IsNullOrWhiteSpace(csv))
        {
            for (var attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                    request.Version = new Version(1, 1);
                    request.VersionPolicy = HttpVersionPolicy.RequestVersionExact;
                    using var response = await HttpClient.SendAsync(request, cancellationToken);
                    if (response.IsSuccessStatusCode)
                    {
                        csv = await response.Content.ReadAsStringAsync(cancellationToken);
                        break;
                    }
                }
                catch (HttpRequestException)
                {
                }
                catch (IOException)
                {
                }
            }
        }

        if (string.IsNullOrWhiteSpace(csv))
        {
            throw new InvalidOperationException(UiText.F("FRED could not provide the series {0}.", code));
        }

        using var reader = new StringReader(csv);
        var header = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(header))
        {
            throw new InvalidOperationException(UiText.T("FRED returned an empty answer."));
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
            throw new InvalidOperationException(UiText.F("No macro-economic observation found for {0}.", code));
        }

        return observations;
    }

    private static async Task<string?> DownloadFredWithCurlAsync(
        Uri uri,
        CancellationToken cancellationToken)
    {
        var executable = OperatingSystem.IsWindows() ? "curl.exe" : "curl";
        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("--fail");
        startInfo.ArgumentList.Add("--location");
        startInfo.ArgumentList.Add("--silent");
        startInfo.ArgumentList.Add("--max-time");
        startInfo.ArgumentList.Add("45");
        startInfo.ArgumentList.Add(uri.AbsoluteUri);

        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return null;
            }
            var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            var output = await stdoutTask;
            return process.ExitCode == 0 && !string.IsNullOrWhiteSpace(output)
                ? output
                : null;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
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
            throw new InvalidOperationException(UiText.F("No Yahoo macro data found for {0}.", symbol));
        }
        return observations;
    }
}
