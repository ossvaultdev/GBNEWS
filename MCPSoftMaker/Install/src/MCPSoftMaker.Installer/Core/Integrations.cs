using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MCPSoftMaker.Installer.Core;

/// <summary>Adds or removes the MCPSoftMaker MCP server in Claude Code, Claude Desktop, VS Code and Visual Studio.</summary>
public static class Integrations
{
    private const string ServerName = "softmaker";

    public enum Target { ClaudeCode, ClaudeDesktop, VisualStudioCode, VisualStudio }

    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private static string AppData => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    /// <summary>Registers the server so the editor starts "MCPSoftMaker --mcp" on standard input and output.</summary>
    public static void Add(Target target, string program, Action<string> log)
    {
        switch (target)
        {
            case Target.ClaudeCode:
                ClaudeCode(["mcp", "add", "--scope", "user", ServerName, "--", program, "--mcp"], log);
                break;
            case Target.ClaudeDesktop:
                WriteJson(ClaudeDesktopConfig, "mcpServers", program, withType: false, log);
                break;
            case Target.VisualStudioCode:
                WriteJson(VsCodeConfig, "servers", program, withType: true, log);
                break;
            case Target.VisualStudio:
                WriteJson(VisualStudioConfig, "servers", program, withType: true, log);
                break;
        }
    }

    public static void Remove(Target target, Action<string> log)
    {
        switch (target)
        {
            case Target.ClaudeCode:
                ClaudeCode(["mcp", "remove", "--scope", "user", ServerName], log, soft: true);
                break;
            case Target.ClaudeDesktop:
                RemoveFromJson(ClaudeDesktopConfig, "mcpServers", log);
                break;
            case Target.VisualStudioCode:
                RemoveFromJson(VsCodeConfig, "servers", log);
                break;
            case Target.VisualStudio:
                RemoveFromJson(VisualStudioConfig, "servers", log);
                break;
        }
    }

    // ----------------------------------------------------- config file locations

    private static string ClaudeDesktopConfig => OperatingSystem.IsMacOS()
        ? Path.Combine(Home, "Library", "Application Support", "Claude", "claude_desktop_config.json")
        : OperatingSystem.IsWindows()
            ? Path.Combine(AppData, "Claude", "claude_desktop_config.json")
            : Path.Combine(ConfigHome, "Claude", "claude_desktop_config.json");

    private static string VsCodeConfig => OperatingSystem.IsMacOS()
        ? Path.Combine(Home, "Library", "Application Support", "Code", "User", "mcp.json")
        : OperatingSystem.IsWindows()
            ? Path.Combine(AppData, "Code", "User", "mcp.json")
            : Path.Combine(ConfigHome, "Code", "User", "mcp.json");

    // Visual Studio reads a per-user .mcp.json from the home folder.
    private static string VisualStudioConfig => Path.Combine(Home, ".mcp.json");

    private static string ConfigHome =>
        Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") ?? Path.Combine(Home, ".config");

    // ----------------------------------------------------- Claude Code CLI

    private static void ClaudeCode(string[] arguments, Action<string> log, bool soft = false)
    {
        var claude = FindClaude();
        if (claude is null)
        {
            if (soft) return;
            throw new InvalidOperationException("Claude Code was not found. Install it, or its editor extension, and sign in.");
        }
        var info = new ProcessStartInfo(claude) { RedirectStandardError = true, RedirectStandardOutput = true, UseShellExecute = false };
        foreach (var argument in arguments) info.ArgumentList.Add(argument);
        using var process = Process.Start(info) ?? throw new InvalidOperationException("Claude Code could not be started.");
        process.WaitForExit(30000);
        if (process.ExitCode != 0 && !soft)
        {
            var message = process.StandardError.ReadToEnd().Trim();
            throw new InvalidOperationException(message.Length > 0 ? message : "Claude Code refused the MCP server. It may already be registered.");
        }
        log("Claude Code");
    }

    private static string? FindClaude()
    {
        var name = OperatingSystem.IsWindows() ? "claude.exe" : "claude";
        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            if (directory.Length == 0) continue;
            var candidate = Path.Combine(directory, name);
            if (File.Exists(candidate)) return candidate;
        }
        var local = Path.Combine(Home, ".local", "bin", name);
        if (File.Exists(local)) return local;
        foreach (var editor in new[] { ".vscode", ".cursor" })
        {
            var extensions = Path.Combine(Home, editor, "extensions");
            if (!Directory.Exists(extensions)) continue;
            foreach (var folder in Directory.EnumerateDirectories(extensions, "anthropic.claude-code-*"))
            {
                var candidate = Path.Combine(folder, "resources", "native-binary", name);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }

    // ----------------------------------------------------- JSON config files

    private static readonly JsonSerializerOptions Pretty = new() { WriteIndented = true };

    private static void WriteJson(string path, string section, string program, bool withType, Action<string> log)
    {
        var root = Read(path);
        if (root[section] is not JsonObject servers)
        {
            servers = [];
            root[section] = servers;
        }
        var entry = new JsonObject { ["command"] = program, ["args"] = new JsonArray("--mcp") };
        if (withType) entry["type"] = "stdio";
        servers[ServerName] = entry;
        Save(path, root);
        log(Path.GetFileName(path));
    }

    private static void RemoveFromJson(string path, string section, Action<string> log)
    {
        if (!File.Exists(path)) return;
        var root = Read(path);
        if (root[section] is JsonObject servers && servers.Remove(ServerName))
        {
            Save(path, root);
            log(Path.GetFileName(path));
        }
    }

    private static JsonObject Read(string path)
    {
        try
        {
            if (File.Exists(path) && JsonNode.Parse(File.ReadAllText(path)) is JsonObject existing) return existing;
        }
        catch (JsonException)
        {
            // A damaged file is replaced rather than left in the way.
        }
        return [];
    }

    private static void Save(string path, JsonObject root)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, root.ToJsonString(Pretty));
    }

    public static IReadOnlyList<Target> All => [Target.ClaudeCode, Target.ClaudeDesktop, Target.VisualStudioCode, Target.VisualStudio];
}
