using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MCPSoftMaker.Installer.Core;

/// <summary>What the user chose in the wizard.</summary>
public sealed record InstallChoices(bool DesktopShortcut, IReadOnlyList<Integrations.Target> Integrations);

/// <summary>Copies the files, makes the shortcuts and registers the MCP server. Works on Windows, Linux and macOS.</summary>
public static class InstallerEngine
{
    public static async Task InstallAsync(InstallChoices choices, Action<string> log)
    {
        var payload = InstallPaths.PayloadFolder;
        if (!Directory.Exists(payload) || !Directory.EnumerateFileSystemEntries(payload).Any())
        {
            throw new InvalidOperationException("The payload was not found next to this installer.");
        }
        EnsureClosed();

        await Task.Run(() =>
        {
            log("Copying the files...");
            var target = InstallPaths.TargetFolder;
            if (Directory.Exists(target)) DeleteFolder(target);
            CopyFolder(payload, target);
            MarkExecutable(target);
            WriteMacBundle();
        });

        log("Making the shortcuts...");
        InstallPaths.CreateShortcuts();

        foreach (var integration in choices.Integrations)
        {
            log($"Adding to {integration}...");
            Integrations.Add(integration, InstallPaths.Program, _ => { });
        }
        if (!choices.DesktopShortcut) TryDelete(InstallPaths.DesktopShortcut);
    }

    public static Task RepairAsync(InstallChoices choices, Action<string> log) => InstallAsync(choices, log);

    public static async Task UninstallAsync(Action<string> log)
    {
        if (!InstallPaths.IsInstalled) throw new InvalidOperationException("MCPSoftMaker is not installed yet.");
        EnsureClosed();
        foreach (var integration in Integrations.All)
        {
            log($"Removing from {integration}...");
            try { Integrations.Remove(integration, _ => { }); }
            catch (Exception exception) when (exception is InvalidOperationException or IOException) { }
        }
        log("Removing the shortcuts...");
        InstallPaths.RemoveShortcuts();
        await Task.Run(() =>
        {
            log("Removing the files...");
            if (OperatingSystem.IsMacOS()) DeleteFolder(InstallPaths.MacBundle);
            else DeleteFolder(InstallPaths.TargetFolder);
        });
    }

    // ------------------------------------------------- helpers

    private static void EnsureClosed()
    {
        foreach (var process in Process.GetProcessesByName("MCPSoftMaker"))
        {
            try
            {
                if (process.MainModule?.FileName is { } file && file.StartsWith(InstallPaths.TargetFolder, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Close MCPSoftMaker and the Claude Code sessions that use it, then try again.");
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // A process we are not allowed to inspect is not the one we installed.
            }
            finally
            {
                process.Dispose();
            }
        }
    }

    private static void CopyFolder(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(source, file);
            var target = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
        }
    }

    private static void DeleteFolder(string folder)
    {
        if (!Directory.Exists(folder)) return;
        foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
        {
            try { File.SetAttributes(file, FileAttributes.Normal); } catch (IOException) { }
        }
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                Directory.Delete(folder, true);
                return;
            }
            catch (Exception exception) when (attempt < 10 && exception is IOException or UnauthorizedAccessException)
            {
                System.Threading.Thread.Sleep(300);
            }
        }
    }

    private static void MarkExecutable(string target)
    {
        if (OperatingSystem.IsWindows()) return;
        var program = Path.Combine(target, "MCPSoftMaker");
        if (File.Exists(program)) InstallPaths.TryMakeExecutable(program);
    }

    /// <summary>On macOS the files live inside an .app bundle: it needs an Info.plist to appear as an application.</summary>
    private static void WriteMacBundle()
    {
        if (!OperatingSystem.IsMacOS()) return;
        var contents = Path.GetDirectoryName(InstallPaths.TargetFolder)!; // .../MCPSoftMaker.app/Contents
        Directory.CreateDirectory(Path.Combine(contents, "Resources"));
        var icon = Path.Combine(InstallPaths.TargetFolder, "softmaker.png");
        if (File.Exists(icon))
        {
            try
            {
                using var sips = Process.Start(new ProcessStartInfo("sips", $"-s format icns \"{icon}\" --out \"{Path.Combine(contents, "Resources", "softmaker.icns")}\"") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true });
                sips?.WaitForExit(15000);
            }
            catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception) { }
        }
        File.WriteAllText(Path.Combine(contents, "Info.plist"),
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
            "<!DOCTYPE plist PUBLIC \"-//Apple//DTD PLIST 1.0//EN\" \"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n" +
            "<plist version=\"1.0\"><dict>\n" +
            "  <key>CFBundleName</key><string>MCPSoftMaker</string>\n" +
            "  <key>CFBundleIdentifier</key><string>app.mcpsoftmaker</string>\n" +
            "  <key>CFBundleExecutable</key><string>MCPSoftMaker</string>\n" +
            "  <key>CFBundleIconFile</key><string>softmaker</string>\n" +
            "  <key>CFBundlePackageType</key><string>APPL</string>\n" +
            "  <key>CFBundleShortVersionString</key><string>1.0</string>\n" +
            "  <key>NSHighResolutionCapable</key><true/>\n" +
            "</dict></plist>\n");
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch (IOException) { }
    }
}
