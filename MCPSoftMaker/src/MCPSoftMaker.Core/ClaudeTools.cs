using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

public enum ClaudeToolKind { Skill, Agent, Hook, McpServer }

public enum McpServerSource { NewServer, Program, Remote }

/// <summary>The parameters of a skill, a sub-agent, a hook or an MCP server. Each kind uses its own part of them.</summary>
public sealed record ClaudeToolOptions
{
    public ClaudeToolKind Kind { get; init; }
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    /// <summary>What the skill or the sub-agent must do.</summary>
    public string Instructions { get; init; } = "";
    /// <summary>Skill: tools used without asking. Sub-agent: the only tools it may use.</summary>
    public string Tools { get; init; } = "";
    public string Model { get; init; } = "";
    public string Effort { get; init; } = "";

    public string ArgumentHint { get; init; } = "";
    /// <summary>Only the user starts the skill, with /name.</summary>
    public bool ManualOnly { get; init; }
    /// <summary>The skill works in a sub-agent and returns only its result.</summary>
    public bool Isolated { get; init; }

    public string PermissionMode { get; init; } = "";
    public int? MaxTurns { get; init; }

    public string Event { get; init; } = "";
    public string Matcher { get; init; } = "";
    public string Handler { get; init; } = "command";
    /// <summary>The command, the question to the model or the address, according to the handler.</summary>
    public string Action { get; init; } = "";
    public string Shell { get; init; } = "";
    public int? Timeout { get; init; }

    public McpServerSource Source { get; init; }
    public string Command { get; init; } = "";
    /// <summary>One argument per line.</summary>
    public string Arguments { get; init; } = "";
    /// <summary>One NAME=value per line.</summary>
    public string Variables { get; init; } = "";
    public string Address { get; init; } = "";
    /// <summary>One Name: value per line.</summary>
    public string Headers { get; init; } = "";
    /// <summary>The tools of a new server, one per line: name(parameter:type): description.</summary>
    public string ServerTools { get; init; } = "";
    public bool AllowTools { get; init; }
}

/// <param name="Content">The text of the file, or the JSON of a hook or a server.</param>
/// <param name="Location">The file, relative to the folder of the project.</param>
public sealed record ClaudeTool(ClaudeToolKind Kind, string Name, string Summary, string Location, string Content);

public sealed record HookEvent(string Name, string Matcher)
{
    public bool HasMatcher => Matcher.Length > 0;
    public override string ToString() => Name;
}

/// <summary>
/// Writes the skills, sub-agents, hooks and MCP servers that Claude Code reads in the folder of a project.
/// These files are the only record: what the user or Claude Code changes in them by hand is kept and shown.
/// </summary>
public static partial class ClaudeTools
{
    private const string Settings = ".claude/settings.json", Servers = ".mcp.json";
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly JsonSerializerOptions Quoted = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly JsonDocumentOptions Tolerant = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static IReadOnlyList<string> Models { get; } = ["", "inherit", "haiku", "sonnet", "opus", "fable"];
    public static IReadOnlyList<string> Efforts { get; } = ["", "low", "medium", "high", "xhigh", "max"];
    /// <summary>"bypassPermissions" is left out on purpose: such an agent would never ask anything.</summary>
    public static IReadOnlyList<string> PermissionModes { get; } = ["", "default", "acceptEdits", "auto", "dontAsk", "plan"];
    public static IReadOnlyList<string> Handlers { get; } = ["command", "prompt", "agent", "http"];
    public static IReadOnlyList<string> Shells { get; } = ["", "bash", "powershell"];

    private const string Tool = "Name of the tool, such as Bash or Edit|Write";
    public static IReadOnlyList<HookEvent> Events { get; } =
    [
        new("PreToolUse", Tool), new("PostToolUse", Tool), new("PostToolUseFailure", Tool), new("PostToolBatch", ""),
        new("PermissionRequest", Tool), new("PermissionDenied", Tool),
        new("UserPromptSubmit", ""), new("UserPromptExpansion", "Name of the command"), new("PreSkillShellCommand", "Bash or PowerShell"),
        new("Stop", ""), new("StopFailure", "Type of error"), new("Interrupt", "user, session or system"),
        new("SessionStart", "startup, resume, clear, compact or fork"), new("SessionEnd", "clear, resume, logout, prompt_input_exit or other"),
        new("Setup", "init or maintenance"), new("Notification", "Type of notification"), new("MessageDisplay", ""),
        new("SubagentStart", "Name of the sub-agent"), new("SubagentStop", "Name of the sub-agent"), new("TeammateIdle", ""),
        new("TaskCreated", ""), new("TaskCompleted", ""), new("PreCompact", "manual or auto"), new("PostCompact", "manual or auto"),
        new("PreModelSwitch", "Name of the model"), new("PostModelSwitch", "Name of the model"),
        new("InstructionsLoaded", "Reason of the loading"), new("ConfigChange", "user_settings, project_settings, local_settings, policy_settings or skills"),
        new("CwdChanged", ""), new("DirectoryAdded", "slash_command or register_repo_root"), new("FileChanged", "Name of the file"),
        new("WorktreeCreate", ""), new("WorktreeRemove", ""), new("Elicitation", "Name of the MCP server"), new("ElicitationResult", "Name of the MCP server")
    ];

    /// <summary>Ready-made examples, to be changed freely.</summary>
    public static IReadOnlyList<ClaudeToolOptions> Examples { get; } =
    [
        new()
        {
            Kind = ClaudeToolKind.Skill, Name = "check-design", Description = "Compares the program with its design and lists what is missing. Use it before a release.",
            Tools = "Read, Grep, Glob", ArgumentHint = "[screen]",
            Instructions = "Read .softmaker/DESIGN.md, then the source code. Look only at this screen when one is given: $ARGUMENTS\n\n" +
                           "List each screen, control, link and function of the design that is missing or different in the program, with its file. Change nothing."
        },
        new()
        {
            Kind = ClaudeToolKind.Skill, Name = "release-notes", Description = "Writes the release notes of the program from its Git history.", ManualOnly = true,
            Tools = "Read, Bash(git log:*), Bash(git tag:*)", ArgumentHint = "[since-tag]",
            Instructions = "Read the commits since the tag $ARGUMENTS, or since the last tag. Write for the users of the program: new functions, corrections, changes that need an action."
        },
        new()
        {
            Kind = ClaudeToolKind.Agent, Name = "code-reviewer", Description = "Reviews the changes for bugs and security problems. Use it after a feature is written.",
            Tools = "Read, Grep, Glob, Bash", Model = "inherit",
            Instructions = "You review code. Read the latest changes with git diff, then the files around them.\n\n" +
                           "Report only real problems: wrong results, crashes, lost data, secrets in the code, unchecked input. For each one, give the file, the line, how it happens and the correction. Do not change the files."
        },
        new()
        {
            Kind = ClaudeToolKind.Agent, Name = "test-writer", Description = "Writes the missing automated tests and runs them.", PermissionMode = "acceptEdits",
            Instructions = "You write tests. Find the functions without a test, write short tests with the test library of the project, and run them. " +
                           "When a test shows a bug in the program, report it instead of changing the test to make it pass."
        },
        new()
        {
            Kind = ClaudeToolKind.Hook, Name = "Protect the secret files", Event = "PreToolUse", Matcher = "Read|Edit|Write", Shell = "bash", Timeout = 10,
            Action = "if grep -Eq '\"file_path\" *: *\"[^\"]*(\\.env|\\.pfx|\\.key)\"'; then echo 'This file holds secrets.' >&2; exit 2; fi"
        },
        new()
        {
            Kind = ClaudeToolKind.Hook, Name = "Recall the design at the start", Event = "SessionStart",
            Action = "echo \"The design of the program is in .softmaker/DESIGN.md: read it before a change.\""
        },
        new()
        {
            Kind = ClaudeToolKind.McpServer, Name = "tools", Description = "Tools of the program", Source = McpServerSource.NewServer,
            ServerTools = "find_customer(name:string, limit:int?): Finds the customers by name\nget_status(): Tells whether the program works"
        },
        new() { Kind = ClaudeToolKind.McpServer, Name = "files", Source = McpServerSource.Program, Command = "npx", Arguments = "-y\n@modelcontextprotocol/server-filesystem\n." },
        new() { Kind = ClaudeToolKind.McpServer, Name = "remote", Source = McpServerSource.Remote, Address = "https://example.com/mcp", Headers = "Authorization: Bearer ${MY_TOKEN}" }
    ];

    /// <summary>Refuses parameters that Claude Code would not accept, and returns them cleaned.</summary>
    public static ClaudeToolOptions Check(ClaudeToolOptions o)
    {
        o = o with
        {
            Name = o.Name.Trim(), Description = o.Description.Trim(), Instructions = o.Instructions.Trim(), Tools = o.Tools.Trim(), Action = o.Action.Trim(),
            Matcher = o.Matcher.Trim(), Command = o.Command.Trim(), Address = o.Address.Trim()
        };
        switch (o.Kind)
        {
            case ClaudeToolKind.Skill or ClaudeToolKind.Agent:
                if (!FilePattern().IsMatch(o.Name) || DevicePattern().IsMatch(o.Name))
                    throw new InvalidOperationException("Name: use small letters, digits and '-', such as code-reviewer (64 characters at most).");
                Require(o.Description, "Describe when Claude must use it: this text makes the choice.");
                Require(o.Instructions, "Write the instructions.");
                if (o.Kind == ClaudeToolKind.Skill && o.Description.Length > 1536) throw new InvalidOperationException("The description is limited to 1,536 characters.");
                OneOf(o.Effort, Efforts, "Effort");
                OneOf(o.PermissionMode, PermissionModes, "Permissions");
                if (o.Model.Any(c => char.IsWhiteSpace(c) || char.IsControl(c))) throw new InvalidOperationException("The model is one word, such as sonnet or inherit.");
                if (o.MaxTurns is < 1) throw new InvalidOperationException("The maximum number of turns starts at 1.");
                break;
            case ClaudeToolKind.Hook:
                var hook = Events.FirstOrDefault(e => e.Name == o.Event) ?? throw new InvalidOperationException("Choose the event that starts the hook.");
                if (!hook.HasMatcher && o.Matcher.Length > 0) throw new InvalidOperationException($"{hook.Name} accepts no filter: empty this field.");
                OneOf(o.Handler, Handlers, "Action");
                OneOf(o.Shell, Shells, "Shell");
                Require(o.Action, "Write what the hook must do.");
                if (o.Handler == "http") CheckAddress(o.Action);
                if (o.Timeout is < 1 or > 3600) throw new InvalidOperationException("The time limit goes from 1 to 3600 seconds.");
                break;
            default:
                if (!ServerPattern().IsMatch(o.Name)) throw new InvalidOperationException("Name of the server: use letters, digits, '-' and '_' (64 characters at most).");
                Pairs(o.Variables, '=', "Variables: write one NAME=value per line.");
                if (o.Source == McpServerSource.NewServer)
                {
                    if (!char.IsAsciiLetter(o.Name[0])) throw new InvalidOperationException("The name of a new server starts with a letter.");
                    ParseServerTools(o.ServerTools);
                }
                else if (o.Source == McpServerSource.Program) Require(o.Command, "Write the command that starts the server.");
                else
                {
                    CheckAddress(o.Address);
                    Pairs(o.Headers, ':', "Headers: write one Name: value per line.");
                }
                break;
        }
        return o;

        static void Require(string value, string message)
        {
            if (value.Length == 0) throw new InvalidOperationException(message);
        }

        static void OneOf(string value, IReadOnlyList<string> values, string name)
        {
            if (!values.Contains(value)) throw new InvalidOperationException($"{name}: {string.Join(", ", values.Where(v => v.Length > 0))}.");
        }

        static void CheckAddress(string address)
        {
            // An address may contain a variable, such as ${SERVER}.
            if (!address.StartsWith("${", StringComparison.Ordinal)
                && !(Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https"))
                throw new InvalidOperationException("Write an address that starts with https:// or http://.");
        }
    }

    /// <summary>Adds a tool to the project. An existing one is never replaced.</summary>
    /// <returns>What the user must know next.</returns>
    public static string Add(SoftProject project, ClaudeToolOptions options)
    {
        var o = Check(options);
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        switch (o.Kind)
        {
            case ClaudeToolKind.Skill or ClaudeToolKind.Agent:
                var path = o.Kind == ClaudeToolKind.Skill ? $".claude/skills/{o.Name}/SKILL.md" : $".claude/agents/{o.Name}.md";
                if (File.Exists(Path.Combine(project.Folder, path))) throw new InvalidOperationException($"{path} already exists. Select it to change it.");
                ModelProject.Write(project, path, Markdown(o));
                return o.Kind == ClaudeToolKind.Skill
                    ? $"/{o.Name} is ready in {path}."
                    : $"The sub-agent {o.Name} is ready in {path}.";
            case ClaudeToolKind.Hook:
                var settings = ReadJson(project, Settings);
                var groups = Child<JsonArray>(Child<JsonObject>(settings, "hooks", Settings), o.Event, Settings);
                var handler = Handler(o);
                var group = groups.OfType<JsonObject>().FirstOrDefault(g => Text(g["matcher"]) == o.Matcher && g["hooks"] is JsonArray);
                if (group is null)
                {
                    group = o.Matcher.Length > 0 ? new JsonObject { ["matcher"] = o.Matcher } : [];
                    groups.Add(group);
                }
                var handlers = Child<JsonArray>(group, "hooks", Settings);
                if (handlers.Any(h => JsonNode.DeepEquals(h, handler))) throw new InvalidOperationException("This hook already exists.");
                handlers.Add(handler);
                WriteJson(project, Settings, settings);
                return $"The hook runs at {o.Event}. Claude Code reads it in {Settings}.";
            default:
                return AddServer(project, o);
        }
    }

    private static string AddServer(SoftProject project, ClaudeToolOptions o)
    {
        var file = ReadJson(project, Servers);
        var servers = Child<JsonObject>(file, "mcpServers", Servers);
        if (servers.ContainsKey(o.Name)) throw new InvalidOperationException($"The server {o.Name} already exists. Select it to change it.");
        // Both files are read before the first one is written.
        var settings = o.AllowTools ? ReadJson(project, Settings) : null;
        var allowed = settings is null ? null : Child<JsonArray>(Child<JsonObject>(settings, "permissions", Settings), "allow", Settings);

        var entry = new JsonObject();
        var folder = "";
        if (o.Source == McpServerSource.Remote)
        {
            (entry["type"], entry["url"]) = ("http", o.Address);
            if (ToObject(Pairs(o.Headers, ':', "")) is { Count: > 0 } headers) entry["headers"] = headers;
        }
        else
        {
            string[] arguments = o.Arguments.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var command = o.Command;
            if (o.Source == McpServerSource.NewServer)
            {
                folder = ModelProject.WriteMcpServer(project, o.Name, o.Description, ParseServerTools(o.ServerTools));
                (command, arguments) = ("dotnet", ["run", "--project", folder, "--configuration", "Release", "--verbosity", "quiet"]);
            }
            (entry["type"], entry["command"]) = ("stdio", command);
            entry["args"] = new JsonArray(arguments.Select(a => (JsonNode)a).ToArray());
            if (ToObject(Pairs(o.Variables, '=', "")) is { Count: > 0 } variables) entry["env"] = variables;
        }
        servers[o.Name] = entry;
        WriteJson(project, Servers, file);
        var permission = $"mcp__{o.Name}";
        if (settings is not null && !allowed!.Any(a => Text(a) == permission))
        {
            allowed!.Add(permission);
            WriteJson(project, Settings, settings);
        }
        return (folder.Length > 0 ? $"The code of the server is in {folder}: its tools answer, but Claude Code must still write their work. " : "") +
               $"Start Claude Code in the folder of the project and approve {o.Name}.";
    }

    /// <summary>Everything found in the project, written here or by hand.</summary>
    public static IReadOnlyList<ClaudeTool> List(SoftProject project)
    {
        var tools = new List<ClaudeTool>();
        var skills = Path.Combine(project.Folder, ".claude/skills");
        if (Directory.Exists(skills))
        {
            foreach (var folder in Directory.EnumerateDirectories(skills).Order().Where(f => File.Exists(Path.Combine(f, "SKILL.md"))))
            {
                var text = File.ReadAllText(Path.Combine(folder, "SKILL.md"));
                var name = Path.GetFileName(folder);
                tools.Add(new(ClaudeToolKind.Skill, name, Description(text), $".claude/skills/{name}/SKILL.md", text));
            }
        }
        var agents = Path.Combine(project.Folder, ".claude/agents");
        if (Directory.Exists(agents))
        {
            foreach (var file in Directory.EnumerateFiles(agents, "*.md").Order())
            {
                var text = File.ReadAllText(file);
                tools.Add(new(ClaudeToolKind.Agent, Path.GetFileNameWithoutExtension(file), Description(text), $".claude/agents/{Path.GetFileName(file)}", text));
            }
        }
        foreach (var (name, matcher, handler) in Hooks(ReadJson(project, Settings)))
        {
            var action = Text(handler["command"]) + Text(handler["prompt"]) + Text(handler["url"]) + Text(handler["tool"]);
            tools.Add(new(ClaudeToolKind.Hook, name + (matcher.Length > 0 ? $" ({matcher})" : ""), action, Settings, handler.ToJsonString(Indented)));
        }
        if (ReadJson(project, Servers)["mcpServers"] is JsonObject servers)
        {
            foreach (var (name, value) in servers)
            {
                if (value is not JsonObject server) continue;
                var summary = Text(server["url"]) + Text(server["command"]) + " " + string.Join(' ', (server["args"] as JsonArray ?? []).Select(Text));
                tools.Add(new(ClaudeToolKind.McpServer, name, summary.Trim(), Servers, server.ToJsonString(Indented)));
            }
        }
        return tools;
    }

    /// <summary>Replaces the text of a tool with the one that the user has changed.</summary>
    public static void Save(SoftProject project, ClaudeTool tool, string content)
    {
        if (tool.Kind is ClaudeToolKind.Skill or ClaudeToolKind.Agent)
        {
            var path = Path.Combine(project.Folder, tool.Location);
            if (!File.Exists(path) || File.ReadAllText(path) != tool.Content) throw Changed(tool);
            if (!content.ReplaceLineEndings("\n").StartsWith("---\n", StringComparison.Ordinal))
                throw new InvalidOperationException("Keep the first lines, between the two ---: Claude Code reads the parameters there.");
            ModelProject.Write(project, tool.Location, content);
            return;
        }
        if (Parse(content, "The new text") is not { } value) throw new InvalidOperationException("The new text is empty. Use DELETE to remove the tool.");
        var file = ReadJson(project, tool.Location);
        Find(file, tool).ReplaceWith(value);
        WriteJson(project, tool.Location, file);
    }

    /// <summary>Removes a tool. The source code of an MCP server stays in the project.</summary>
    public static void Delete(SoftProject project, ClaudeTool tool)
    {
        if (tool.Kind is ClaudeToolKind.Skill or ClaudeToolKind.Agent)
        {
            var path = Path.Combine(project.Folder, tool.Location);
            if (!File.Exists(path) || File.ReadAllText(path) != tool.Content) throw Changed(tool);
            File.Delete(path);
            // Other files placed beside the skill belong to the user.
            var folder = Path.GetDirectoryName(path)!;
            if (tool.Kind == ClaudeToolKind.Skill && !Directory.EnumerateFileSystemEntries(folder).Any()) Directory.Delete(folder);
            return;
        }
        var file = ReadJson(project, tool.Location);
        var node = Find(file, tool);
        if (tool.Kind == ClaudeToolKind.McpServer)
        {
            ((JsonObject)node.Parent!).Remove(tool.Name);
            var settings = ReadJson(project, Settings);
            if (settings["permissions"]?["allow"] is JsonArray allowed && allowed.FirstOrDefault(a => Text(a) == $"mcp__{tool.Name}") is { } permission)
            {
                allowed.Remove(permission);
                WriteJson(project, Settings, settings);
            }
        }
        else
        {
            var handlers = (JsonArray)node.Parent!;
            handlers.Remove(node);
            if (handlers.Count == 0)
            {
                var group = handlers.Parent!;
                var groups = (JsonArray)group.Parent!;
                groups.Remove(group);
                if (groups.Count == 0) ((JsonObject)groups.Parent!).Remove(tool.Name.Split(' ')[0]);
            }
        }
        WriteJson(project, tool.Location, file);
    }

    private static JsonNode Find(JsonObject file, ClaudeTool tool)
    {
        var node = tool.Kind == ClaudeToolKind.McpServer
            ? file["mcpServers"]?[tool.Name]
            : Hooks(file).Where(h => h.Event + (h.Matcher.Length > 0 ? $" ({h.Matcher})" : "") == tool.Name)
                .Select(h => h.Handler).FirstOrDefault(h => h.ToJsonString(Indented) == tool.Content);
        return node is not null && node.ToJsonString(Indented) == tool.Content ? node : throw Changed(tool);
    }

    private static InvalidOperationException Changed(ClaudeTool tool) =>
        new($"{tool.Name} was changed in {tool.Location} in the meantime. Select it again.");

    private static IEnumerable<(string Event, string Matcher, JsonObject Handler)> Hooks(JsonObject settings)
    {
        if (settings["hooks"] is not JsonObject hooks) yield break;
        foreach (var (name, groups) in hooks)
        {
            foreach (var group in (groups as JsonArray ?? []).OfType<JsonObject>())
            {
                foreach (var handler in (group["hooks"] as JsonArray ?? []).OfType<JsonObject>()) yield return (name, Text(group["matcher"]), handler);
            }
        }
    }

    private static JsonObject Handler(ClaudeToolOptions o)
    {
        var handler = new JsonObject
        {
            ["type"] = o.Handler,
            [o.Handler switch { "command" => "command", "http" => "url", _ => "prompt" }] = o.Action
        };
        if (o is { Handler: "command", Shell.Length: > 0 }) handler["shell"] = o.Shell;
        if (o.Handler is "prompt" or "agent" && o.Model.Trim() is { Length: > 0 } model and not "inherit") handler["model"] = model;
        if (o.Timeout is { } seconds) handler["timeout"] = seconds;
        return handler;
    }

    private static string Markdown(ClaudeToolOptions o)
    {
        var text = new StringBuilder("---\n");
        Field("name", o.Name);
        Field("description", o.Description);
        if (o.Kind == ClaudeToolKind.Skill)
        {
            Field("argument-hint", o.ArgumentHint.Trim());
            if (o.ManualOnly) text.Append("disable-model-invocation: true\n");
            Field("allowed-tools", o.Tools);
            if (o.Isolated) text.Append("context: fork\n");
        }
        else
        {
            Field("tools", o.Tools);
            Field("permissionMode", o.PermissionMode);
            if (o.MaxTurns is { } turns) text.Append($"maxTurns: {turns}\n");
        }
        Field("model", o.Model.Trim());
        Field("effort", o.Effort);
        return text.Append("---\n\n").Append(o.Instructions).Append('\n').ToString();

        // A JSON text is also a valid YAML text: no character of the user can break the file.
        void Field(string name, string value)
        {
            if (value.Length > 0) text.Append($"{name}: {JsonSerializer.Serialize(value, Quoted)}\n");
        }
    }

    private static string Description(string markdown)
    {
        var value = DescriptionPattern().Match(markdown).Groups[1].Value.Trim();
        if (!value.StartsWith('"')) return value;
        try
        {
            return JsonSerializer.Deserialize<string>(value) ?? "";
        }
        catch (JsonException)
        {
            return value;
        }
    }

    /// <summary>Reads the tools of a new server or agent: name(parameter:type, parameter:type?): description.</summary>
    /// <param name="approvals">Accepts "!" before the colon: the person must approve each use.</param>
    public static IReadOnlyList<McpToolInfo> ParseServerTools(string text, bool approvals = false)
    {
        var tools = new List<McpToolInfo>();
        foreach (var line in text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var match = ToolPattern().Match(line);
            if (!match.Success || match.Groups[3].Length > 0 && !approvals) throw new InvalidOperationException($"\"{line}\": write name(parameter:type): description. Example: find_customer(name:string, limit:int?): Finds the customers.");
            var parameters = new List<McpParameter>();
            foreach (var parameter in match.Groups[2].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = ParameterPattern().Match(parameter);
                if (!parts.Success) throw new InvalidOperationException($"\"{parameter}\": write name:type, with the type string, int, number or bool. Add ? when it is optional.");
                if (parameters.Any(p => p.Name == parts.Groups[1].Value)) throw new InvalidOperationException($"The parameter {parts.Groups[1].Value} appears twice.");
                parameters.Add(new(parts.Groups[1].Value, parts.Groups[2].Value is "number" ? "double" : parts.Groups[2].Value, parts.Groups[3].Length > 0));
            }
            // Optional parameters come last in C#.
            tools.Add(new(match.Groups[1].Value, match.Groups[4].Value.Trim(), parameters.OrderBy(p => p.Optional).ToArray(), match.Groups[3].Length > 0));
        }
        if (tools.Count == 0) throw new InvalidOperationException("Write at least one tool, such as get_status(): Tells whether the program works.");
        var repeated = tools.GroupBy(t => t.MethodName, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        return repeated is null ? tools : throw new InvalidOperationException($"The tool {repeated.First().Name} appears twice.");
    }

    private static IReadOnlyList<(string Name, string Value)> Pairs(string text, char separator, string message)
    {
        var pairs = new List<(string Name, string Value)>();
        foreach (var line in text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var at = line.IndexOf(separator);
            if (at < 1 || !PairPattern().IsMatch(line[..at].Trim())) throw new InvalidOperationException(message);
            var (name, value) = (line[..at].Trim(), line[(at + 1)..].Trim());
            if (pairs.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException($"{name} appears twice.");
            // This file goes to GitHub with the project.
            if (SecretPattern().IsMatch(name) && value.Length > 0 && !value.Contains("${", StringComparison.Ordinal))
                throw new InvalidOperationException($"{name} looks like a secret, and {Servers} is shared with the project. Write ${{{name.ToUpperInvariant().Replace('-', '_')}}} and define this environment variable on your computer.");
            pairs.Add((name, value));
        }
        return pairs;
    }

    private static JsonObject ToObject(IReadOnlyList<(string Name, string Value)> pairs)
    {
        var result = new JsonObject();
        foreach (var (name, value) in pairs) result[name] = value;
        return result;
    }

    private static JsonObject ReadJson(SoftProject project, string path)
    {
        var full = Path.Combine(project.Folder, path);
        return File.Exists(full) ? Parse(File.ReadAllText(full), path) ?? [] : [];
    }

    private static JsonObject? Parse(string text, string name)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        try
        {
            var value = JsonNode.Parse(text, documentOptions: Tolerant) as JsonObject ?? throw new InvalidOperationException($"{name} must be a JSON object, between {{ and }}.");
            // A repeated property is only discovered when the object is used.
            _ = value.ToJsonString();
            return value;
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            throw new InvalidOperationException($"{name} is not valid JSON: {exception.Message}");
        }
    }

    private static T Child<T>(JsonObject parent, string name, string file) where T : JsonNode
    {
        if (parent[name] is null) parent[name] = typeof(T) == typeof(JsonArray) ? new JsonArray() : new JsonObject();
        return parent[name] as T ?? throw new InvalidOperationException($"\"{name}\" does not have the expected form in {file}.");
    }

    private static string Text(JsonNode? node) => node is JsonValue value && value.TryGetValue<string>(out var text) ? text : "";

    private static void WriteJson(SoftProject project, string path, JsonObject value) => ModelProject.Write(project, path, value.ToJsonString(Indented) + "\n");

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{0,63}$")] private static partial Regex FilePattern();
    [GeneratedRegex("^(con|prn|aux|nul|com[0-9]|lpt[0-9])$")] private static partial Regex DevicePattern();
    [GeneratedRegex("^[A-Za-z0-9_-]{1,64}$")] private static partial Regex ServerPattern();
    [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_-]*$")] private static partial Regex PairPattern();
    [GeneratedRegex("key|token|secret|password|authorization", RegexOptions.IgnoreCase)] private static partial Regex SecretPattern();
    [GeneratedRegex(@"^([A-Za-z][A-Za-z0-9_]{0,63})\s*\(([^)]*)\)\s*(!)?\s*:\s*(.+)$")] private static partial Regex ToolPattern();
    [GeneratedRegex(@"^([A-Za-z][A-Za-z0-9_]*)\s*:\s*(string|int|number|bool)(\?)?$")] private static partial Regex ParameterPattern();
    [GeneratedRegex(@"\A---\r?\n(?:.*\r?\n)*?description:[ \t]*(.*)")] private static partial Regex DescriptionPattern();
}

public sealed record McpParameter(string Name, string Type, bool Optional);

public sealed record McpToolInfo(string Name, string Description, IReadOnlyList<McpParameter> Parameters, bool NeedsApproval = false)
{
    public string MethodName => string.Concat(Name.Split('_', StringSplitOptions.RemoveEmptyEntries).Select(w => char.ToUpperInvariant(w[0]) + w[1..]));
}
