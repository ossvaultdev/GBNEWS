using System.Globalization;

namespace GBNews_PRJ1.Localization;

/// <summary>The texts of the pages. The English text is the key; <see cref="FrenchTexts"/> translates it.</summary>
public static partial class UiText
{
    public const string English = "en-GB";
    public const string French = "fr-FR";

    public static bool IsFrench => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "fr";
    public static string LanguageCode => IsFrench ? "fr" : "en";

    /// <summary>A text in the language of the page.</summary>
    public static string T(string english) =>
        IsFrench && FrenchTexts.TryGetValue(english, out var french) ? french : english;

    /// <summary>A text with values, such as "{0} rows".</summary>
    public static string F(string english, params object?[] values) =>
        string.Format(CultureInfo.CurrentCulture, T(english), values);
}
