using System.Text.Json;
using System.Text.Json.Serialization;

namespace OmniAI.Core.Settings;

/// <summary>The settings of the user, kept in a small file of the local application data.</summary>
public sealed class StudioSettings
{
    public const string OllamaProvider = "ollama";
    public const string CompatibleProvider = "openai-compatible";
    public const string DefaultOllamaAddress = "http://127.0.0.1:11434";
    public const string DefaultComfyAddress = "http://127.0.0.1:8188";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public string? Language { get; set; }

    public string ChatProvider { get; set; } = OllamaProvider;

    // "localhost" tries IPv6 first, which costs two seconds for every new connection on Windows.
    public string OllamaAddress { get; set; } = DefaultOllamaAddress;

    /// <summary>The program of Ollama. Empty: found automatically.</summary>
    public string OllamaPath { get; set; } = string.Empty;

    public bool StartOllamaAutomatically { get; set; }

    public string CompatibleAddress { get; set; } = "http://127.0.0.1:1234/v1";

    /// <summary>Never written to the disk.</summary>
    [JsonIgnore]
    public string ApiKey { get; set; } = string.Empty;

    public string SystemPrompt { get; set; } = string.Empty;

    public decimal Temperature { get; set; } = 0.7m;

    public decimal TopP { get; set; } = 0.9m;

    public decimal ContextLength { get; set; } = 4096;

    public decimal MaximumTokens { get; set; } = 1024;

    public string ComfyAddress { get; set; } = DefaultComfyAddress;

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "OmniAIStudio",
        "settings.json");

    /// <summary>The file of these settings. Null: they are not kept.</summary>
    private string? _path;

    public static StudioSettings Load(string? path = null)
    {
        path ??= DefaultPath;
        StudioSettings? settings = null;
        try
        {
            settings = JsonSerializer.Deserialize<StudioSettings>(File.ReadAllText(path));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            // The first use, or a damaged file.
        }

        settings ??= new StudioSettings();
        settings._path = path;
        return settings;
    }

    public void Save(string? path = null)
    {
        path ??= _path;
        if (path is null)
        {
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }

    /// <summary>The address of a server, ready to be completed with a path.</summary>
    public static Uri ServerUri(string address)
    {
        if (!Uri.TryCreate(address.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException(
                Localization.UiText.F("“{0}” is not a valid HTTP or HTTPS address.", address));
        }

        return uri;
    }
}
