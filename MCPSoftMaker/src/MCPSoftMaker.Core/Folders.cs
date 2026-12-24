namespace MCPSoftMaker.Core;

internal static class Folders
{
    private static readonly char[] Refused = [':', '*', '?', '"', '<', '>', '|', .. Enumerable.Range(0, 32).Select(c => (char)c)];

    /// <summary>Deletes a folder that MCPSoftMaker has written. Git marks its files as read-only.</summary>
    public static void Delete(string folder)
    {
        if (!Directory.Exists(folder)) return;
        foreach (var file in new DirectoryInfo(folder).EnumerateFiles("*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
        {
            if (file.IsReadOnly) file.IsReadOnly = false;
        }
        Directory.Delete(folder, true);
    }

    /// <summary>The full path of a file inside a folder. Refuses a path that would leave it, and the Git data.</summary>
    public static string Inside(string folder, string relative)
    {
        var parts = relative.Replace('\\', '/').Split('/');
        var root = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
        var valid = parts.All(p => p.Length > 0 && p is not ("." or "..") && p.IndexOfAny(Refused) < 0 && !p.EndsWith('.') && !p.EndsWith(' ')
                                   && !p.Equals(".git", StringComparison.OrdinalIgnoreCase));
        var full = valid ? Path.GetFullPath(Path.Combine(root, Path.Combine(parts))) : "";
        return full.StartsWith(root, StringComparison.OrdinalIgnoreCase)
            ? full
            : throw new InvalidOperationException($"The file \"{relative}\" is refused: its path is not inside the project.");
    }
}
