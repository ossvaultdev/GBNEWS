using System.Reflection;
using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

/// <summary>Gives the financial functions of LM Market Pulse to the project of the user.</summary>
public sealed partial class FinanceService(DesignService design)
{
    /// <summary>The framework that copies the whole LM Market Pulse application.</summary>
    public const string Application = "marketpulse";
    private const string Original = "LMMarketPulse";

    // Everything except the windows and the charts.
    private static readonly string[] Forecasting =
        ["AdditionalForecastModels.cs", "ChronosBoltForecastClient.cs", "LinearTrendForecaster.cs", "RollingWindow.cs", "TechnicalIndicatorForecaster.cs"];

    /// <summary>
    /// Adds the library of financial functions and the screens that use them: prices and forecasts, news, economy.
    /// Screens that already exist are kept. A phone reads the data from the REST server, which holds the library.
    /// </summary>
    public Screen AddFrame(SoftProject project)
    {
        design.EnsureUnlocked(project.Id);
        if (project.Framework != Application) AddLibrary(project);
        if (ModelProject.HasServer(project)) ModelProject.WriteServer(project, design.Store.Models(project.Id));
        else if (project.Type == ProjectType.Mobile) ModelProject.WriteServer(project, design.Store.Models(project.Id));
        return new DomainService(design).Draw(project, DomainService.Find(DomainService.Finance));
    }

    /// <summary>Writes the library alone, for a design that already has its screens.</summary>
    public static void AddLibrary(SoftProject project) => ModelProject.WriteFinance(project, LibraryFiles(project));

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
