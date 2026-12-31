using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace LMMarketPulse;

/// <summary>The texts of the program. The English text is the key; <see cref="FrenchTexts"/> translates it.</summary>
public static partial class UiText
{
    public const string English = "en";
    public const string French = "fr";

    // The parts of a text that comes from the data, such as "0.5 per share": the longest first.
    private static readonly string[] Terms =
    [
        "per share (latest available)", "per share", "Latest dividend date available", "Stock split", "Dividend",
        "Linear regression", "Moving average", "max period", "all history", "window", "context"
    ];

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LMMarketPulse", "language.txt");

    public static string Language { get; private set; } = English;

    public static bool IsFrench => Language == French;

    public static CultureInfo Culture { get; private set; } = CultureInfo.GetCultureInfo("en-GB");

    public static event Action? LanguageChanged;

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

    /// <summary>The language chosen last time, or that of the computer when the program supports it.</summary>
    public static string ReadChoice()
    {
        try
        {
            if (File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() is English or French)
            {
                return File.ReadAllText(FilePath).Trim();
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The language of the computer is used.
        }

        return CultureInfo.InstalledUICulture.TwoLetterISOLanguageName == French ? French : English;
    }

    public static void SaveChoice()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, Language);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Could not store the language; the choice holds for this run only.
        }
    }

    public static string T(string english) =>
        IsFrench && FrenchTexts.TryGetValue(english, out var french) ? french : english;

    /// <summary>A text with values, such as "{0} observations".</summary>
    public static string F(string english, params object?[] values) =>
        string.Format(Culture, T(english), values);

    /// <summary>Translates the known words of a text made by the calculations or read from the saved data.</summary>
    public static string Words(string text) =>
        IsFrench ? Terms.Aggregate(text, (current, term) => current.Replace(term, T(term))) : text;
}
