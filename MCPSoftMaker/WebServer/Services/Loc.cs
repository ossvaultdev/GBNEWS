using System.Globalization;

namespace MCPSoftMaker.WebServer.Services;

/// <summary>
/// Reads strings for the request's current culture. Pages and the layout
/// inject this and call <c>Loc["key"]</c>.
/// </summary>
public sealed class Loc
{
    private readonly Translations _texts;

    public Loc(Translations texts) => _texts = texts;

    /// <summary>The culture chosen for this request, e.g. "fr".</summary>
    public string Culture
    {
        get
        {
            var name = CultureInfo.CurrentUICulture.Name;
            var root = name.Split('-')[0].ToLowerInvariant();
            return Translations.Cultures.Contains(root) ? root : "en";
        }
    }

    public bool IsRightToLeft => _texts.IsRightToLeft(Culture);

    public string this[string key] => _texts.Get(Culture, key);

    public string Of(string culture, string key) => _texts.Get(culture, key);
}
