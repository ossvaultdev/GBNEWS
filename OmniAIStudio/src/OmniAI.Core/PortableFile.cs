namespace OmniAI.Core;

/// <summary>
/// File-name rules that are the same on every system, so a project made on one computer opens on
/// another. <see cref="Path.GetInvalidFileNameChars"/> depends on the system (on Linux and macOS it
/// accepts characters such as ':' that Windows forbids), which made names behave differently per OS.
/// </summary>
public static class PortableFile
{
    /// <summary>Characters forbidden in a file name on any supported system (the Windows set, a superset of the Unix one).</summary>
    public static readonly char[] InvalidNameChars =
        [.. Enumerable.Range(0, 32).Select(i => (char)i), '<', '>', ':', '"', '/', '\\', '|', '?', '*'];

    /// <summary>A plain file name: not empty or blank, not "." or "..", with no path separator or forbidden character.</summary>
    public static bool IsSimpleName(string? name) =>
        !string.IsNullOrWhiteSpace(name)
        && Path.GetFileName(name) == name
        && name is not ("." or "..")
        && name.IndexOfAny(InvalidNameChars) < 0;
}
