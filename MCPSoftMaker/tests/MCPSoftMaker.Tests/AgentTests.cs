using System.Text.Json;
using MCPSoftMaker.Core;
using MCPSoftMaker.Core.Portable;

namespace MCPSoftMaker.Tests;

public class AgentTests
{
    [Fact]
    public async Task A_simple_agent_uses_its_tools_until_the_task_is_done()
    {
        var tool = new AgentTool("double", "", [new("value", "int")], (a, _) => Task.FromResult($"{a.Integer("value") * 2}"));
        var agent = new Agent(new FakeModel((_, last) => last is null ? Turn(("double", new { value = 21 }), ("double", new { value = "x" }), ("absent", new { })) :
            Say(string.Join('|', last.Select(r => $"{r.Failed}:{r.Text}")))), new(), [tool]);
        var result = await agent.RunAsync("go");
        Assert.True(result.Finished);
        Assert.StartsWith("False:42|True:", result.Answer);
        Assert.Equal((1, 2, 20L), (result.Agents, result.Turns, result.Tokens));
    }

    [Fact]
    public async Task Recursive_agents_share_their_limits()
    {
        // Every agent wants four others: without limits this would never end.
        FakeModel Greedy() => new((_, last) => last is null
            ? Turn(Enumerable.Range(0, 4).Select(i => ("delegate", (object)new { task = $"part {i}" })).ToArray()) : Say("ok"));
        var depths = new System.Collections.Concurrent.ConcurrentBag<int>();
        var result = await new Agent(Greedy(), new() { MaxDepth = 3, MaxAgents = 9 }, []) { Progress = s => depths.Add(s.Depth) }.RunAsync("go");
        Assert.True(result.Finished);
        Assert.Equal(9, result.Agents);
        Assert.InRange(depths.Max(), 1, 3);

        result = await new Agent(Greedy(), new() { MaxDepth = 5, MaxAgents = 100, MaxTokens = 50 }, []).RunAsync("go");
        Assert.False(result.Finished);
        Assert.Contains("token", result.Reason);

        // A simple agent does not have the tool.
        Assert.Equal(1, (await new Agent(Greedy(), new(), []).RunAsync("go")).Agents);
    }

    [Fact]
    public async Task The_limits_of_turns_and_time_stop_an_agent()
    {
        var turns = await new Agent(new FakeModel((_, _) => Turn(("current_time", new { }))), new() { MaxTurns = 4 }, [AgentTools.CurrentTime]).RunAsync("go");
        Assert.Equal((false, 4), (turns.Finished, turns.Turns));
        var slow = new AgentTool("wait", "", [], async (_, token) => { await Task.Delay(Timeout.Infinite, token); return ""; });
        var time = await new Agent(new FakeModel((_, _) => Turn(("wait", new { }))), new() { TimeLimit = TimeSpan.FromMilliseconds(200) }, [slow]).RunAsync("go");
        Assert.Contains("time", time.Reason);
        using var stop = new CancellationTokenSource(100);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new Agent(new FakeModel((_, _) => Turn(("wait", new { }))), new(), [slow]).RunAsync("go", stop.Token));
    }

    [Fact]
    public async Task Files_stay_in_the_folder_and_writing_needs_an_approval()
    {
        using var workspace = new TemporaryWorkspace();
        var folder = Path.Combine(workspace.Folder, "work");
        Task<AgentResult> Run(string tool, object arguments, bool? approve = null) => new Agent(
            new FakeModel((_, last) => last is null ? Turn((tool, arguments)) : Say(last[0].Text)), new(), [.. AgentTools.ReadFiles(folder), AgentTools.WriteFile(folder)])
            { Approve = approve is { } allowed ? (_, _) => Task.FromResult(allowed) : null }.RunAsync("go");

        Assert.Contains("not approved", (await Run("write_file", new { path = "a.txt", content = "x" })).Answer);
        Assert.Contains("not approved", (await Run("write_file", new { path = "a.txt", content = "x" }, false)).Answer);
        Assert.False(File.Exists(Path.Combine(folder, "a.txt")));
        Assert.Contains("written", (await Run("write_file", new { path = "sub/a.txt", content = "x" }, true)).Answer);
        Assert.Equal("x", (await Run("read_file", new { path = "sub/a.txt" })).Answer);
        Assert.Contains("sub/a.txt (1)", (await Run("list_files", new { })).Answer);
        foreach (var path in new[] { "../x.txt", "sub/../../x.txt", "C:/Windows/win.ini", "/x.txt", "../work2/x", "..\\x.txt", "D:x.txt" })
            Assert.Contains("outside", (await Run("write_file", new { path, content = "x" }, true)).Answer);
    }

    [Fact]
    public async Task An_agent_is_added_changed_and_removed()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var agents = new AgentService(workspace.Design);
        var agent = agents.Add(project, AgentService.Examples[0] with { Instructions = "Say \"hello\" {now}\nand C:\\new" });
        Assert.Equal(AgentService.Simple, agent.Kind);
        Assert.Contains(workspace.Store.Screens(project.Id), s => s.Name == "AssistantScreen");
        var tools = Path.Combine(project.Folder, "src", project.Name + ".Agents", "AssistantTools.cs");
        File.WriteAllText(tools, File.ReadAllText(tools).Replace("// To do", "// My code"));

        agents.Add(project, AgentService.Examples[1] with { Name = "assistant", Tools = AgentService.Examples[0].Tools + "\nsend_mail(to:string)!: Sends" });
        var only = Assert.Single(agents.List(project));
        Assert.Equal(("Assistant", true), (only.Name, only.Recursive));
        var code = File.ReadAllText(tools);
        Assert.Contains("// My code", code);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(code, "FindCustomer\\("));
        Assert.Contains("SendMail(string @to", code);
        Assert.Contains("NeedsApproval: true", File.ReadAllText(Path.Combine(Path.GetDirectoryName(tools)!, "Assistant.cs")));
        Assert.Contains("## AI agents", File.ReadAllText(Write(workspace.Design, project)));

        agents.Remove(project, agents.Find(project, "Assistant")!);
        Assert.Empty(agents.List(project));
        Assert.True(File.Exists(tools));
        Assert.False(File.Exists(Path.Combine(Path.GetDirectoryName(tools)!, "Assistant.cs")));
    }

    [Fact]
    public void Wrong_parameters_are_refused()
    {
        var good = AgentService.Examples[1];
        AgentService.Check(good);
        foreach (var bad in new[]
                 {
                     good with { Name = "" }, good with { Name = "MyTools" }, good with { Instructions = " " }, good with { Model = "gpt" }, good with { Provider = "Other" }, good with { Effort = "huge" },
                     good with { MaxTurns = 0 }, good with { MaxDepth = 6 }, good with { MaxAgents = 1 }, good with { TotalTokens = 10 }, good with { Minutes = 0 }, good with { Parallel = 17 },
                     good with { AnswerTokens = 1 }, good with { Folder = "" }, good with { Tools = "bad line" }, good with { Tools = "read_file(a:string): Reads" }
                 })
            Assert.Throws<InvalidOperationException>(() => AgentService.Check(bad));
    }

    private static string Write(DesignService design, SoftProject project)
    {
        DesignDocument.Write(design, project);
        return Path.Combine(project.Folder, DesignDocument.RelativePath);
    }

    private static AgentTurn Say(string text) => new(text, [], 10);
    private static AgentTurn Turn(params (string Tool, object Arguments)[] calls) => new("", calls.Select((c, i) => new AgentCall($"{i}", c.Tool,
        JsonSerializer.SerializeToElement(c.Arguments).EnumerateObject().ToDictionary(p => p.Name, p => p.Value))).ToArray(), 10);

    private sealed class FakeModel(Func<string, IReadOnlyList<AgentCallResult>?, AgentTurn> answer) : IAgentModel
    {
        public IAgentConversation Start(string instructions, IReadOnlyList<AgentTool> tools) => new Conversation(answer);

        private sealed class Conversation(Func<string, IReadOnlyList<AgentCallResult>?, AgentTurn> answer) : IAgentConversation
        {
            public async Task<AgentTurn> AskAsync(string task, CancellationToken cancellationToken)
            {
                await Task.Yield();
                return answer(task, null);
            }

            public Task<AgentTurn> AnswerAsync(IReadOnlyList<AgentCallResult> results, CancellationToken cancellationToken) => Task.FromResult(answer("", results));
        }
    }
}
