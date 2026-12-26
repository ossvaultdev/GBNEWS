using System.Text.Json;

namespace MCPSoftMaker.Core;

public sealed record ClaudeResult(bool Success, string Text, string Session);

/// <summary>Runs Claude Code in the folder of a project, with the user's own Claude account.</summary>
public static class ClaudeService
{
    private static bool? _available;

    /// <summary>
    /// True when Claude Code is installed on this computer. The rest of MCPSoftMaker works without it:
    /// you design, scaffold, edit in your own editor, run, export and import; only the requests sent to
    /// Claude Code from the CLAUDE CODE tab need it. Checked once; call <see cref="Refresh"/> after an install.
    /// </summary>
    public static bool Available => _available ??= Find() is not null;

    /// <summary>Looks again for Claude Code, after the user may have installed it.</summary>
    public static void Refresh() => _available = null;

    public static string? Find()
    {
        if (Environment.GetEnvironmentVariable("MCPSOFTMAKER_CLAUDE") is { Length: > 0 } custom)
        {
            return File.Exists(custom) ? custom : null;
        }

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var name = OperatingSystem.IsWindows() ? "claude.exe" : "claude";
        if (ProcessRunner.FindOnPath(name) is { } onPath)
        {
            return onPath;
        }
        var installed = Path.Combine(home, ".local", "bin", name);
        if (File.Exists(installed))
        {
            return installed;
        }

        // The Claude Code extension of the editor contains the same program.
        return new[] { ".vscode", ".cursor" }
            .Select(folder => Path.Combine(home, folder, "extensions"))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateDirectories(folder, "anthropic.claude-code-*"))
            .Select(folder => Path.Combine(folder, "resources", "native-binary", name))
            .Where(File.Exists)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();
    }

    /// <summary>
    /// Claude Code may edit the files of the project and run the build and test commands of its
    /// language. Anything else is refused, since nobody is there to answer a permission question.
    /// </summary>
    public static IReadOnlyList<string> Arguments(SoftProject project)
    {
        var commands = project.Language switch
        {
            "csharp" => new[] { "dotnet build", "dotnet test", "dotnet restore", "dotnet add" },
            "python" when project.Framework == "django" =>
                ["python -m pytest", "python -m pip install", "python -m py_compile", "python manage.py makemigrations", "python manage.py migrate", "python manage.py check"],
            "python" => ["python -m pytest", "python -m pip install", "python -m py_compile"],
            "typescript" => ["npm install", "npm run build", "npm test"],
            "rust" => ["cargo build", "cargo check", "cargo test", "cargo clippy", "cargo fmt", "cargo add"],
            "cpp" => ["cmake", "ctest"],
            _ => ["mvn test", "mvn compile", "mvn package"]
        };
        List<string> arguments =
        [
            "-p", "--output-format", "stream-json", "--verbose", "--permission-mode", "acceptEdits",
            "--allowedTools", string.Join(",", commands.SelectMany(command => new[] { $"Bash({command}:*)", $"PowerShell({command}:*)" }))
        ];
        if (project.ClaudeSession.Length > 0)
        {
            arguments.AddRange(["--resume", project.ClaudeSession]);
        }
        return arguments;
    }

    public static async Task<ClaudeResult> RunAsync(
        SoftProject project, string prompt, IProgress<string>? progress, CancellationToken token)
    {
        var program = Find() ?? throw new InvalidOperationException(
            "Claude Code was not found. Install it, or its Visual Studio Code extension, and sign in.");

        var session = "";
        var answer = "";
        var failed = true;
        var process = await ProcessRunner.RunAsync(program, Arguments(project), project.Folder, input: prompt,
            onOutput: line =>
            {
                foreach (var message in Read(line, ref session, ref answer, ref failed))
                {
                    progress?.Report(message);
                }
            },
            environment: variables =>
            {
                // Without this, Claude Code believes it is running inside the session that opened the interface.
                foreach (var name in variables.Keys.Where(IsSessionVariable).ToArray())
                {
                    variables.Remove(name);
                }
            },
            cancellationToken: token);

        return !failed && process.Success
            ? new ClaudeResult(true, answer, session)
            : new ClaudeResult(false, answer.Length > 0 ? answer : process.Error.Trim(), session);
    }

    private static bool IsSessionVariable(string name) =>
        name is "CLAUDECODE" or "CLAUDE_CODE_ENTRYPOINT" or "CLAUDE_CODE_SSE_PORT" or "CLAUDE_CODE_SESSION_ID"
            or "CLAUDE_CODE_CHILD_SESSION";

    /// <summary>Turns one line of the stream into readable progress messages.</summary>
    public static IReadOnlyList<string> Read(string line, ref string session, ref string answer, ref bool failed)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(line);
        }
        catch (JsonException)
        {
            return [];
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return [];
            if (Text(root, "session_id") is { Length: > 0 } id) session = id;

            switch (Text(root, "type"))
            {
                case "result":
                    answer = Text(root, "result") ?? "";
                    failed = root.TryGetProperty("is_error", out var error) && error.ValueKind == JsonValueKind.True;
                    return [];
                case "assistant" when root.TryGetProperty("message", out var message)
                                      && message.TryGetProperty("content", out var content)
                                      && content.ValueKind == JsonValueKind.Array:
                    var lines = new List<string>();
                    foreach (var part in content.EnumerateArray())
                    {
                        if (Text(part, "type") == "text" && Text(part, "text") is { Length: > 0 } text)
                        {
                            lines.Add(text);
                        }
                        else if (Text(part, "type") == "tool_use")
                        {
                            var input = part.TryGetProperty("input", out var value) ? value : default;
                            var detail = Text(input, "file_path") ?? Text(input, "command") ?? "";
                            lines.Add($"  > {Text(part, "name")} {detail.Split('\n')[0]}".TrimEnd());
                        }
                    }
                    return lines;
                default:
                    return [];
            }
        }
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object
        && element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
