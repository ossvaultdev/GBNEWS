using System.Globalization;

namespace OmniAI.Core.Localization;

/// <summary>The texts of the program. The English text is the key; <see cref="FrenchTexts"/> translates it.</summary>
public static partial class UiText
{
    public const string English = "en";
    public const string French = "fr";

    public static string Language { get; private set; } = English;

    /// <summary>For a web site that serves several languages at once: the texts follow the culture of each request.</summary>
    public static bool FollowsThread { get; set; }

    public static bool IsFrench =>
        (FollowsThread ? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName : Language) == French;

    public static CultureInfo Culture
    {
        get => FollowsThread ? CultureInfo.CurrentCulture : field;
        private set;
    } = CultureInfo.GetCultureInfo("en-GB");

    public static event Action? LanguageChanged;

    /// <summary>The language of the computer when the program supports it, English otherwise.</summary>
    public static string DefaultLanguage =>
        CultureInfo.InstalledUICulture.TwoLetterISOLanguageName == French ? French : English;

    public static void SetLanguage(string? language)
    {
        var chosen = language == French ? French : English;
        if (chosen == Language)
        {
            return;
        }

        Language = chosen;
        Culture = CultureInfo.GetCultureInfo(chosen == French ? "fr-FR" : "en-GB");
        LanguageChanged?.Invoke();
    }

    public static string T(string english) =>
        IsFrench && FrenchTexts.TryGetValue(english, out var french) ? french : english;

    /// <summary>A text with values, such as "{0} models".</summary>
    public static string F(string english, params object?[] values) =>
        string.Format(Culture, T(english), values);

    /// <summary>A size for a person, such as "2.3 GB".</summary>
    public static string Size(long bytes) => bytes switch
    {
        >= 1_000_000_000 => F("{0} GB", (bytes / 1e9).ToString("0.0", Culture)),
        >= 1_000_000 => F("{0} MB", (bytes / 1e6).ToString("0", Culture)),
        _ => F("{0} KB", Math.Ceiling(bytes / 1e3).ToString("0", Culture))
    };
}
