using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.MarketData;

public sealed class YahooFinanceClient
{
    private static readonly HttpClient HttpClient = CreateHttpClient();
    private static readonly MarketDataRepository Repository = new();
    private static readonly DateTimeOffset EarliestStart = new(1900, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("GBNEWS-LMMarketPulse/1.0");
        return client;
    }

    public async Task<IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)>>
        GetCorporateActionsAsync(
            string symbol,
            CancellationToken cancellationToken = default)
    {
        var stored = Repository.GetCorporateActions(symbol);
        try
        {
            return await DownloadCorporateActionsAsync(symbol, stored, cancellationToken);
        }
        catch (Exception exception) when (
            stored.Count > 0 && MarketHistoryLoader.IsProviderFailure(exception, cancellationToken))
        {
            return stored;
        }
    }

    private static async Task<IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)>>
        DownloadCorporateActionsAsync(
            string symbol,
            IReadOnlyList<(DateTimeOffset Date, string Type, double? Amount, string Details)> stored,
            CancellationToken cancellationToken)
    {
        var uri = new Uri(
            $"https://query1.finance.yahoo.com/v8/finance/chart/{Uri.EscapeDataString(symbol)}" +
            "?range=5y&interval=1d&events=div%2Csplits");
        using var response = await HttpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));

        var chart = document.RootElement.GetProperty("chart");
        if (chart.TryGetProperty("error", out var chartError)
            && chartError.ValueKind != JsonValueKind.Null)
        {
            return stored;
        }

        var actions = new List<(DateTimeOffset Date, string Type, double? Amount, string Details)>();
        var result = chart.GetProperty("result")[0];
        if (result.TryGetProperty("events", out var events))
        {
            if (events.TryGetProperty("dividends", out var dividends))
            {
                foreach (var dividend in dividends.EnumerateObject())
                {
                    if (!dividend.Value.TryGetProperty("date", out var dateValue)
                        || !dateValue.TryGetInt64(out var unixDate))
                    {
                        continue;
                    }

                    var amount = 0d;
                    var hasAmount = dividend.Value.TryGetProperty("amount", out var amountValue)
                        && amountValue.ValueKind == JsonValueKind.Number
                        && amountValue.TryGetDouble(out amount);
                    actions.Add((
                        DateTimeOffset.FromUnixTimeSeconds(unixDate),
                        "Dividend",
                        hasAmount ? amount : null,
                        hasAmount
                            ? $"{amount.ToString("0.######", CultureInfo.InvariantCulture)} per share"
                            : "Dividend"));
                }
            }

            if (events.TryGetProperty("splits", out var splits))
            {
                foreach (var split in splits.EnumerateObject())
                {
                    if (!split.Value.TryGetProperty("date", out var dateValue)
                        || !dateValue.TryGetInt64(out var unixDate))
                    {
                        continue;
                    }

                    var numerator = split.Value.TryGetProperty("numerator", out var numeratorValue)
                        && numeratorValue.TryGetDouble(out var numeratorNumber)
                        ? numeratorNumber
                        : (double?)null;
                    var denominator = split.Value.TryGetProperty("denominator", out var denominatorValue)
                        && denominatorValue.TryGetDouble(out var denominatorNumber)
                        ? denominatorNumber
                        : (double?)null;
                    var ratio = split.Value.TryGetProperty("splitRatio", out var ratioValue)
                        ? ratioValue.GetString() ?? string.Empty
                        : string.Empty;
                    actions.Add((
                        DateTimeOffset.FromUnixTimeSeconds(unixDate),
                        "Split",
                        null,
                        string.IsNullOrWhiteSpace(ratio)
                            ? numerator.HasValue && denominator.HasValue
                                ? string.Create(CultureInfo.InvariantCulture, $"{numerator:0.######}:{denominator:0.######}")
                                : "Stock split"
                            : ratio));
                }
            }
        }

        if (actions.Count > 0)
        {
            Repository.SaveCorporateActions(symbol, actions);
            return Repository.GetCorporateActions(symbol);
        }

        try
        {
            var summaryUri = new Uri(
                "https://query2.finance.yahoo.com/v10/finance/quoteSummary/" +
                Uri.EscapeDataString(symbol) +
                "?modules=calendarEvents%2CdefaultKeyStatistics");
            using var summaryResponse = await HttpClient.GetAsync(summaryUri, cancellationToken);
            if (summaryResponse.IsSuccessStatusCode)
            {
                using var summaryDocument = JsonDocument.Parse(
                    await summaryResponse.Content.ReadAsStringAsync(cancellationToken));
                var summaryResult = summaryDocument.RootElement
                    .GetProperty("quoteSummary")
                    .GetProperty("result")[0];

                double? dividendAmount = null;
                long? dividendDate = null;
                if (summaryResult.TryGetProperty("defaultKeyStatistics", out var statistics)
                    && statistics.TryGetProperty("lastDividendValue", out var lastDividend)
                    && lastDividend.TryGetProperty("raw", out var dividendRaw)
                    && dividendRaw.TryGetDouble(out var dividendValue))
                {
                    dividendAmount = dividendValue;
                }

                if (summaryResult.TryGetProperty("calendarEvents", out var calendar)
                    && calendar.TryGetProperty("exDividendDate", out var exDividend)
                    && exDividend.TryGetProperty("raw", out var exDividendRaw)
                    && exDividendRaw.TryGetInt64(out var exDividendDate))
                {
                    dividendDate = exDividendDate;
                }
                else if (summaryResult.TryGetProperty("defaultKeyStatistics", out statistics)
                    && statistics.TryGetProperty("lastDividendDate", out var lastDividendDate)
                    && lastDividendDate.TryGetProperty("raw", out var lastDividendDateRaw)
                    && lastDividendDateRaw.TryGetInt64(out var lastDividendDateValue))
                {
                    dividendDate = lastDividendDateValue;
                }

                // Without a date, a new row would be saved at every call.
                if (dividendDate.HasValue)
                {
                    var date = DateTimeOffset.FromUnixTimeSeconds(dividendDate.Value);
                    (DateTimeOffset Date, string Type, double? Amount, string Details)[] fallbackActions =
                    [
                        (
                            date,
                            "Dividend",
                            dividendAmount,
                            dividendAmount.HasValue
                                ? $"{dividendAmount.Value.ToString("0.######", CultureInfo.InvariantCulture)} per share (latest available)"
                                : "Latest dividend date available"
                        )
                    ];
                    Repository.SaveCorporateActions(symbol, fallbackActions);
                    return Repository.GetCorporateActions(symbol);
                }
            }
        }
        catch (Exception exception) when (MarketHistoryLoader.IsProviderFailure(exception, cancellationToken))
        {
            // This summary is optional; the stored actions are returned below.
        }

        return stored;
    }

    public Task<IReadOnlyList<MarketBar>> GetDailyMarketDataAsync(
        string symbol,
        string range,
        CancellationToken cancellationToken = default) =>
        MarketHistoryLoader.LoadAsync(
            Repository,
            "YahooFinance",
            symbol,
            range,
            EarliestStart,
            (start, end, token) => FetchDailyMarketDataAsync(symbol, start, end, token),
            cancellationToken);

    // Explicit dates are required: with range=max, Yahoo ignores interval=1d and returns quarterly bars.
    private async Task<IReadOnlyList<MarketBar>> FetchDailyMarketDataAsync(
        string symbol,
        DateTimeOffset start,
        DateTimeOffset end,
        CancellationToken cancellationToken)
    {
        var period1 = start.ToUnixTimeSeconds();
        var period2 = end.ToUnixTimeSeconds();
        var uri = new Uri(
            $"https://query1.finance.yahoo.com/v8/finance/chart/{Uri.EscapeDataString(symbol)}" +
            $"?period1={period1}&period2={period2}&interval=1d");
        return await FetchDailyMarketDataAsync(uri, cancellationToken);
    }

    private async Task<IReadOnlyList<MarketBar>> FetchDailyMarketDataAsync(
        Uri uri,
        CancellationToken cancellationToken)
    {
        using var response = await HttpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (!root.TryGetProperty("chart", out var chart))
        {
            throw new InvalidOperationException(UiText.T("The provider's answer contains no market data."));
        }

        if (chart.TryGetProperty("error", out var error) && error.ValueKind != JsonValueKind.Null)
        {
            var message = error.TryGetProperty("description", out var description)
                ? description.GetString()
                : null;
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(message)
                    ? UiText.T("The provider could not find this stock symbol.")
                    : UiText.F("The provider refused the request: {0}", message));
        }

        if (!chart.TryGetProperty("result", out var results)
            || results.ValueKind != JsonValueKind.Array
            || results.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(UiText.T("No historical data was found for this symbol."));
        }

        var result = results[0];
        if (!result.TryGetProperty("timestamp", out var timestamps))
        {
            // No trading session in the requested period.
            return Array.Empty<MarketBar>();
        }

        if (timestamps.ValueKind != JsonValueKind.Array
            || !result.TryGetProperty("indicators", out var indicators)
            || !indicators.TryGetProperty("quote", out var quotes)
            || quotes.ValueKind != JsonValueKind.Array
            || quotes.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(UiText.T("The provider's answer does not contain the expected OHLC data."));
        }

        var quote = quotes[0];
        var opens = GetRequiredArray(quote, "open");
        var highs = GetRequiredArray(quote, "high");
        var lows = GetRequiredArray(quote, "low");
        var closes = GetRequiredArray(quote, "close");
        var volumes = GetOptionalArray(quote, "volume");

        var bars = new List<MarketBar>(timestamps.GetArrayLength());
        for (var index = 0; index < timestamps.GetArrayLength(); index++)
        {
            if (!timestamps[index].TryGetInt64(out var unixTime))
            {
                throw new InvalidOperationException(UiText.T("The provider returned an invalid timestamp."));
            }

            var close = ReadNullableNumber(closes, index, "close");
            bars.Add(new MarketBar(
                DateTimeOffset.FromUnixTimeSeconds(unixTime),
                ReadNullableNumber(opens, index, "open"),
                ReadNullableNumber(highs, index, "high"),
                ReadNullableNumber(lows, index, "low"),
                close,
                volumes.HasValue
                    ? ReadNullableNumber(volumes.Value, index, "volume")
                    : null));
        }

        return bars;
    }

    private static JsonElement GetRequiredArray(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException(
                UiText.F("The provider's answer does not contain the expected \"{0}\" table.", name));
        }

        return value;
    }

    private static JsonElement? GetOptionalArray(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException(
                UiText.F("The provider's answer contains an invalid \"{0}\" table.", name));
        }

        return value;
    }

    private static double? ReadNullableNumber(JsonElement values, int index, string name)
    {
        if (index >= values.GetArrayLength())
        {
            throw new InvalidOperationException(
                UiText.F("The \"{0}\" table has no value for every timestamp.", name));
        }

        var value = values[index];
        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number
            || !value.TryGetDouble(out var number)
            || !double.IsFinite(number))
        {
            throw new InvalidOperationException(UiText.F("The provider returned an invalid \"{0}\" value.", name));
        }

        return number;
    }
}
