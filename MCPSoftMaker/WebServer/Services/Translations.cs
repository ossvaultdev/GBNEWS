using System.Collections.Concurrent;
using System.Text.Json;

namespace MCPSoftMaker.WebServer.Services;

/// <summary>
/// The site's text in the eleven languages of MCPSoftMaker. Each language is a
/// JSON file in <c>Resources</c> whose keys match the English file. English is
/// the fallback for any key a translation is missing.
/// </summary>
public sealed class Translations
{
    /// <summary>The eleven supported cultures. English is first and is the reference.</summary>
    public static readonly string[] Cultures =
        { "en", "fr", "de", "it", "es", "pt", "zh", "ja", "ar", "ru", "hi" };

    /// <summary>The cultures written right to left.</summary>
    public static readonly HashSet<string> RightToLeft = new() { "ar" };

    private readonly ConcurrentDictionary<string, Dictionary<string, string>> _byCulture = new();

    public Translations(IWebHostEnvironment env)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Resources");
        if (!Directory.Exists(folder))
            folder = Path.Combine(env.ContentRootPath, "Resources");

        foreach (var culture in Cultures)
        {
            var path = Path.Combine(folder, culture + ".json");
            var map = new Dictionary<string, string>();
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                foreach (var item in doc.RootElement.EnumerateObject())
                    map[item.Name] = item.Value.GetString() ?? "";
            }
            _byCulture[culture] = map;
        }
    }

    /// <summary>The native name of a language, for the picker.</summary>
    public string NativeName(string culture) =>
        Get(culture, "lang_native_name", culture);

    public bool IsRightToLeft(string culture) => RightToLeft.Contains(culture);

    /// <summary>The string for a key in a culture, falling back to English, then the key.</summary>
    public string Get(string culture, string key, string? fallback = null)
    {
        if (_byCulture.TryGetValue(culture, out var map) &&
            map.TryGetValue(key, out var value) && value.Length > 0)
            return value;
        if (_byCulture.TryGetValue("en", out var en) &&
            en.TryGetValue(key, out var enValue) && enValue.Length > 0)
            return enValue;
        return fallback ?? key;
    }
}
