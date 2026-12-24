using System.Reflection;
using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

/// <summary>Gives the financial functions of LM Market Pulse to the project of the user.</summary>
public sealed partial class FinanceService(DesignService design)
{
    /// <summary>The framework that copies the whole LM Market Pulse application.</summary>
    public const string Application = "marketpulse";
    private const string Original = "LMMarketPulse";
    private const string FirstScreen = "MarketScreen";

    // Everything except the windows and the charts.
    private static readonly string[] Forecasting =
        ["AdditionalForecastModels.cs", "ChronosBoltForecastClient.cs", "LinearTrendForecaster.cs", "RollingWindow.cs", "TechnicalIndicatorForecaster.cs"];

    /// <summary>
    /// Adds the library of financial functions and the screens that use them: prices and forecasts, news, economy.
    /// Screens that already exist are kept.
    /// </summary>
    public Screen AddFrame(SoftProject project)
    {
        design.EnsureUnlocked(project.Id);
        if (project.Framework != Application) ModelProject.WriteFinance(project, LibraryFiles(project));
        if (ModelProject.HasServer(project)) ModelProject.WriteServer(project, design.Store.Models(project.Id));
        return AddScreens(project);
    }

    private Screen AddScreens(SoftProject project)
    {
        var name = project.Type == ProjectType.WebApi ? "Market" : FirstScreen;
        if (design.Store.Screens(project.Id).FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) is { } existing) return existing;
        if (project.Type == ProjectType.WebApi)
        {
            var resource = Add("Resource", name, "Financial data, from the class Market of the library.");
            var top = 40;
            foreach (var (plug, route) in new[]
                     {
                         ("SearchInstruments", "/api/market/instruments?search=apple"), ("GetHistory", "/api/market/{symbol}/history?range=1y"),
                         ("GetForecast", "/api/market/{symbol}/forecast?model=Average&steps=5"), ("GetNews", "/api/market/{symbol}/news"),
                         ("GetActions", "/api/market/{symbol}/actions"), ("GetMacro", "/api/macro/{code}")
                     })
            {
                design.AddControl(project, resource, "GET", 40, top, plug, route, 520, 40);
                top += 56;
            }
            return resource;
        }

        var kind = project.Type == ProjectType.WebServer ? "Page" : project.Navigation switch
        {
            NavigationMode.Workspace => "Workspace", NavigationMode.Mdi => "MDI child", _ => "Window"
        };
        var market = Add(kind, FirstScreen, "Prices of an instrument and their forecast.");
        var picker = Plug(market, "InstrumentPicker", "MarketInstrument", 24, 24, 240, 32);
        var range = Plug(market, "ComboBox", "RangeBox", 280, 24, 120, 32, "1mo | 3mo | 6mo | 1y | all");
        var load = Plug(market, "Button", "LoadButton", 416, 24, 112, 32, "Load");
        var chart = Plug(market, "MarketChart", "PriceChart", 24, 72, 616, 280);
        Plug(market, "VolumeChart", "VolumeChart", 24, 368, 616, 96);
        Plug(market, "IndicatorChart", "IndicatorChart", 24, 480, 616, 136);
        var forecasts = Plug(market, "ForecastPanel", "ForecastPanel", 656, 72, 280, 392);
        var forecast = Plug(market, "Button", "ForecastButton", 656, 480, 280, 32, "Forecast");

        var news = Add(kind, "NewsScreen", "Headlines with their sentiment, from -10 to +10.");
        var newsPicker = Plug(news, "InstrumentPicker", "NewsInstrument", 24, 24, 240, 32);
        var refresh = Plug(news, "Button", "RefreshNewsButton", 280, 24, 112, 32, "Refresh");
        Plug(news, "MarketChart", "NewsChart", 24, 72, 912, 240);
        var table = Plug(news, "NewsTable", "NewsTable", 24, 328, 912, 288);

        var economy = Add(kind, "CorporateScreen", "Economic series, dividends and splits.");
        var macro = Plug(economy, "MacroTable", "MacroTable", 24, 72, 448, 544);
        var series = Plug(economy, "ComboBox", "SeriesBox", 24, 24, 240, 32, "GDP | CPIAUCSL | UNRATE");
        var loadSeries = Plug(economy, "Button", "LoadSeriesButton", 280, 24, 112, 32, "Load");
        Plug(economy, "InstrumentPicker", "CorporateInstrument", 488, 24, 240, 32);
        Plug(economy, "MarketChart", "CorporateChart", 488, 72, 448, 264);
        Plug(economy, "CorporateActions", "ActionsTable", 488, 352, 448, 264);
        design.LinkScreens(project, market, news, null, "News");
        design.LinkScreens(project, market, economy, null, "Corporate");

        Function("LoadPrices", load, ("Read value", picker, "Symbol"), ("Read value", range, "Range"), ("Market data", null, "Market.HistoryAsync"), ("Set value", chart, "Prices"));
        Function("ForecastPrices", forecast, ("Forecast", null, "Market.ForecastAsync with the chosen models"), ("Set value", forecasts, "One line per model"), ("Set value", chart, "Forecast after the last price"));
        Function("RefreshNews", refresh, ("Read value", newsPicker, "Symbol"), ("News sentiment", null, "Market.NewsAsync"), ("Set value", table, "Headlines and sentiment"));
        Function("LoadSeries", loadSeries, ("Read value", series, "Code"), ("Market data", null, "Market.MacroAsync"), ("Set value", macro, "Values"));
        return market;

        Screen Add(string screenKind, string screenName, string notes)
        {
            var screen = design.AddScreen(project, screenKind, screenName, notes);
            (screen.Width, screen.Height) = (960, 640);
            design.Store.Update(screen);
            return screen;
        }

        ScreenControl Plug(Screen screen, string plugKind, string plugName, double x, double y, double width, double height, string? text = null) =>
            design.AddControl(project, screen, plugKind, x, y, plugName, text, width, height);

        void Function(string functionName, ScreenControl start, params (string Kind, ScreenControl? Target, string Detail)[] steps)
        {
            if (design.Store.Functions(project.Id).Any(f => f.Name.Equals(functionName, StringComparison.OrdinalIgnoreCase))) return;
            var function = design.AddFunction(project, functionName);
            var previous = design.AddNode(function, "Event", 40, 40, $"control:{start.Id}", "Click");
            for (var i = 0; i < steps.Length; i++)
            {
                var (stepKind, target, detail) = steps[i];
                var node = design.AddNode(function, stepKind, 40 + (i + 1) % 4 * 220, 40 + (i + 1) / 4 * 120, target is null ? "" : $"control:{target.Id}", detail);
                design.LinkNodes(function, previous, node);
                previous = node;
            }
        }
    }

    private static Dictionary<string, string> LibraryFiles(SoftProject project)
    {
        var space = ModelProject.FinanceNamespace(project);
        var files = Sources()
            .Where(f => f.StartsWith("MarketData/", StringComparison.Ordinal) || f is "NewsSentimentAnalyzer.cs"
                        || f.StartsWith("Forecasting/", StringComparison.Ordinal) && Forecasting.Contains(Path.GetFileName(f)))
            .ToDictionary(f => f, f => Rename(ReadSource("Finance/" + f), space));
        files["Market.cs"] = Rename(ReadSource("Market.cs"), space);
        return files;
    }

    /// <summary>The packages that the library needs, in the versions of LM Market Pulse.</summary>
    public static string LibraryPackages() => string.Concat(PackagePattern().Matches(ReadSource($"Finance/{Original}.csproj"))
        .Where(m => m.Groups[1].Value is "Microsoft.ML.OnnxRuntime" or "Microsoft.Data.Sqlite" or "SQLitePCLRaw.lib.e_sqlite3")
        .Select(m => $"    {m.Value}\n"));

    /// <summary>The whole application under the name of the project.</summary>
    public static Dictionary<string, string> ApplicationFiles(SoftProject project)
    {
        var space = Names.Identifier(project.Name);
        return Sources().ToDictionary(
            f => f == Original + ".csproj" ? project.Name + ".csproj" : f,
            f => Rename(ReadSource("Finance/" + f), space).Replace("LM Market Pulse", project.Name, StringComparison.Ordinal));
    }

    private static IEnumerable<string> Sources() => Assembly.GetExecutingAssembly().GetManifestResourceNames()
        .Select(n => n.Replace('\\', '/')).Where(n => n.StartsWith("Finance/", StringComparison.Ordinal)).Select(n => n["Finance/".Length..]);

    private static string ReadSource(string name)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resource = assembly.GetManifestResourceNames().First(n => n.Replace('\\', '/') == name);
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return reader.ReadToEnd();
    }

    // The name is also the one of the local data folder: each program keeps its own.
    private static string Rename(string text, string space) => text.Replace($"GBNEWS-{Original}", Original).Replace(Original, space);

    [GeneratedRegex("<PackageReference Include=\"([^\"]+)\" Version=\"[^\"]+\" />")]
    private static partial Regex PackagePattern();
}
