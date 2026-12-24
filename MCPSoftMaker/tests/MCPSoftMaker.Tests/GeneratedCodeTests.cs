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
            catch (HttpRequestException) when (i < 60)
            {
                await Task.Delay(500);
            }
        }
    }
}
