using System;
using System.IO;

namespace OmniAI.Desktop;

/// <summary>
/// Retient si l'utilisateur a accepté l'avis légal courant. L'information est conservée
/// dans un petit fichier du dossier de données locales de l'utilisateur, afin que l'avis
/// ne soit affiché qu'à la première utilisation (et de nouveau si la version de l'avis change).
/// </summary>
internal static class LegalGate
{
    /// <summary>La version de l'avis légal. À incrémenter quand les mentions changent.</summary>
    public const string Version = "2026-12";

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "OmniAIStudio", "legal.txt");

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
            // L'acceptation n'a pas pu être enregistrée ; le choix ne vaut que pour cette session.
        }
    }
}
