using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using GBNews_PRJ1;
using GBNews_PRJ1.Localization;

namespace DPRM.Tests;

public partial class LanguageTests
{
    private static string Project([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", ".."));

    [Fact]
    public void EveryTextIsTranslated()
    {
        var keys = new[] { "Pages", "Tables", "Localization", "Ai" }
            .SelectMany(x => Directory.GetFiles(Path.Combine(Project(), x), "*.cs*", SearchOption.AllDirectories))
            .SelectMany(x => Keys().Matches(File.ReadAllText(x)))
            .Select(x => x.Groups[1].Value)
            .Concat(Validation.All)
            .ToHashSet();

        Assert.True(keys.Count > 200);
        Assert.Empty(keys.Except(UiText.FrenchTexts.Keys));
        Assert.Empty(UiText.FrenchTexts.Keys.Except(keys));
    }

    [Fact]
    public void TheTranslationsKeepTheValues()
    {
        static string Values(string text) => string.Join(",", Placeholders().Matches(text).Select(x => x.Value).Order());
        Assert.All(UiText.FrenchTexts, x => Assert.Equal(Values(x.Key), Values(x.Value)));
    }

    [GeneratedRegex("(?:\\b[TF]\\(|Display\\(Name = )\"([^\"]*)\"")]
    private static partial Regex Keys();

    [GeneratedRegex(@"\{\d\}")]
    private static partial Regex Placeholders();
}
