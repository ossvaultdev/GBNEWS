using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using LMMarketPulse.Forecasting;
using LMMarketPulse.MarketData;

namespace LMMarketPulse;

public sealed record PriceForecast(string Model, IReadOnlyList<double> Prices);

/// <param name="Sentiment">From -10 (negative) to +10 (positive).</param>
public sealed record MarketNews(DateTimeOffset Published, string Source, string Headline, double Sentiment, string Label);

/// <param name="Sentiment">Effect on the markets, from -10 to +10.</param>
public sealed record MacroValue(DateTimeOffset Date, double Value, double Sentiment);

public sealed record CorporateAction(DateTimeOffset Date, string Type, double? Amount, string Details);

/// <summary>
/// The financial functions in one place: prices, forecasts, news, economic series, dividends and splits.
/// Forecasts are estimates, not investment advice. Prices are kept in a local SQLite database.
/// </summary>
public static class Market
{
    private const string Average = "Average";
    private static readonly YahooFinanceClient Yahoo = new();
    private static readonly CryptoMarketDataClient Crypto = new();
    private static readonly ChronosBoltForecastClient Chronos = new();
    private static readonly MacroEconomicClient Macro = new();
    private static readonly MarketDataRepository Repository = new();
    private static readonly NewsSentimentAnalyzer Sentiment = new(Path.Combine(AppContext.BaseDirectory, "Models", "news-sentiment.onnx"));
    private static readonly HttpClient News = CreateNewsClient();

    /// <summary>The forecasting models. "Average" is the mean of the others, without Chronos, which is downloaded at its first use.</summary>
    public static IReadOnlyList<string> Models { get; } =
        ["Linear", "MovingAverage", "EMA", "Stochastic", "MACD", "RSI", "Ichimoku", "DMI", "ADX", "Holt", "ARIMA", "Chronos", Average];

    public static IReadOnlyList<string> Ranges { get; } = ["1mo", "3mo", "6mo", "1y", "all"];

    public static IReadOnlyList<MacroEconomicSeries> MacroSeries => MacroEconomicClient.Catalog;

    /// <summary>Finds instruments by name or symbol in the built-in list: indices, shares, metals, commodities, cryptocurrencies.</summary>
    public static IReadOnlyList<MarketInstrument> Search(string text = "") =>
        MarketInstrumentCatalog.All.SelectMany(index => index.Instruments).DistinctBy(i => (i.Symbol, i.Provider))
            .Where(i => i.Name.Contains(text, StringComparison.OrdinalIgnoreCase) || i.Symbol.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToArray();

    /// <summary>Daily prices. Any Yahoo Finance symbol is accepted, even one missing from the list.</summary>
    public static Task<IReadOnlyList<MarketBar>> HistoryAsync(string symbol, string range = "1y", CancellationToken cancellationToken = default)
    {
        if (!Ranges.Contains(range)) throw new ArgumentException($"Ranges: {string.Join(", ", Ranges)}.", nameof(range));
        var instrument = Find(symbol);
        return instrument.Provider == MarketDataProvider.Crypto
            ? Crypto.GetDailyMarketDataAsync(instrument.Symbol, instrument.ProviderId ?? instrument.Symbol, range, cancellationToken)
            : Yahoo.GetDailyMarketDataAsync(instrument.Symbol, range, cancellationToken);
    }

    /// <summary>Estimates the next closing prices, from 1 to 24 days ahead.</summary>
    public static async Task<PriceForecast> ForecastAsync(
        IReadOnlyList<MarketBar> bars, string model = Average, int steps = 5, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bars);
        if (steps is < 1 or > 24) throw new ArgumentOutOfRangeException(nameof(steps), "Use 1 to 24 steps.");
        var name = Models.FirstOrDefault(m => m.Equals(model, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Models: {string.Join(", ", Models)}.", nameof(model));
        var known = bars.Where(b => b.Close.HasValue).ToArray();
        var closes = known.Select(b => b.Close!.Value).ToArray();
        if (name == "Chronos") return new PriceForecast(name, await Chronos.ForecastAsync(closes, steps, cancellationToken: cancellationToken));
        if (name != Average) return new PriceForecast(name, Calculate(name, known, closes, steps));
        var all = Compare(known, steps);
        return new PriceForecast(name, Enumerable.Range(0, steps).Select(i => all.Average(f => f.Prices[i])).ToArray());
    }

    /// <summary>One forecast for each model that has enough prices, without Chronos.</summary>
    public static IReadOnlyList<PriceForecast> Compare(IReadOnlyList<MarketBar> bars, int steps = 5)
    {
        var known = bars.Where(b => b.Close.HasValue).ToArray();
        var closes = known.Select(b => b.Close!.Value).ToArray();
        var results = new List<PriceForecast>();
        foreach (var model in Models.Where(m => m is not "Chronos" and not Average))
        {
            try
            {
                results.Add(new PriceForecast(model, Calculate(model, known, closes, steps)));
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
            {
                // This model needs more prices than there are.
            }
        }
        return results.Count > 0 ? results : throw new InvalidOperationException("There are not enough prices for a forecast.");
    }

    /// <summary>Recent headlines about an instrument, or about the world markets, with their sentiment.</summary>
    public static async Task<IReadOnlyList<MarketNews>> NewsAsync(string? symbol = null, int maximum = 100, CancellationToken cancellationToken = default)
    {
        var subject = "global financial markets economy stocks when:30d";
        if (!string.IsNullOrWhiteSpace(symbol))
        {
            var instrument = Find(symbol);
            subject = $"{instrument.Name} {instrument.Symbol} markets";
        }
        await using var stream = await News.GetStreamAsync(
            $"https://news.google.com/rss/search?q={Uri.EscapeDataString(subject)}&hl=en-US&gl=US&ceid=US:en", cancellationToken);
        var document = await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken);
        return document.Descendants("item").Select(Read).OrderByDescending(n => n.Published).Take(maximum).ToArray();
    }

    /// <summary>The sentiment of a headline in English, from -10 to +10.</summary>
    public static NewsSentimentResult AnalyzeSentiment(string headline) => Sentiment.Analyze(headline);

    /// <summary>An economic series of <see cref="MacroSeries"/>, such as CPIAUCSL. The saved values are used when the source is unavailable.</summary>
    public static async Task<IReadOnlyList<MacroValue>> MacroAsync(string code, CancellationToken cancellationToken = default)
    {
        var series = MacroSeries.FirstOrDefault(s => s.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Unknown series. Codes: {string.Join(", ", MacroSeries.Select(s => s.Code))}.", nameof(code));
        try
        {
            var downloaded = await Macro.DownloadAsync(series, cancellationToken);
            Repository.SaveMacroEconomicObservations(series.StorageProvider, series.Code, downloaded.Select(o => (o.Timestamp, o.Value)));
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested
                                && Repository.GetMacroEconomicObservations(series.StorageProvider, series.Code).Count > 0)
        {
            // The source does not answer: the saved values are returned.
        }
        var values = Repository.GetMacroEconomicObservations(series.StorageProvider, series.Code);
        return values.Select((v, i) => new MacroValue(v.Timestamp, v.Value, i == 0 ? 0 : Effect(series, v.Value, values[i - 1].Value))).ToArray();
    }

    /// <summary>The dividends and splits of a share.</summary>
    public static async Task<IReadOnlyList<CorporateAction>> CorporateActionsAsync(string symbol, CancellationToken cancellationToken = default) =>
        (await Yahoo.GetCorporateActionsAsync(Find(symbol).Symbol, cancellationToken))
            .Select(a => new CorporateAction(a.Date, a.Type, a.Amount, a.Details)).ToArray();

    /// <summary>The change from one value to the next, in percent.</summary>
    public static IReadOnlyList<double> PercentChanges(IReadOnlyList<double> values) =>
        values.Skip(1).Select((value, i) => (value - values[i]) / Math.Abs(values[i]) * 100).ToArray();

    private static MarketInstrument Find(string symbol)
    {
        symbol = symbol.Trim();
        if (!Regex.IsMatch(symbol, @"^[A-Za-z0-9.^=\-]{1,20}$")) throw new ArgumentException("Enter a symbol such as AAPL, ^GSPC, GC=F or BTC.", nameof(symbol));
        return MarketInstrumentCatalog.All.SelectMany(index => index.Instruments)
                   .FirstOrDefault(i => i.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase))
               ?? new MarketInstrument(symbol.ToUpperInvariant(), symbol.ToUpperInvariant());
    }

    private static IReadOnlyList<double> Calculate(string model, IReadOnlyList<MarketBar> bars, IReadOnlyList<double> closes, int steps) => model switch
    {
        "Linear" => LinearTrendForecaster.Forecast(closes, steps),
        "MovingAverage" => AdditionalForecastModels.MovingAverage(closes, steps),
        "EMA" => TechnicalIndicatorForecaster.Ema(closes, steps).Values,
        "Stochastic" => TechnicalIndicatorForecaster.Stochastic(bars, closes, steps).Values,
        "MACD" => TechnicalIndicatorForecaster.Macd(closes, steps).Values,
        "RSI" => TechnicalIndicatorForecaster.Rsi(closes, steps).Values,
        "Ichimoku" => TechnicalIndicatorForecaster.Ichimoku(bars, closes, steps).Values,
        "DMI" => TechnicalIndicatorForecaster.Dmi(bars, closes, steps).Values,
        "ADX" => TechnicalIndicatorForecaster.Adx(bars, closes, steps).Values,
        "Holt" => AdditionalForecastModels.Holt(closes, steps),
        _ => AdditionalForecastModels.Arima110(closes, steps)
    };

    // Higher prices, unemployment or rates weigh on the markets; growth supports them.
    private static double Effect(MacroEconomicSeries series, double value, double previous)
    {
        if (previous == 0) return 0;
        var change = (value - previous) / Math.Abs(previous) * 100;
        return Math.Clamp((series.Category is "Inflation" or "Labor" or "Monetary Policy" or "Interest Rate" ? -change : change) * 2, -10, 10);
    }

    private static MarketNews Read(XElement item)
    {
        var title = WebUtility.HtmlDecode(item.Element("title")?.Value.Trim() ?? "");
        var headline = Regex.Replace(title, @"\s-\s[^-]+$", "");
        var published = DateTimeOffset.TryParse(item.Element("pubDate")?.Value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date)
            ? date : DateTimeOffset.UtcNow;
        var sentiment = Sentiment.Analyze(headline);
        return new MarketNews(published, item.Element("source")?.Value.Trim() ?? "", headline, sentiment.Score, sentiment.Label);
    }

    private static HttpClient CreateNewsClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("LMMarketPulse/1.0");
        return client;
    }
}
