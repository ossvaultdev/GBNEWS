using System.Text.Json;

namespace MCPSoftMaker.Core;

/// <summary>
/// Remembers whether the user has accepted the current legal notice. It is stored
/// in a small JSON file in the user's data folder, beside the database.
/// </summary>
public sealed class LegalService
{
    /// <summary>The version of the legal notice the user must accept. Bump it when the terms change.</summary>
    public const string LegalVersion = "2026-12";

    private readonly string _path;
    private State _state;

    private sealed record State
    {
        public string AcceptedLegalVersion { get; init; } = "";
    }

    public LegalService() : this(DefaultFolder) { }

    /// <summary>For tests: keep the settings in a folder of your own.</summary>
    public LegalService(string folder)
    {
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "legal.json");
        _state = Load();
    }

    public static string DefaultFolder =>
        Path.GetDirectoryName(MetadataStore.DefaultPath)!;

    /// <summary>True once the user has accepted the current legal notice.</summary>
    public bool LegalAccepted => _state.AcceptedLegalVersion == LegalVersion;

    /// <summary>Records that the user accepted the current legal notice.</summary>
    public void AcceptLegal()
    {
        _state = _state with { AcceptedLegalVersion = LegalVersion };
        Save();
    }

    /// <summary>Back to an unaccepted notice. For tests and for a reset.</summary>
    public void Reset()
    {
        _state = new State();
        Save();
    }

    private State Load()
    {
        try
        {
            return File.Exists(_path)
                ? JsonSerializer.Deserialize<State>(File.ReadAllText(_path)) ?? new State()
                : new State();
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            return new State();
        }
    }

    private void Save()
    {
        try
        {
            File.WriteAllText(_path, JsonSerializer.Serialize(_state));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The settings could not be written; the choice holds for this run only.
        }
    }
}
