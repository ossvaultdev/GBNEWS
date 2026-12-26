using System.Text.Json;
using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

/// <summary>Demo until a license is entered, then the full version.</summary>
public enum Edition
{
    Demo,
    Full,
}

/// <summary>
/// Keeps whether this copy of MCPSoftMaker is the free demo or the full version,
/// and whether the legal notice has been accepted. Both are stored in a small
/// JSON file in the user's data folder, beside the database. A license key is
/// bought from the store website; entering a well-formed key turns the demo
/// into the full version.
/// </summary>
public sealed partial class LicenseService
{
    /// <summary>The version of the legal notice the user must accept. Bump it when the terms change.</summary>
    public const string LegalVersion = "2026-12";

    private readonly string _path;
    private State _state;

    private sealed record State
    {
        public bool Activated { get; init; }
        public string LicenseKey { get; init; } = "";
        public string AcceptedLegalVersion { get; init; } = "";
    }

    public LicenseService() : this(DefaultFolder) { }

    /// <summary>For tests: keep the settings in a folder of your own.</summary>
    public LicenseService(string folder)
    {
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "license.json");
        _state = Load();
    }

    public static string DefaultFolder =>
        Path.GetDirectoryName(MetadataStore.DefaultPath)!;

    public Edition Edition => _state.Activated ? Edition.Full : Edition.Demo;
    public bool IsFull => Edition == Edition.Full;
    public bool IsDemo => Edition == Edition.Demo;
    public string LicenseKey => _state.LicenseKey;

    /// <summary>True once the user has accepted the current legal notice.</summary>
    public bool LegalAccepted => _state.AcceptedLegalVersion == LegalVersion;

    /// <summary>A key printed by the store, for example <c>MSM-1A2B3C4D5E6F7A8B</c>.</summary>
    public static bool IsWellFormedKey(string? key) =>
        key is not null && KeyPattern().IsMatch(key.Trim());

    /// <summary>
    /// Turns the demo into the full version with a license key. Returns false if
    /// the key is not well formed. (A production build would also verify a
    /// signature on the key against an embedded public key.)
    /// </summary>
    public bool Activate(string key)
    {
        if (!IsWellFormedKey(key)) return false;
        _state = _state with { Activated = true, LicenseKey = key.Trim().ToUpperInvariant() };
        Save();
        return true;
    }

    /// <summary>Records that the user accepted the current legal notice.</summary>
    public void AcceptLegal()
    {
        _state = _state with { AcceptedLegalVersion = LegalVersion };
        Save();
    }

    /// <summary>Back to the demo and an unaccepted notice. For tests and for a reset.</summary>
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

    [GeneratedRegex(@"^MSM-[A-Z0-9]{16}$", RegexOptions.IgnoreCase)]
    private static partial Regex KeyPattern();
}
