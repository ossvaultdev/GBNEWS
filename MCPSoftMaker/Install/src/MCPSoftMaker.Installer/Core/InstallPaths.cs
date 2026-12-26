using System;
using System.Diagnostics;
using System.IO;

namespace MCPSoftMaker.Installer.Core;

/// <summary>Where MCPSoftMaker is installed, and the program that starts it, on each operating system.</summary>
public static class InstallPaths
{
    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    /// <summary>The folder that holds the installed files.</summary>
    public static string TargetFolder
    {
        get
        {
            if (OperatingSystem.IsWindows())
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "MCPSoftMaker");
            }
            if (OperatingSystem.IsMacOS())
            {
                return Path.Combine(Home, "Applications", "MCPSoftMaker.app", "Contents", "MacOS");
            }
            return Path.Combine(Home, ".local", "opt", "mcpsoftmaker");
        }
    }

    /// <summary>The program the user and the editors start. On a phone-less computer this is the MCPSoftMaker executable itself.</summary>
    public static string Program => Path.Combine(TargetFolder, OperatingSystem.IsWindows() ? "MCPSoftMaker.exe" : "MCPSoftMaker");

    /// <summary>The whole app bundle on macOS, which uninstall removes.</summary>
    public static string MacBundle => Path.Combine(Home, "Applications", "MCPSoftMaker.app");

    public static string DesktopShortcut => OperatingSystem.IsWindows()
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "MCPSoftMaker.lnk")
        : Path.Combine(Home, "Desktop", "MCPSoftMaker.desktop");

    public static string LinuxMenuEntry =>
        Path.Combine(Environment.GetEnvironmentVariable("XDG_DATA_HOME") ?? Path.Combine(Home, ".local", "share"), "applications", "mcpsoftmaker.desktop");

    public static bool IsInstalled => File.Exists(Program);

    /// <summary>The files to copy, found in a "payload" folder beside the installer.</summary>
    public static string PayloadFolder
    {
        get
        {
            var beside = Path.Combine(AppContext.BaseDirectory, "payload");
            if (Directory.Exists(beside)) return beside;
            // When run from "dotnet run", the payload sits beside the project.
            var development = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "payload");
            return Path.GetFullPath(development);
        }
    }

    /// <summary>Makes a shortcut on the desktop (and, on Linux, in the applications menu) that starts the program.</summary>
    public static void CreateShortcuts()
    {
        if (OperatingSystem.IsWindows())
        {
            CreateWindowsShortcut(DesktopShortcut);
            return;
        }
        if (OperatingSystem.IsMacOS()) return; // The .app bundle is the shortcut.

        var entry =
            "[Desktop Entry]\n" +
            "Type=Application\n" +
            "Name=MCPSoftMaker\n" +
            "Comment=Design programs and have Claude Code write them\n" +
            $"Exec=\"{Program}\"\n" +
            $"Icon={Path.Combine(TargetFolder, "softmaker.png")}\n" +
            "Terminal=false\n" +
            "Categories=Development;\n";
        foreach (var path in new[] { LinuxMenuEntry, DesktopShortcut })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, entry);
            TryMakeExecutable(path);
        }
    }

    public static void RemoveShortcuts()
    {
        foreach (var path in new[] { DesktopShortcut, LinuxMenuEntry })
        {
            try { if (File.Exists(path)) File.Delete(path); } catch (IOException) { }
        }
    }

    public static void TryMakeExecutable(string path)
    {
        if (OperatingSystem.IsWindows()) return;
        try
        {
            using var chmod = Process.Start(new ProcessStartInfo("chmod", $"+x \"{path}\"") { UseShellExecute = false });
            chmod?.WaitForExit(5000);
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // Not fatal: the file is still installed.
        }
    }

    /// <summary>Writes a Windows .lnk without a COM reference, through a tiny Windows Script Host script.</summary>
    private static void CreateWindowsShortcut(string shortcutPath)
    {
        var script = Path.Combine(Path.GetTempPath(), "mcpsoftmaker-shortcut.vbs");
        var text =
            "Set s = CreateObject(\"WScript.Shell\")\n" +
            $"Set k = s.CreateShortcut(\"{shortcutPath}\")\n" +
            $"k.TargetPath = \"{Program}\"\n" +
            $"k.WorkingDirectory = \"{TargetFolder}\"\n" +
            "k.Description = \"Design programs and have Claude Code write them\"\n" +
            "k.Save\n";
        File.WriteAllText(script, text);
        try
        {
            using var process = Process.Start(new ProcessStartInfo("wscript.exe", $"//Nologo \"{script}\"") { UseShellExecute = false });
            process?.WaitForExit(10000);
        }
        finally
        {
            try { File.Delete(script); } catch (IOException) { }
        }
    }
}
