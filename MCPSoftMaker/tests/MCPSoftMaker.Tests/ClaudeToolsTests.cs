using System.Text.Json;
using System.Text.Json.Nodes;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public sealed class ClaudeToolsTests : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("softmaker-");
    private readonly SoftProject _project;

    public ClaudeToolsTests() => _project = new SoftProject { Name = "Sample", Folder = _folder.FullName };

    public void Dispose() => _folder.Delete(true);

    private string Read(string path) => File.ReadAllText(Path.Combine(_folder.FullName, path));
    private void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_folder.FullName, path))!);
        File.WriteAllText(Path.Combine(_folder.FullName, path), text);
    }

    [Fact]
    public void Every_example_is_accepted_and_found_again()
    {
        foreach (var example in ClaudeTools.Examples) ClaudeTools.Add(_project, example);
        var found = ClaudeTools.List(_project);
        Assert.Equal(ClaudeTools.Examples.Count, found.Count);
        foreach (var tool in found) ClaudeTools.Save(_project, tool, tool.Content);
        Assert.Equal(found, ClaudeTools.List(_project));
        foreach (var tool in found) ClaudeTools.Delete(_project, tool);
        Assert.Empty(ClaudeTools.List(_project));
        Assert.Empty(JsonNode.Parse(Read(".claude/settings.json"))!["hooks"]!.AsObject());
    }

    [Fact]
    public void No_text_can_break_the_first_lines_of_a_skill()
    {
        const string description = "Says \"yes\": it's # a test\n---\nmodel: opus éà";
        ClaudeTools.Add(_project, new() { Name = "careful", Description = description, Instructions = "Work.", ManualOnly = true, Isolated = true, Effort = "high" });
        var lines = Read(".claude/skills/careful/SKILL.md").Split('\n');
        Assert.Equal("---", lines[0]);
        Assert.Equal(6, Array.IndexOf(lines, "---", 1));
        Assert.Contains("disable-model-invocation: true", lines);
        Assert.Equal(description, ClaudeTools.List(_project).Single().Summary);
    }

    [Fact]
    public void The_settings_of_the_user_are_kept()
    {
        Write(".claude/settings.json", """
            {
              // mine
              "model": "opus",
              "permissions": { "allow": ["Read"] },
              "hooks": { "Stop": [ { "hooks": [ { "type": "command", "command": "mine" } ] } ] },
            }
            """);
        Write(".mcp.json", """{ "mcpServers": { "mine": { "command": "mine" } } }""");
        ClaudeTools.Add(_project, new() { Kind = ClaudeToolKind.Hook, Event = "Stop", Action = "echo done" });
        ClaudeTools.Add(_project, new() { Kind = ClaudeToolKind.McpServer, Name = "remote", Source = McpServerSource.Remote, Address = "https://example.com/mcp", AllowTools = true });

        var settings = JsonNode.Parse(Read(".claude/settings.json"))!;
        Assert.Equal("opus", (string)settings["model"]!);
        Assert.Equal(["Read", "mcp__remote"], settings["permissions"]!["allow"]!.AsArray().Select(a => (string)a!));
        Assert.Equal(["mine", "echo done"], settings["hooks"]!["Stop"]![0]!["hooks"]!.AsArray().Select(h => (string)h!["command"]!));
        ClaudeTools.Delete(_project, ClaudeTools.List(_project).Single(t => t.Name == "remote"));
        Assert.Equal("mine", JsonNode.Parse(Read(".mcp.json"))!["mcpServers"]!.AsObject().Single().Key);
        Assert.Single(JsonNode.Parse(Read(".claude/settings.json"))!["permissions"]!["allow"]!.AsArray());
    }

    [Fact]
    public void A_damaged_file_is_never_replaced()
    {
        Write(".claude/settings.json", "{ \"a\": ");
        var hook = new ClaudeToolOptions { Kind = ClaudeToolKind.Hook, Event = "Stop", Action = "echo done" };
        Assert.Throws<InvalidOperationException>(() => ClaudeTools.Add(_project, hook));
        Assert.Throws<InvalidOperationException>(() => ClaudeTools.List(_project));
        Assert.Equal("{ \"a\": ", Read(".claude/settings.json"));
    }

    [Fact]
    public void A_tool_changed_in_the_meantime_is_not_overwritten()
    {
        ClaudeTools.Add(_project, ClaudeTools.Examples[0]);
        var tool = ClaudeTools.List(_project).Single();
        Write(tool.Location, tool.Content + "Added by hand.\n");
        Assert.Throws<InvalidOperationException>(() => ClaudeTools.Save(_project, tool, tool.Content));
        Assert.Throws<InvalidOperationException>(() => ClaudeTools.Delete(_project, tool));
        Assert.Throws<InvalidOperationException>(() => ClaudeTools.Add(_project, ClaudeTools.Examples[0]));
        Assert.EndsWith("Added by hand.\n", Read(tool.Location));
    }

    public static TheoryData<ClaudeToolOptions> Refused =>
    [
        new() { Name = "../escape", Description = "a", Instructions = "a" },
        new() { Name = "con", Description = "a", Instructions = "a" },
        new() { Name = "a", Instructions = "a" },
        new() { Kind = ClaudeToolKind.Agent, Name = "a", Description = "a", Instructions = "a", PermissionMode = "bypassPermissions" },
        new() { Kind = ClaudeToolKind.Agent, Name = "a", Description = "a", Instructions = "a", Model = "opus\ntools: all" },
        new() { Kind = ClaudeToolKind.Hook, Event = "Unknown", Action = "a" },
        new() { Kind = ClaudeToolKind.Hook, Event = "Stop", Matcher = "Bash", Action = "a" },
        new() { Kind = ClaudeToolKind.Hook, Event = "Stop", Handler = "http", Action = "file:///a" },
        new() { Kind = ClaudeToolKind.McpServer, Name = "a", Source = McpServerSource.Program, Command = "a", Variables = "API_KEY=abc" },
        new() { Kind = ClaudeToolKind.McpServer, Name = "a", Source = McpServerSource.Remote, Address = "https://a.b", Headers = "Authorization: Bearer abc" },
        new() { Kind = ClaudeToolKind.McpServer, Name = "a", ServerTools = "" },
        new() { Kind = ClaudeToolKind.McpServer, Name = "a", ServerTools = "run(a:date): Runs" },
        new() { Kind = ClaudeToolKind.McpServer, Name = "a", ServerTools = "get_it(): One\nGetIt(): Two" }
    ];

    [Theory, MemberData(nameof(Refused))]
    public void Wrong_parameters_are_refused(ClaudeToolOptions options)
    {
        Assert.Throws<InvalidOperationException>(() => ClaudeTools.Add(_project, options));
        Assert.Empty(_folder.GetFileSystemInfos());
    }
}
