using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.Languages;

/// <param name="Fonts">The fonts of Windows that draw this writing. Inter, the font of the program, holds the others.</param>
public sealed record InterfaceLanguage(string Code, string Name, string Fonts = "")
{
    public override string ToString() => Name;
}

/// <summary>
/// The language of the interface. The program writes everything in English, and each text is translated where it is shown:
/// the English text is the key of the dictionaries, the JSON files of this folder. A text without translation stays in English.
/// </summary>
/// <remarks>
/// A key can hold the parts that change: "{0} is opening." A part written {0:t} is translated too.
/// The MCP server always answers in English.
/// </remarks>
public sealed partial class Translator : INotifyPropertyChanged
{
    private readonly Dictionary<string, Dictionary<string, string>> _dictionaries = [];
    private readonly Dictionary<string, (Regex Pattern, string Key)[]> _patterns = [];

    public static IReadOnlyList<InterfaceLanguage> Languages { get; } =
    [
        new("en", "English"), new("fr", "Français"), new("de", "Deutsch"), new("it", "Italiano"), new("es", "Español"), new("pt", "Português"),
        new("zh", "中文", "Microsoft YaHei UI, PingFang SC, Noto Sans CJK SC"), new("ja", "日本語", "Yu Gothic UI, Meiryo UI, Hiragino Sans, Noto Sans CJK JP"),
        new("ar", "العربية", "Segoe UI, Geeza Pro, Noto Sans Arabic"), new("ru", "Русский"),
        new("hi", "हिन्दी", "Nirmala UI, Noto Sans Devanagari")
    ];

    private Translator() => Language = Languages[0];

    public static Translator Current { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public InterfaceLanguage Language { get; private set; }

    public bool IsEnglish => Language.Code == "en";

    public void Use(string code)
    {
        var language = Languages.FirstOrDefault(l => l.Code == code) ?? Languages[0];
        if (language == Language) return;
        Language = language;
        PropertyChanged?.Invoke(this, new(nameof(Language)));
    }

    /// <summary>Shorter than Current.Translate, for the texts that the program puts together.</summary>
    public static string T(string english) => Current.Translate(english);

    /// <summary>The translation of a key, with its parts in place.</summary>
    public static string T(string key, params object[] parts) =>
        Current.Mark(string.Format(CultureInfo.InvariantCulture, Plain(Current.Words.GetValueOrDefault(key, key)), parts));

    public string Translate(string? english) => Find(english) is { } text ? Mark(text) : english ?? "";

    /// <summary>True when the current language has this text, whole or through a key with parts.</summary>
    public bool Knows(string english) => IsEnglish || Find(english) is not null;

    /// <summary>The keys and the texts of a language.</summary>
    public IReadOnlyDictionary<string, string> Dictionary(string code)
    {
        if (_dictionaries.TryGetValue(code, out var found)) return found;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Languages.{code}.json");
        return _dictionaries[code] = stream is null ? [] : JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? [];
    }

    // An Arabic text is read from right to left, but keeps its place: these two signs isolate it from what is around.
    private string Mark(string text) => Language.Code == "ar" ? $"\u2067{text}\u2069" : text;

    private IReadOnlyDictionary<string, string> Words => IsEnglish ? new Dictionary<string, string>() : Dictionary(Language.Code);

    private string? Find(string? english)
    {
        if (IsEnglish || string.IsNullOrWhiteSpace(english)) return null;
        var words = Words;
        if (words.TryGetValue(english, out var whole) && !whole.Contains("{0")) return whole;
        foreach (var (pattern, key) in Patterns())
        {
            var match = pattern.Match(english);
            if (match.Success) return PartPattern().Replace(words[key], part =>
            {
                var value = match.Groups["p" + part.Groups[1].Value].Value;
                return part.Groups[2].Success ? Find(value) ?? value : value;
            });
        }
        // Two spaces separate the messages shown together.
        return english.Contains(".  ") && english.Split("  ") is var messages && messages.Any(m => Find(m) is not null)
            ? string.Join("  ", messages.Select(m => Find(m) ?? m))
            : null;
    }

    /// <summary>The keys that hold parts, the most precise ones first.</summary>
    private (Regex Pattern, string Key)[] Patterns()
    {
        if (_patterns.TryGetValue(Language.Code, out var found)) return found;
        return _patterns[Language.Code] = Dictionary(Language.Code).Keys.Where(k => PartPattern().IsMatch(k))
            .OrderByDescending(k => PartPattern().Replace(k, "").Length)
            .Select(k => (new Regex(ToPattern(k), RegexOptions.Singleline | RegexOptions.CultureInvariant), k)).ToArray();

        static string ToPattern(string key)
        {
            var pattern = new StringBuilder(@"\A");
            var end = 0;
            foreach (Match part in PartPattern().Matches(key))
            {
                pattern.Append(Regex.Escape(key[end..part.Index])).Append($"(?<p{part.Groups[1].Value}>.+?)");
                end = part.Index + part.Length;
            }
            return pattern.Append(Regex.Escape(key[end..])).Append(@"\z").ToString();
        }
    }

    private static string Plain(string key) => PartPattern().Replace(key, "{$1}");

    [GeneratedRegex(@"\{(\d)(:t)?\}")] private static partial Regex PartPattern();

    // -------------------------------------------- The choice of the user

    /// <summary>Beside the database: a copy of its folder keeps the language.</summary>
    private static string ChoiceFile(MetadataStore store) => Path.Combine(Path.GetDirectoryName(store.DatabasePath)!, "language.txt");

    public void Load(MetadataStore store)
    {
        try
        {
            var file = ChoiceFile(store);
            Use(File.Exists(file) ? File.ReadAllText(file).Trim() : "en");
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Use("en");
        }
    }

    public void Save(MetadataStore store)
    {
        try
        {
            File.WriteAllText(ChoiceFile(store), Language.Code);
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            // The language still changes until the program is closed.
        }
    }
}
