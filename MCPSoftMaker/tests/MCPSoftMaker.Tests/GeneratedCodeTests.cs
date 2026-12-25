using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using MCPSoftMaker.Core;
using MCPSoftMaker.Core.Portable;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MCPSoftMaker.Tests;

/// <summary>Builds and runs the code written for the user. These tests are slow and download the packages the first time.</summary>
public class GeneratedCodeTests
{
    [Fact]
    public async Task The_servers_and_libraries_of_a_project_work()
    {
        using var workspace = new TemporaryWorkspace();
        var created = await workspace.Projects.CreateAsync(workspace.Options("My-App", "avalonia", ProjectType.Gui) with
        {
            ApiServer = true, Finance = true, ClaudeTools = [ClaudeTools.Examples.First(e => e.Source == McpServerSource.NewServer && e.Kind == ClaudeToolKind.McpServer)]
        });
        Assert.True(created.Warnings.Count == 0, string.Join('\n', created.Warnings));
        var project = created.Project;
        var models = new ModelService(workspace.Design);
        var text = string.Concat(Enumerable.Repeat("the cat sits on the mat. the dog runs in the park. ", 200));
        var generator = TextGeneratorTrainer.Train(text, new(16, 1, 16, 4) { MaximumSteps = 20, Duration = TimeSpan.FromMinutes(1) }).Model;
        using (var file = new MemoryStream())
        {
            generator.Save(file);
            models.Add(project, "Story", new TrainedModel(ModelService.Generation, file.ToArray(), "test", t => t), "test");
        }
        var examples = Enumerable.Range(0, 60).Select(i => new LabeledText(i % 2 == 0 ? $"great phone {i}" : $"awful phone {i}", i % 2 == 0 ? "good" : "bad")).ToArray();
        models.Add(project, "Opinion", ModelService.TrainClassifier(examples, null, default), "test");
        models.AddOllama(project, "Assistant", "llama3.2");
        await BuildAsync(project);

        // The REST server.
        var start = new ProcessStartInfo("dotnet", ["run", "--no-build", "--project", "src/My-App.Api", "--urls", "http://127.0.0.1:5987"])
        {
            WorkingDirectory = project.Folder, UseShellExecute = false, Environment = { ["API_KEY"] = "secret" }
        };
        using (var server = Process.Start(start)!)
        {
            try
            {
                using var http = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5987") };
                await WaitAsync(http);
                Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/status")).StatusCode);
                http.DefaultRequestHeaders.Add("X-Api-Key", "secret");
                Assert.Contains("ok", await http.GetStringAsync("/api/status"));
                Assert.Contains("Story", await http.GetStringAsync("/api/models"));
                var answer = await http.PostAsJsonAsync("/api/models/Story/generate", new { prompt = "the cat ", length = 20 });
                Assert.Equal(20, JsonNode.Parse(await answer.Content.ReadAsStringAsync())!["text"]!.GetValue<string>().Length);
                Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsJsonAsync("/api/models/Story/generate", new { prompt = "a", length = -1 })).StatusCode);
                Assert.Contains("good", await (await http.PostAsJsonAsync("/api/models/Opinion/classify", new { text = "great phone" })).Content.ReadAsStringAsync());
                Assert.Contains("AAPL", await http.GetStringAsync("/api/market/instruments?search=apple"));
                Assert.Contains("UNRATE", await http.GetStringAsync("/api/macro"));
                Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync("/api/market/AAPL%2F..%2Fx/history")).StatusCode);
                Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync("/api/market/AAPL/history?range=2y")).StatusCode);
            }
            finally
            {
                server.Kill(true);
                await server.WaitForExitAsync();
            }
        }

        // The MCP server, started exactly as Claude Code does it.
        var entry = JsonNode.Parse(File.ReadAllText(Path.Combine(project.Folder, ".mcp.json")))!["mcpServers"]!["tools"]!;
        await using (var client = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "tools", Command = (string)entry["command"]!, Arguments = entry["args"]!.AsArray().Select(a => (string)a!).ToArray(), WorkingDirectory = project.Folder
        }), new McpClientOptions { InitializationTimeout = TimeSpan.FromMinutes(3) }))
        {
            Assert.Equal(["find_customer", "get_status"], (await client.ListToolsAsync()).Select(t => t.Name).Order());
            var result = await client.CallToolAsync("find_customer", new Dictionary<string, object?> { ["name"] = "A" });
            Assert.Contains("not written yet", result.Content.OfType<TextContentBlock>().Single().Text);
        }
    }

    [Fact]
    public async Task The_financial_application_builds()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("My-Market", FinanceService.Application);
        await BuildAsync(project);
        Assert.Contains(workspace.Store.Screens(project.Id), s => s.Name == "MarketScreen");
        Assert.DoesNotContain(Directory.EnumerateFiles(Path.Combine(project.Folder, "src"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains("obj")), f => File.ReadAllText(f).Contains("LMMarketPulse"));
    }

    /// <summary>Without its script, a Blazor page appears but its buttons do nothing.</summary>
    [Fact]
    public async Task A_Blazor_site_serves_its_script()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("My-Site", "blazor", ProjectType.WebServer);
        await BuildAsync(project);
        var log = new System.Text.StringBuilder();
        void Collect(object? _, DataReceivedEventArgs line) { if (line.Data is { } text) lock (log) log.AppendLine(text); }
        using var server = Process.Start(new ProcessStartInfo("dotnet", ["run", "--no-build", "--project", "src/My-Site", "--urls", "http://127.0.0.1:5400"])
        {
            // The output is read and kept: Blazor logs a lot, and a full output pipe would stop the server from answering.
            WorkingDirectory = project.Folder, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
        })!;
        server.OutputDataReceived += Collect;
        server.ErrorDataReceived += Collect;
        server.BeginOutputReadLine();
        server.BeginErrorReadLine();
        try
        {
            using var http = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5400") };
            await WaitAsync(http);
            Assert.Contains("<h1>My-Site</h1>", await http.GetStringAsync("/"));
            Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/_framework/blazor.web.js")).StatusCode);
        }
        catch (Exception problem) when (problem is not Xunit.Sdk.XunitException)
        {
            string exited = server.HasExited ? $"exited with code {server.ExitCode}" : "still running";
            string text; lock (log) text = log.ToString();
            throw new InvalidOperationException($"The Blazor server did not answer ({exited}). Its output:\n{text}", problem);
        }
        finally
        {
            server.Kill(true);
            await server.WaitForExitAsync();
        }
    }

    /// <summary>Two local servers answer like Claude and Ollama: no key and no internet are needed.</summary>
    [Fact]
    public async Task The_agents_of_a_project_work()
    {
        using var workspace = new TemporaryWorkspace();
        var created = await workspace.Projects.CreateAsync(workspace.Options("My-Agents", "avalonia", ProjectType.Gui) with
        {
            ApiServer = true,
            Agents =
            [
                AgentService.Examples[0] with { AnswerTokens = 32_000, Effort = "high", Tools = AgentService.Examples[0].Tools + "\nset_price(value:number, final:bool?)!: Changes a \"price\" {0}" },
                AgentService.Examples[1] with { Name = "Local", Provider = AgentService.Ollama, Model = "qwen3", Screen = false }
            ]
        });
        Assert.True(created.Warnings.Count == 0, string.Join('\n', created.Warnings));
        var project = created.Project;
        await BuildAsync(project);
        var files = Directory.CreateDirectory(Path.Combine(project.Folder, "agent-files"));
        File.WriteAllText(Path.Combine(files.FullName, "facts.txt"), "The sky is blue.");

        // Claude: it reads a file, asks to write another one, then answers.
        using (var claude = new FakeServer(5988, body => body["messages"]!.AsArray().Count switch
               {
                   1 => Claude("tool_use", """{"type":"thinking","thinking":"","signature":"abc"}""", Use("a", "read_file", """{"path":"facts.txt"}"""), Use("b", "read_file", """{"path":"../My-Agents.slnx"}""")),
                   3 => Claude("tool_use", Use("c", "write_file", """{"path":"out/report.txt","content":"Blue"}"""), Use("d", "find_customer", """{"name":"A"}""")),
                   _ => Claude("end_turn", """{"type":"text","text":"It is done."}""")
               }))
        {
            var run = await RunAgentAsync(project, "Assistant", "y\n", new() { ["ANTHROPIC_BASE_URL"] = "http://127.0.0.1:5988", ["ANTHROPIC_API_KEY"] = "test" });
            Assert.True(run.Success, run.Output);
            Assert.Contains("It is done.", run.Output);
            Assert.Equal("Blue", File.ReadAllText(Path.Combine(files.FullName, "out", "report.txt")));
            Assert.Equal(3, claude.Requests.Count);
            var (first, second, third) = (claude.Requests[0], claude.Requests[1], claude.Requests[2]);
            Assert.Equal("claude-opus-5-6", (string?)first["model"]);
            Assert.Equal("high", (string?)first["output_config"]!["effort"]);
            Assert.Equal("default", (string?)first["fallbacks"]);
            Assert.Null(first["temperature"]);
            Assert.Equal(["current_time", "list_files", "read_file", "write_file", "find_customer", "set_price"], first["tools"]!.AsArray().Select(t => (string)t!["name"]!));
            Assert.Equal("number", (string?)first["tools"]![5]!["input_schema"]!["properties"]!["value"]!["type"]);
            Assert.Equal("abc", (string?)second["messages"]![1]!["content"]![0]!["signature"]);
            Assert.Contains("The sky is blue.", second["messages"]![2]!.ToJsonString());
            Assert.Contains("outside the work folder", second["messages"]![2]!["content"]![1]!.ToJsonString());
            Assert.Contains("not written yet", third["messages"]![4]!["content"]![1]!.ToJsonString());
        }

        // Ollama: the first agent gives the work to a second one.
        using (var ollama = new FakeServer(11434, body => (string?)body["messages"]!.AsArray().Last()!["content"] switch
               {
                   "part" => """{"message":{"role":"assistant","content":"The part is ready."},"done_reason":"stop","eval_count":5}""",
                   "The part is ready." => """{"message":{"role":"assistant","content":"All is ready."},"done_reason":"stop","eval_count":5}""",
                   _ => """{"message":{"role":"assistant","content":"","tool_calls":[{"function":{"name":"delegate","arguments":{"task":"part"}}}]},"done_reason":"stop"}"""
               }))
        {
            var run = await RunAgentAsync(project, "Local", "", []);
            Assert.True(run.Success, run.Output);
            Assert.Contains("All is ready.", run.Output);
            Assert.Contains("2 agents, 3 turns, 10 tokens", run.Output);

            // Over HTTP.
            using var server = Process.Start(new ProcessStartInfo("dotnet", ["run", "--no-build", "--project", "src/My-Agents.Api", "--urls", "http://127.0.0.1:5989"])
            {
                WorkingDirectory = project.Folder, UseShellExecute = false, Environment = { ["API_KEY"] = "secret" }
            })!;
            try
            {
                using var http = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5989") };
                await WaitAsync(http);
                Assert.Equal(HttpStatusCode.Unauthorized, (await http.PostAsJsonAsync("/api/agents/Local/run", new { task = "work" })).StatusCode);
                http.DefaultRequestHeaders.Add("X-Api-Key", "secret");
                Assert.Contains("All is ready.", await (await http.PostAsJsonAsync("/api/agents/Local/run", new { task = "work" })).Content.ReadAsStringAsync());
                Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsJsonAsync("/api/agents/Local/run", new { task = "" })).StatusCode);
            }
            finally
            {
                server.Kill(true);
                await server.WaitForExitAsync();
            }
        }

        static string Use(string id, string name, string input) => $$"""{"type":"tool_use","id":"{{id}}","name":"{{name}}","input":{{input}}}""";
        static string Claude(string stop, params string[] blocks) =>
            $$"""{"id":"m","type":"message","role":"assistant","model":"claude-opus-5-6","stop_reason":"{{stop}}","stop_sequence":null,"content":[{{string.Join(',', blocks)}}],"usage":{"input_tokens":10,"output_tokens":5} }""";
    }

    private static async Task<(bool Success, string Output)> RunAgentAsync(SoftProject project, string agent, string input, Dictionary<string, string> environment)
    {
        var start = new ProcessStartInfo("dotnet", ["run", "--no-build", "--project", "src/My-Agents.AgentApp", "--", agent, "do", "the", "work"])
        {
            WorkingDirectory = project.Folder, UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true
        };
        foreach (var (key, value) in environment) start.Environment[key] = value;
        using var process = Process.Start(start)!;
        var (output, errors) = (process.StandardOutput.ReadToEndAsync(), process.StandardError.ReadToEndAsync());
        await process.StandardInput.WriteAsync(input);
        process.StandardInput.Close();
        await process.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(2));
        return (process.ExitCode == 0, await output + await errors);
    }

    /// <summary>Answers each JSON request with a prepared JSON text.</summary>
    private sealed class FakeServer : IDisposable
    {
        private readonly HttpListener _listener = new();
        public List<JsonNode> Requests { get; } = [];

        public FakeServer(int port, Func<JsonNode, string> answer)
        {
            _listener.Prefixes.Add($"http://127.0.0.1:{port}/");
            _listener.Start();
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    var context = await _listener.GetContextAsync();
                    var body = (await JsonNode.ParseAsync(context.Request.InputStream))!;
                    lock (Requests) Requests.Add(body);
                    context.Response.ContentType = "application/json";
                    await context.Response.OutputStream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(answer(body)));
                    context.Response.Close();
                }
            });
        }

        public void Dispose() => _listener.Close();
    }

    /// <summary>The parts of a mobile application that need no phone tools: the shared code, the computer version and the web version.</summary>
    [Fact]
    public async Task The_mobile_applications_build()
    {
        using var workspace = new TemporaryWorkspace();
        var avalonia = (await workspace.Projects.CreateAsync(workspace.Options("My-Phone", "avalonia-mobile", ProjectType.Mobile) with { Finance = true, Agents = [AgentService.Examples[0]] })).Project;
        await BuildAsync(avalonia);
        var program = File.ReadAllText(Path.Combine(avalonia.Folder, "src/My-Phone/My-Phone.csproj"));
        Assert.DoesNotContain("Finance", program);
        Assert.DoesNotContain("Agents", program);

        var web = await workspace.CreateAsync("My-Web", "pwa", ProjectType.Mobile);
        var published = await ProcessRunner.RunAsync("dotnet", ["publish", "src/My-Web", "-c", "Release", "-m:1", "-nodeReuse:false", "-warnaserror", "-p:UseSharedCompilation=false", "-o", "site"], web.Folder, timeout: TimeSpan.FromMinutes(8));
        Assert.True(published.Success, published.Output[Math.Max(0, published.Output.Length - 3000)..]);
        var page = File.ReadAllText(Path.Combine(web.Folder, "site/wwwroot/index.html"));
        Assert.DoesNotContain("#[", page);
        Assert.Contains("icon.svg", File.ReadAllText(Path.Combine(web.Folder, "site/wwwroot/service-worker-assets.js")));

        // The tests of a MAUI project need neither the phone tools nor the MAUI workload.
        foreach (var maui in new[] { await workspace.CreateAsync("My-Maui", "maui", ProjectType.Mobile), await workspace.CreateAsync("My-Desk", Catalog.MauiDesktop) })
        {
            var tested = await ProcessRunner.RunAsync("dotnet", ["test", $"tests/{maui.Name}.Tests", "-m:1", "-nodeReuse:false", "-p:UseSharedCompilation=false"], maui.Folder, timeout: TimeSpan.FromMinutes(5));
            Assert.True(tested.Success, tested.Output);
        }
    }

    private static async Task BuildAsync(SoftProject project)
    {
        var result = await ProcessRunner.RunAsync("dotnet", ["build", "-m:1", "-nodeReuse:false", "-warnaserror", "-p:UseSharedCompilation=false"], project.Folder, timeout: TimeSpan.FromMinutes(8));
        Assert.True(result.Success, result.Output[Math.Max(0, result.Output.Length - 3000)..]);
    }



    private static async Task WaitAsync(HttpClient http)
    {
        for (var i = 0; ; i++)
        {
            try
            {
                await http.GetAsync("/api/status");
                return;
            }
            catch (HttpRequestException) when (i < 120)
            {
                // A cold start of the site on a loaded machine can reset the first connections for a while.
                await Task.Delay(500);
            }
        }
    }
}
