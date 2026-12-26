using System;
using System.IO;

namespace LMMarketPulse;

/// <summary>
/// Remembers whether the user has accepted the current legal notice. It is kept in a
/// small file in the user's local application data folder, so the notice is shown only
/// on the first use (and again if the notice version changes).
/// </summary>
internal static class LegalGate
{
    /// <summary>The version of the legal notice. Bump it when the terms change.</summary>
    public const string Version = "2026-12";

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LMMarketPulse", "legal.txt");

    public static bool Accepted
    {
        get
        {
            try { return File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() == Version; }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { return false; }
        }
    }

    public static void Accept()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, Version);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Could not store the acceptance; the choice holds for this run only.
        }
    }
}
