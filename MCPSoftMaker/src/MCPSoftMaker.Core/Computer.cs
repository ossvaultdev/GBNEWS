using System.ComponentModel;
using System.Diagnostics;

namespace MCPSoftMaker.Core;

/// <summary>What changes from one system to another: Windows, Linux, macOS and the other systems of the Unix family.</summary>
public static class Computer
{
    /// <summary>
    /// A program started from an icon does not receive the folders that a terminal adds to PATH: on macOS, npm, cargo or claude
    /// would be missing. Called once, when the program starts.
    /// </summary>
    public static void Prepare()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        Environment.SetEnvironmentVariable("PATH", Extend(Environment.GetEnvironmentVariable("PATH") ?? "", UsualFolders(home).Where(Directory.Exists)));

        // The C# programs that MCPSoftMaker builds and starts must find the same .NET, even when it is in an unusual folder.
        if (OperatingSystem.IsWindows() || Environment.GetEnvironmentVariable("DOTNET_ROOT") is { Length: > 0 }) return;
        // <root>/shared/Microsoft.NETCore.App/<version>/
        var root = Path.GetFullPath(Path.Combine(System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
        if (File.Exists(Path.Combine(root, "dotnet"))) Environment.SetEnvironmentVariable("DOTNET_ROOT", root);
    }

    private static IEnumerable<string> UsualFolders(string home)
    {
        yield return Path.Combine(home, ".cargo", "bin");
        yield return Path.Combine(home, ".local", "bin");
        if (OperatingSystem.IsWindows()) yield break;
        yield return Path.Combine(home, ".dotnet");
        yield return "/usr/local/bin";
        yield return "/usr/local/share/dotnet";
        yield return "/opt/homebrew/bin";
        yield return "/opt/local/bin";
        yield return "/snap/bin";
    }

    /// <summary>Adds the missing folders after the others: the choices of the user stay first.</summary>
    internal static string Extend(string path, IEnumerable<string> folders)
    {
        var comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        var known = path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Select(Path.TrimEndingDirectorySeparator).ToHashSet(comparer);
        return string.Join(Path.PathSeparator, new[] { path }.Where(p => p.Length > 0).Concat(folders.Where(known.Add)));
    }

    /// <summary>Opens a folder or an address with the program that the user has chosen for it. Returns the error, or nothing.</summary>
    public static string Open(string target)
    {
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true })?.Dispose();
            return "";
        }
        catch (Win32Exception exception)
        {
            // A Linux without a desktop has nothing to open it.
            return exception.Message;
        }
    }

    /// <summary>Why this system cannot start a program, or nothing when it can.</summary>
    public static string Refusal(string framework, bool windows, bool mac) => framework switch
    {
        "wpf" or "winforms" when !windows => "WPF and Windows Forms programs only start on Windows. This computer can still build them.",
        Catalog.MauiDesktop when !windows && !mac => ".NET MAUI programs for computers only start on Windows and Mac.",
        _ => ""
    };

    internal static void Check(SoftProject project)
    {
        if (Refusal(project.Framework, OperatingSystem.IsWindows(), OperatingSystem.IsMacOS()) is { Length: > 0 } reason) throw new InvalidOperationException(reason);
    }
}
