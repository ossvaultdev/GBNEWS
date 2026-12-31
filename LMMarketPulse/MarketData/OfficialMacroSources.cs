using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace LMMarketPulse.MarketData;

/// <summary>
/// Downloads the US macro-economic series from the agencies that produce them, without any API key.
/// Series are identified by their FRED code and use the same units and dates as FRED, so
/// both origins can be stored together.
/// </summary>
internal static class OfficialMacroSources
{
    private delegate Task<Dictionary<string, List<MacroEconomicObservation>>> ReleaseReader();

    private static readonly TimeSpan ReleaseLifetime = TimeSpan.FromMinutes(10);
    private static readonly HttpClient HttpClient = CreateHttpClient();
    private static readonly ConcurrentDictionary<string, Release> Releases = new();

    private static readonly Dictionary<string, string> BlsSeries = new()
    {
        // FRED code -> BLS series
        ["CPIAUCSL"] = "CUSR0000SA0",
        ["CPILFESL"] = "CUSR0000SA0L1E",
        ["UNRATE"] = "LNS14000000",
        ["PAYEMS"] = "CES0000000001",
        ["CIVPART"] = "LNS11300000",
        ["EMRATIO"] = "LNS12300000"
    };

    private static readonly Dictionary<string, Func<Task<IReadOnlyList<MacroEconomicObservation>>>> Sources = new()
    {
        ["GDP"] = () => BeaAsync('Q', "A191RC", 1000),
        ["NETEXP"] = () => BeaAsync('Q', "A019RC", 1000),
        ["EXPGSC1"] = () => BeaAsync('Q', "A020RX", 1000),
        ["IMPGSC1"] = () => BeaAsync('Q', "A021RX", 1000),
        ["PCEPI"] = () => BeaAsync('M', "DPCERG", 1),
        ["CPIAUCSL"] = () => BlsAsync("CPIAUCSL"),
        ["CPILFESL"] = () => BlsAsync("CPILFESL"),
        ["UNRATE"] = () => BlsAsync("UNRATE"),
        ["PAYEMS"] = () => BlsAsync("PAYEMS"),
        ["CIVPART"] = () => BlsAsync("CIVPART"),
        ["EMRATIO"] = () => BlsAsync("EMRATIO"),
        ["DFF"] = () => FedAsync("H15", "RIFSPFF_N.D"),
        ["DGS3MO"] = () => FedAsync("H15", "RIFLGFCM03_N.B"),
        ["DGS2"] = () => FedAsync("H15", "RIFLGFCY02_N.B"),
        ["DGS10"] = () => FedAsync("H15", "RIFLGFCY10_N.B"),
        ["T10Y2Y"] = () => FedSpreadAsync("RIFLGFCY10_N.B", "RIFLGFCY02_N.B"),
        // Breakeven inflation is the nominal yield minus the inflation-indexed yield.
        ["T10YIE"] = () => FedSpreadAsync("RIFLGFCY10_N.B", "RIFLGFCY10_XII_N.B"),
        ["T5YIE"] = () => FedSpreadAsync("RIFLGFCY05_N.B", "RIFLGFCY05_XII_N.B"),
        ["WALCL"] = () => FedAsync("H41", "RESPPMA_N.WW"),
        ["DTWEXBGS"] = () => FedAsync("H10", "JRXWTFB_N.B"),
        ["INDPRO"] = () => FedAsync("G17", "IP.B50001.S"),
        ["IPMAN"] = () => FedAsync("G17", "IP.GMF.S"),
        ["DFEDTARU"] = NewYorkFedTargetAsync,
        ["HOUST"] = () => CensusAsync("RESCONST", "ASTARTS", "TOTAL"),
        ["BOPGSTB"] = TradeBalanceAsync
    };

    // Only the series used by the catalog are kept while reading the very large Fed files.
    private static readonly HashSet<string> FedSeries =
    [
        "RIFSPFF_N.D", "RIFLGFCM03_N.B", "RIFLGFCY02_N.B", "RIFLGFCY05_N.B", "RIFLGFCY10_N.B",
        "RIFLGFCY05_XII_N.B", "RIFLGFCY10_XII_N.B", "RESPPMA_N.WW", "JRXWTFB_N.B", "IP.B50001.S", "IP.GMF.S"
    ];

    public static bool Supports(string code) => Sources.ContainsKey(code);

    public static async Task<IReadOnlyList<MacroEconomicObservation>> DownloadAsync(
        string code,
        CancellationToken cancellationToken)
    {
        // A release is shared by several series, so one caller must not cancel it for the others.
        var observations = await Sources[code]().WaitAsync(cancellationToken);
        return observations.Count > 0
            ? observations
            : throw new InvalidOperationException(UiText.F("No macro-economic observation found for {0}.", code));
    }

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All })
        {
            Timeout = TimeSpan.FromSeconds(60)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; MarketDataClient/1.0)");
        return client;
    }

    // One download serves every series of the same release. A failure is not kept.
    private static async Task<Dictionary<string, List<MacroEconomicObservation>>> GetReleaseAsync(
        string name,
        ReleaseReader read)
    {
        var release = Releases.AddOrUpdate(
            name,
            _ => new Release(read),
            (_, current) => current.IsUsable ? current : new Release(read));
        return await release.Content.Value;
    }

    private static List<MacroEconomicObservation> Find(
        Dictionary<string, List<MacroEconomicObservation>> release,
        string series) =>
        release.TryGetValue(series, out var observations)
            ? observations
            : throw new InvalidOperationException(UiText.F("The series {0} is missing from the official publication.", series));

    private static void Add(
        Dictionary<string, List<MacroEconomicObservation>> release,
        string series,
        DateTimeOffset date,
        double value)
    {
        if (!release.TryGetValue(series, out var observations))
        {
            release[series] = observations = [];
        }
        observations.Add(new MacroEconomicObservation(date, value));
    }

    private static DateTimeOffset Date(int year, int month, int day = 1) =>
        new(year, month, day, 0, 0, 0, TimeSpan.Zero);

    private static bool TryParseNumber(string? text, out double value) =>
        double.TryParse(
            text,
            NumberStyles.Float | NumberStyles.AllowThousands,
            CultureInfo.InvariantCulture,
            out value)
        && double.IsFinite(value);

    // --- Federal Reserve Board, Data Download Program ---

    private static async Task<IReadOnlyList<MacroEconomicObservation>> FedAsync(string release, string series) =>
        Find(await GetReleaseAsync(release, () => ReadFedReleaseAsync(release)), series);

    private static async Task<IReadOnlyList<MacroEconomicObservation>> FedSpreadAsync(string first, string second)
    {
        var release = await GetReleaseAsync("H15", () => ReadFedReleaseAsync("H15"));
        var subtracted = Find(release, second).ToDictionary(item => item.Timestamp, item => item.Value);
        return Find(release, first)
            .Where(item => subtracted.ContainsKey(item.Timestamp))
            .Select(item => new MacroEconomicObservation(
                item.Timestamp,
                Math.Round(item.Value - subtracted[item.Timestamp], 2)))
            .ToArray();
    }

    private static async Task<Dictionary<string, List<MacroEconomicObservation>>> ReadFedReleaseAsync(string release)
    {
        using var archive = await DownloadArchiveAsync(
            $"https://www.federalreserve.gov/datadownload/Output.aspx?rel={release}&filetype=zip");
        var result = new Dictionary<string, List<MacroEconomicObservation>>();
        var entry = archive.GetEntry($"{release}_data.xml")
            ?? throw new InvalidOperationException(UiText.F("The Fed publication {0} is incomplete.", release));
        await using var stream = entry.Open();
        // The files reach 130 MB once extracted: they are read as a stream.
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { IgnoreWhitespace = true });
        string? series = null;
        while (reader.Read())
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            if (reader.LocalName == "Series")
            {
                var name = reader.GetAttribute("SERIES_NAME");
                // The same series can appear in several tables of a release.
                series = name is not null && FedSeries.Contains(name) && !result.ContainsKey(name) ? name : null;
            }
            else if (series is not null
                && reader.LocalName == "Obs"
                && reader.GetAttribute("OBS_STATUS") == "A"
                && TryParseNumber(reader.GetAttribute("OBS_VALUE"), out var value)
                && DateTime.TryParseExact(
                    reader.GetAttribute("TIME_PERIOD"),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
            {
                // The Fed dates monthly values at the end of the month, FRED at the beginning.
                Add(result, series, Date(date.Year, date.Month, release == "G17" ? 1 : date.Day), value);
            }
        }
        return result;
    }

    // --- Federal Reserve Bank of New York ---

    private static async Task<IReadOnlyList<MacroEconomicObservation>> NewYorkFedTargetAsync()
    {
        // The target became a range on 2008-12-16.
        var uri = "https://markets.newyorkfed.org/api/rates/unsecured/effr/search.json?startDate=2008-12-16&endDate="
            + DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        await using var stream = await HttpClient.GetStreamAsync(uri);
        using var document = await JsonDocument.ParseAsync(stream);
        var observations = new List<MacroEconomicObservation>();
        foreach (var rate in document.RootElement.GetProperty("refRates").EnumerateArray())
        {
            if (rate.TryGetProperty("targetRateTo", out var target)
                && target.ValueKind == JsonValueKind.Number
                && DateTime.TryParseExact(
                    rate.GetProperty("effectiveDate").GetString(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
            {
                observations.Add(new MacroEconomicObservation(
                    Date(date.Year, date.Month, date.Day),
                    target.GetDouble()));
            }
        }
        return observations.OrderBy(item => item.Timestamp).ToArray();
    }

    // --- Bureau of Economic Analysis, national accounts ---

    private static async Task<IReadOnlyList<MacroEconomicObservation>> BeaAsync(
        char frequency,
        string series,
        double divisor) =>
        Find(await GetReleaseAsync($"BEA-{frequency}", () => ReadBeaAsync(frequency)), series)
            .Select(item => item with { Value = item.Value / divisor })
            .ToArray();

    private static async Task<Dictionary<string, List<MacroEconomicObservation>>> ReadBeaAsync(char frequency)
    {
        HashSet<string> wanted = frequency == 'Q' ? ["A191RC", "A019RC", "A020RX", "A021RX"] : ["DPCERG"];
        using var response = await HttpClient.GetAsync(
            $"https://apps.bea.gov/national/Release/TXT/NipaData{frequency}.txt",
            HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        using var reader = new StreamReader(await response.Content.ReadAsStreamAsync());
        // HttpClient.Timeout does not cover a body read as a stream.
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90));

        // Lines look like: A191RC,2026Q3,"33,067,806" or DPCERG,2026M11,"132.847"
        var result = new Dictionary<string, List<MacroEconomicObservation>>();
        string? current = null;
        while (await reader.ReadLineAsync(timeout.Token) is { } line)
        {
            var columns = line.Split(',', 3);
            if (columns.Length != 3)
            {
                continue;
            }

            if (columns[0] != current)
            {
                // The files hold 35 MB: stop as soon as every wanted series has been read.
                if (result.Count == wanted.Count)
                {
                    break;
                }
                current = columns[0];
            }

            if (!wanted.Contains(current)
                || columns[1].Length < 6
                || !int.TryParse(columns[1].AsSpan(0, 4), CultureInfo.InvariantCulture, out var year)
                || !int.TryParse(columns[1].AsSpan(5), CultureInfo.InvariantCulture, out var period)
                || !TryParseNumber(columns[2].Trim('"'), out var value))
            {
                continue;
            }

            Add(result, current, Date(year, frequency == 'Q' ? (period * 3) - 2 : period), value);
        }
        return result;
    }

    // --- Bureau of Labor Statistics ---

    private static async Task<IReadOnlyList<MacroEconomicObservation>> BlsAsync(string code)
    {
        var series = BlsSeries[code];
        var history = GetBlsHistoryAsync(series);
        var recent = Find(await GetReleaseAsync("BLS", ReadBlsAsync), series);
        var firstRecent = recent.Min(item => item.Timestamp);
        return (await history)
            .Where(item => item.Timestamp < firstRecent)
            .Concat(recent.OrderBy(item => item.Timestamp))
            .ToArray();
    }

    // Without a key, BLS allows 25 requests a day and 10 years per request: one request reads all the series.
    private static async Task<Dictionary<string, List<MacroEconomicObservation>>> ReadBlsAsync()
    {
        var year = DateTime.UtcNow.Year;
        using var response = await HttpClient.PostAsJsonAsync(
            "https://api.bls.gov/publicAPI/v1/timeseries/data/",
            new Dictionary<string, object>
            {
                ["seriesid"] = BlsSeries.Values.ToArray(),
                ["startyear"] = (year - 9).ToString(CultureInfo.InvariantCulture),
                ["endyear"] = year.ToString(CultureInfo.InvariantCulture)
            });
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        if (document.RootElement.GetProperty("status").GetString() != "REQUEST_SUCCEEDED")
        {
            throw new InvalidOperationException(
                UiText.F("The BLS refused the request: {0}", document.RootElement.GetProperty("message")));
        }

        var result = new Dictionary<string, List<MacroEconomicObservation>>();
        foreach (var series in document.RootElement.GetProperty("Results").GetProperty("series").EnumerateArray())
        {
            foreach (var point in series.GetProperty("data").EnumerateArray())
            {
                // M13 is the annual average; a month that was not published has the value "-".
                var period = point.GetProperty("period").GetString();
                if (period is ['M', ..]
                    && int.TryParse(period.AsSpan(1), CultureInfo.InvariantCulture, out var month)
                    && month is >= 1 and <= 12
                    && TryParseNumber(point.GetProperty("value").GetString(), out var value))
                {
                    Add(
                        result,
                        series.GetProperty("seriesID").GetString()!,
                        Date(int.Parse(point.GetProperty("year").GetString()!, CultureInfo.InvariantCulture), month),
                        value);
                }
            }
        }
        return result;
    }

    // DBnomics republishes the complete BLS history, but with a long delay: it only serves the old years.
    private static async Task<IReadOnlyList<MacroEconomicObservation>> GetBlsHistoryAsync(string series)
    {
        try
        {
            using var document = JsonDocument.Parse(await HttpClient.GetStringAsync(
                $"https://api.db.nomics.world/v22/series/BLS/{series[..2].ToLowerInvariant()}/{series}?observations=1"));
            var data = document.RootElement.GetProperty("series").GetProperty("docs")[0];
            var observations = new List<MacroEconomicObservation>();
            foreach (var (period, value) in data.GetProperty("period").EnumerateArray()
                         .Zip(data.GetProperty("value").EnumerateArray()))
            {
                if (value.ValueKind == JsonValueKind.Number
                    && DateTime.TryParseExact(
                        period.GetString(),
                        "yyyy-MM",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var date))
                {
                    observations.Add(new MacroEconomicObservation(Date(date.Year, date.Month), value.GetDouble()));
                }
            }
            return observations;
        }
        catch (Exception exception) when (MarketHistoryLoader.IsProviderFailure(exception, CancellationToken.None))
        {
            // The last ten years are still useful, and older values may already be in the database.
            return [];
        }
    }

    // --- Census Bureau, economic indicators ---

    // The published balance only starts in 1997; exports and imports start in 1992.
    private static async Task<IReadOnlyList<MacroEconomicObservation>> TradeBalanceAsync()
    {
        var exports = CensusAsync("FTD", "BOPGS", "EXP");
        var imports = (await CensusAsync("FTD", "BOPGS", "IMP")).ToDictionary(item => item.Timestamp, item => item.Value);
        return (await exports)
            .Where(item => imports.ContainsKey(item.Timestamp))
            .Select(item => item with { Value = item.Value - imports[item.Timestamp] })
            .ToArray();
    }

    private static async Task<IReadOnlyList<MacroEconomicObservation>> CensusAsync(
        string program,
        string category,
        string dataType)
    {
        using var archive = await DownloadArchiveAsync(
            $"https://www.census.gov/econ_getzippedfile/?programCode={program}");
        var entry = archive.GetEntry($"{program}-mf.csv")
            ?? throw new InvalidOperationException(UiText.F("The Census Bureau publication {0} is incomplete.", program));
        using var reader = new StreamReader(entry.Open());

        // The file is a list of titled sections; the DATA section refers to the other ones by index.
        var section = string.Empty;
        string? categoryIndex = null;
        string? typeIndex = null;
        var periods = new Dictionary<string, DateTimeOffset>();
        string[]? header = null;
        var observations = new List<MacroEconomicObservation>();
        while (await reader.ReadLineAsync() is { } line)
        {
            if (line is "CATEGORIES" or "DATA TYPES" or "ERROR TYPES" or "GEO LEVELS" or "TIME PERIODS" or "NOTES" or "DATA")
            {
                section = line;
                continue;
            }

            var columns = line.Split(',');
            if (columns.Length < 2)
            {
                continue;
            }

            switch (section)
            {
                case "CATEGORIES" when columns[1] == category:
                    categoryIndex = columns[0];
                    break;
                case "DATA TYPES" when columns[1] == dataType:
                    typeIndex = columns[0];
                    break;
                case "TIME PERIODS" when DateTime.TryParseExact(
                    columns[1], "MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date):
                    periods[columns[0]] = Date(date.Year, date.Month);
                    break;
                case "DATA" when header is null:
                    header = columns;
                    break;
                case "DATA":
                    string? Column(string name) =>
                        Array.IndexOf(header, name) is >= 0 and var index && index < columns.Length
                            ? columns[index]
                            : null;
                    // Seasonally adjusted national value; et_idx marks the rows holding a statistical error.
                    if (Column("cat_idx") == categoryIndex
                        && Column("dt_idx") == typeIndex
                        && Column("geo_idx") == "1"
                        && Column("is_adj") == "1"
                        && (Column("et_idx") is null or "0")
                        && periods.TryGetValue(columns[0], out var period)
                        && TryParseNumber(Column("val"), out var value))
                    {
                        observations.Add(new MacroEconomicObservation(period, value));
                    }
                    break;
            }
        }
        return observations;
    }

    private static async Task<ZipArchive> DownloadArchiveAsync(string uri)
    {
        var content = await HttpClient.GetByteArrayAsync(uri);
        try
        {
            return new ZipArchive(new MemoryStream(content), ZipArchiveMode.Read);
        }
        catch (InvalidDataException exception)
        {
            throw new InvalidOperationException(UiText.T("The official source did not return the expected file."), exception);
        }
    }

    private sealed class Release(ReleaseReader read)
    {
        private readonly DateTimeOffset _expiry = DateTimeOffset.UtcNow + ReleaseLifetime;

        public Lazy<Task<Dictionary<string, List<MacroEconomicObservation>>>> Content { get; } = new(() => read());

        public bool IsUsable =>
            DateTimeOffset.UtcNow < _expiry
            && !(Content.IsValueCreated && (Content.Value.IsFaulted || Content.Value.IsCanceled));
    }
}
