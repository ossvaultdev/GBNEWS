using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using LMMarketPulse.Forecasting;
using LMMarketPulse.MarketData;

namespace LMMarketPulse.Tests;

[Collection("Language")]
public sealed class LanguageTests(UiThread ui)
{
    private static string Source([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", ".."));

    [Fact]
    public void EveryText_IsTranslated()
    {
        var separator = Path.DirectorySeparatorChar;
        var files = Directory.GetFiles(Source(), "*.*", SearchOption.AllDirectories)
            .Where(file => file.EndsWith(".cs") || file.EndsWith(".axaml"))
            .Where(file => !new[] { "obj", "bin", "tests" }.Any(folder => file.Contains($"{separator}{folder}{separator}")))
            .Select(File.ReadAllText)
            .ToArray();
        var keys = files
            .SelectMany(text => Regex.Matches(text, "\\bUiText\\.[TF]\\(\\s*\"((?:[^\"\\\\]|\\\\.)*)\"")
                .Select(match => Regex.Unescape(match.Groups[1].Value))
                .Concat(Regex.Matches(text, "\\{local:T '([^']*)'").Select(match => match.Groups[1].Value.Replace("&amp;", "&"))))
            .ToHashSet();

        Assert.True(keys.Count > 200);
        Assert.Empty(keys.Except(UiText.FrenchTexts.Keys));
        static string Values(string text) =>
            string.Join(",", Regex.Matches(text, @"\{\d[^}]*\}").Select(match => match.Value).Order());
        Assert.All(UiText.FrenchTexts, item => Assert.Equal(Values(item.Key), Values(item.Value)));
    }

    [Fact]
    public void Window_HasNoTextOutsideTheDictionary()
    {
        var xaml = File.ReadAllText(Path.Combine(Source(), "MainWindow.axaml"));
        var literals = Regex.Matches(xaml, "\\b(?:Text|Content|ToolTip\\.Tip|PlaceholderText|Header|Title)=\"([^\"{]*[A-Za-z]{2}[^\"{]*)\"")
            .Select(match => match.Groups[1].Value)
            .Distinct();
        // Names that are the same in both languages.
        Assert.Empty(literals.Except(["LM", "FR", "EN", "ID", "OHLC", "EMA", "MACD", "RSI", "Ichimoku", "DMI", "ADX", "ARIMA (1,1,0)"]));
    }

    [Fact]
    public void EconomicSeries_AreTranslated()
    {
        string[] same = ["S&P 500", "EUR/USD", "USD"];
        Assert.All(MacroEconomicClient.Catalog, series =>
            Assert.All([series.Name, series.Category, series.Unit], text =>
                Assert.True(UiText.FrenchTexts.ContainsKey(text) || same.Contains(text), text)));
    }

    [Fact]
    public Task Catalog_HasNoFrenchNameLeft() => ui.Run(() =>
    {
        Assert.Contains(MarketInstrumentCatalog.All, market => market.Name == "Precious metals");
        UiText.SetLanguage(UiText.French);
        Assert.Equal("Métaux précieux", UiText.T("Precious metals"));
        Assert.Equal("Or", UiText.T("Gold"));
    });

    [Fact]
    public Task Messages_FollowTheLanguage() => ui.Run(() =>
    {
        string Failure() => Assert.Throws<InvalidOperationException>(
            () => AdditionalForecastModels.MovingAverage([1, double.NaN], 3, 2)).Message;
        Assert.Equal("All observations must be finite numbers.", Failure());
        UiText.SetLanguage(UiText.French);
        Assert.Equal("Toutes les observations doivent être des nombres finis.", Failure());
        Assert.Equal("Régression linéaire (fenêtre tout l’historique)", UiText.Words("Linear regression (window all history)"));
        Assert.Equal("0.5 par action (dernier connu)", UiText.Words("0.5 per share (latest available)"));
        Assert.Equal("-2.0 Négatif", SentimentBoundTextConverter.Format(-2));
    });

    [Fact]
    public Task Bound_IsReadInBothLanguages() => ui.Run(() =>
    {
        var converter = new SentimentBoundTextConverter();
        foreach (var language in new[] { UiText.English, UiText.French })
        {
            UiText.SetLanguage(language);
            var text = converter.ConvertBack(3.5m, typeof(string), null, UiText.Culture);
            Assert.Equal(3.5m, converter.Convert(text, typeof(decimal), null, UiText.Culture));
        }
    });
}
