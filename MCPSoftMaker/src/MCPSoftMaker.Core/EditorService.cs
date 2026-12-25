using System.Diagnostics;

namespace MCPSoftMaker.Core;

/// <param name="CommandLine">Program that installs extensions, or null when the editor has none.</param>
public sealed record EditorInfo(string Id, string Name, string Program, string? CommandLine);

/// <summary>Finds the installed editors, installs their extensions and opens projects.</summary>
public static class EditorService
{
    public static IReadOnlyList<EditorInfo> Detect()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var programs = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var editors = new List<EditorInfo>();

        AddCodeLike("vscode", "Visual Studio Code", "Code.exe", "code",
            Path.Combine(local, "Programs", "Microsoft VS Code"), Path.Combine(programs, "Microsoft VS Code"));
        AddCodeLike("cursor", "Cursor", "Cursor.exe", "cursor",
            Path.Combine(local, "Programs", "cursor"), Path.Combine(programs, "cursor"));

        if (FindVisualStudio() is { } visualStudio)
        {
            editors.Add(new EditorInfo("visualstudio", "Visual Studio", visualStudio, null));
        }
        if (FindRider() is { } rider)
        {
            editors.Add(new EditorInfo("rider", "JetBrains Rider", rider, null));
        }
        return editors;

        void AddCodeLike(string id, string name, string program, string command, params string[] folders)
        {
            foreach (var folder in folders)
            {
                var path = Path.Combine(folder, program);
                var line = new[] { "bin", Path.Combine("resources", "app", "bin") }
                    .Select(bin => Path.Combine(folder, bin, command + ".cmd"))
                    .FirstOrDefault(File.Exists);
                if (File.Exists(path))
                {
                    editors.Add(new EditorInfo(id, name, path, line));
                    return;
                }
            }
            if (OperatingSystem.IsWindows()) return;
            // On a Mac, the command is inside the application until the user adds it to the terminal.
            var bundle = Path.Combine($"{name}.app", "Contents", "Resources", "app", "bin", command);
            if ((ProcessRunner.FindOnPath(command) ?? Applications().Select(a => Path.Combine(a, bundle)).FirstOrDefault(File.Exists)) is { } found)
            {
                editors.Add(new EditorInfo(id, name, found, found));
            }
        }
    }

    public static IReadOnlyList<string> ExtensionsFor(SoftProject project, bool docker, IEnumerable<string> storages) =>
    [
        .. Catalog.Language(project.Language).Extensions,
        .. Catalog.Framework(project.Framework).Extensions ?? [],
        .. docker ? new[] { "ms-azuretools.vscode-docker" } : [],
        .. storages.Contains("SQLite") ? new[] { "qwtel.sqlite-viewer" } : [],
        "anthropic.claude-code"
    ];

    /// <summary>Installs the missing extensions and returns the ones that failed.</summary>
    public static async Task<IReadOnlyList<string>> InstallExtensionsAsync(
        EditorInfo editor, IEnumerable<string> extensions, IProgress<string>? progress, CancellationToken token)
    {
        if (editor.CommandLine is null)
        {
            return [];
        }

        var list = await ProcessRunner.RunAsync(
            editor.CommandLine, ["--list-extensions"], timeout: TimeSpan.FromMinutes(1), cancellationToken: token);
        var installed = list.Output
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var failures = new List<string>();
        foreach (var extension in extensions)
        {
            if (installed.Contains(extension))
            {
                progress?.Report($"Extension {extension}: already installed.");
                continue;
            }
            progress?.Report($"Extension {extension}: installing...");
            var result = await ProcessRunner.RunAsync(
                editor.CommandLine, ["--install-extension", extension],
                timeout: TimeSpan.FromMinutes(4), cancellationToken: token);
            if (!result.Success)
            {
                failures.Add(extension);
                progress?.Report($"Extension {extension}: failed. {result.Message}");
            }
        }
        return failures;
    }

    public static void Open(EditorInfo editor, string folder)
    {
        var target = editor.Id is "visualstudio" or "rider"
            ? Directory.EnumerateFiles(folder, "*.slnx").FirstOrDefault() ?? folder
            : folder;
        var start = new ProcessStartInfo(editor.Program) { UseShellExecute = false };
        start.ArgumentList.Add(target);
        // Set when Claude Code opened this interface from an editor: they would tie the new window to that editor.
        foreach (var name in start.Environment.Keys
                     .Where(n => n == "ELECTRON_RUN_AS_NODE" || n.StartsWith("VSCODE_", StringComparison.OrdinalIgnoreCase)).ToArray())
        {
            start.Environment.Remove(name);
        }
        Process.Start(start)?.Dispose();
    }

    private static string[] Applications() => OperatingSystem.IsMacOS()
        ? ["/Applications", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Applications")] : [];

    private static string? FindRider() => ProcessRunner.FindOnPath("rider64.exe", "rider", "rider.sh")
        ?? Applications().Select(a => Path.Combine(a, "Rider.app", "Contents", "MacOS", "rider")).FirstOrDefault(File.Exists)
        // The folder where JetBrains Toolbox writes its commands on Linux.
        ?? new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "JetBrains", "Toolbox", "scripts", "rider") }
            .FirstOrDefault(f => !OperatingSystem.IsWindows() && File.Exists(f));

    private static string? FindVisualStudio()
    {
        var locator = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Microsoft Visual Studio", "Installer", "vswhere.exe");
        if (!OperatingSystem.IsWindows() || !File.Exists(locator))
        {
            return null;
        }

        using var process = Process.Start(new ProcessStartInfo(locator, "-latest -property productPath")
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true
        });
        var path = process?.StandardOutput.ReadToEnd().Trim();
        return File.Exists(path) ? path : null;
    }
}
