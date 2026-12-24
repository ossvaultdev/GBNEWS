using MCPSoftMaker.Core;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MCPSoftMaker.Tests;

/// <summary>Starts the real program with --mcp and talks to it like Claude Code.</summary>
public class McpServerTests
{
    [Fact]
    public async Task Claude_can_design_a_project()
    {
        using var workspace = new TemporaryWorkspace();
        await using var client = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "MCPSoftMaker",
            Command = "dotnet",
            Arguments = [Path.Combine(AppContext.BaseDirectory, "MCPSoftMaker.dll"), "--mcp"],
            EnvironmentVariables = new Dictionary<string, string?> { ["MCPSOFTMAKER_DB"] = workspace.Store.DatabasePath }
        }));

        Assert.Contains(await client.ListToolsAsync(), t => t.Name == "open_interface");
        Assert.Equal(2, (await client.ListPromptsAsync()).Count);

        await Call("create_project", new()
        {
            ["name"] = "Shop", ["parentFolder"] = Path.Combine(workspace.Folder, "projects"), ["framework"] = "wpf", ["navigation"] = "Workspace"
        });
        await Call("add_control", new() { ["project"] = "Shop", ["screen"] = "HomeWorkspace", ["kind"] = "Button", ["name"] = "Save", ["x"] = 40, ["y"] = 40 });
        await Call("add_data_source", new() { ["project"] = "Shop", ["kind"] = "SQLite", ["name"] = "Data", ["tables"] = "Customers: Id integer, Name text" });
        await Call("add_function", new()
        {
            ["project"] = "Shop", ["name"] = "SaveCustomer",
            ["steps"] = new[] { "Event | HomeWorkspace.Save | Click", "Write data | Data | Customers", "Show message | | Saved" }
        });
        await Call("add_financial_frame", new() { ["project"] = "Shop" });
        await Call("create_api_server", new() { ["project"] = "Shop" });
        await Call("add_skill", new() { ["project"] = "Shop", ["name"] = "review", ["description"] = "Reviews", ["instructions"] = "Review." });
        await Call("add_subagent", new() { ["project"] = "Shop", ["name"] = "tester", ["description"] = "Tests", ["instructions"] = "Test.", ["maxTurns"] = 5 });
        await Call("add_hook", new() { ["project"] = "Shop", ["eventName"] = "Stop", ["action"] = "echo done" });
        await Call("add_mcp_server", new() { ["project"] = "Shop", ["name"] = "stock", ["serverTools"] = "count(id:int): Counts" });
        await Call("add_ready_screens", new() { ["project"] = "Shop", ["domain"] = "science" });
        await Call("create_agent", new() { ["project"] = "Shop", ["name"] = "helper", ["instructions"] = "Help.", ["recursive"] = true, ["provider"] = "Ollama" });
        var design = await Call("get_design", new() { ["project"] = "Shop" });
        Assert.Contains("1. Event: HomeWorkspace.Save: Click -> then step 2", design);
        Assert.Contains("2. Write data: Data: Customers -> then step 3", design);
        foreach (var expected in new[] { "Market.HistoryAsync", "Skill review", "Sub-agent tester", "MCP server stock", "LabScreen (Workspace", "Keep the unit", "Helper (Recursive AI agent)", "/api/agents/Helper/run" }) Assert.Contains(expected, design);

        var project = workspace.Store.Projects().Single();
        workspace.Store.Add(new ClaudeRequest { ProjectId = project.Id, Prompt = "Write the program" });
        Assert.Contains("Write the program", await Call("get_next_request", []));
        Assert.Equal("No request is waiting.", await Call("get_next_request", []));
        await Call("complete_request", new() { ["requestId"] = 1, ["success"] = true, ["summary"] = "Written" });
        Assert.Equal(RequestStatus.Done, workspace.Store.Requests(project.Id).Single().Status);

        Assert.Contains("- Calculator (Getting started, winforms, working program)", await Call("list_examples", []));
        Assert.Contains("No program is finalized", await Call("list_applications", []));
        await Call("import_project", new() { ["source"] = "bankapi", ["parentFolder"] = Path.Combine(workspace.Folder, "projects") });
        Assert.Contains("Transfer", await Call("get_design", new() { ["project"] = "BankApi" }));
        await Call("duplicate_project", new() { ["project"] = "BankApi", ["name"] = "Bank2" });
        var file = Path.Combine(workspace.Folder, "bank.softmaker");
        await Call("export_project", new() { ["project"] = "Bank2", ["path"] = file });
        await Call("import_project", new() { ["source"] = file, ["parentFolder"] = Path.Combine(workspace.Folder, "projects"), ["name"] = "Bank3" });
        Assert.Equal(["Bank2", "Bank3", "BankApi", "Shop"], workspace.Store.Projects().Select(p => p.Name));
        Assert.True((await client.CallToolAsync("export_project", new Dictionary<string, object?> { ["project"] = "Bank2", ["path"] = file })).IsError);

        var refused = await client.CallToolAsync("add_screen", new Dictionary<string, object?> { ["project"] = "Unknown", ["kind"] = "Window", ["name"] = "A" });
        Assert.True(refused.IsError);
        Assert.Contains("No project is named", Text(refused));

        async Task<string> Call(string tool, Dictionary<string, object?> arguments)
        {
            var result = await client.CallToolAsync(tool, arguments);
            Assert.False(result.IsError ?? false, Text(result));
            return Text(result);
        }
    }

    private static string Text(CallToolResult result) =>
        string.Join('\n', result.Content.OfType<TextContentBlock>().Select(c => c.Text));
}
