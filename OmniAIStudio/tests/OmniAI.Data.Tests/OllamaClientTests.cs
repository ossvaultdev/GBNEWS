using System.Net;
using System.Text;
using System.Text.Json;
using OmniAI.Core.DTOs;
using OmniAI.Core.Settings;
using OmniAI.Engines.Clients;

namespace OmniAI.Data.Tests;

public sealed class OllamaClientTests
{
    [Fact]
    public async Task GenerateAsync_SendsConversationHistoryAndVisionImage()
    {
        string? submittedBody = null;
        var handler = new StubHttpMessageHandler(async request =>
        {
            Assert.Equal("/api/chat", request.RequestUri?.AbsolutePath);
            submittedBody = await request.Content!.ReadAsStringAsync();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"model":"llava","message":{"content":"A red bicycle"},"done":true}""",
                    Encoding.UTF8,
                    "application/json")
            };
        });
        using var httpClient = new HttpClient(handler);
        var client = new OllamaClient(httpClient, new StudioSettings());

        var result = await client.GenerateAsync(new OllamaGenerationRequest(
            "llava",
            "What is in this picture?",
            ["aW1hZ2U="],
            [new OllamaChatMessage("user", "Hello")],
            new ChatOptions("Be brief", TopP: 0.5, ContextLength: 2048)));

        Assert.Equal("A red bicycle", result.Response);
        using var body = JsonDocument.Parse(submittedBody!);
        var messages = body.RootElement.GetProperty("messages");
        Assert.Equal(3, messages.GetArrayLength());
        Assert.Equal("system", messages[0].GetProperty("role").GetString());
        Assert.Equal(2048, body.RootElement.GetProperty("options").GetProperty("num_ctx").GetInt32());
        Assert.Equal(0.5, body.RootElement.GetProperty("options").GetProperty("top_p").GetDouble());
        Assert.Equal("Hello", messages[1].GetProperty("content").GetString());
        Assert.Equal(
            "aW1hZ2U=",
            messages[2].GetProperty("images")[0].GetString());
    }

    [Fact]
    public async Task GetModelsAsync_AcceptsAnOllamaWithoutModels()
    {
        Assert.Empty(await CreateClient(HttpStatusCode.OK, """{"models":null}""").GetModelsAsync());
    }

    [Fact]
    public async Task GenerateAsync_ReportsTheReasonGivenByOllama()
    {
        var client = CreateClient(HttpStatusCode.NotFound, """{"error":"model 'x' not found"}""");

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GenerateAsync(new OllamaGenerationRequest("x", "Hello")));

        Assert.Contains("model 'x' not found", exception.Message);
    }

    [Fact]
    public async Task ComfyUi_ReportsWhyTheWorkflowWasRejected()
    {
        using var workflow = JsonDocument.Parse("{}");
        var client = new ComfyUiClient(CreateHttpClient(
            HttpStatusCode.BadRequest,
            """{"error":{"type":"prompt_no_outputs","message":"Prompt has no outputs"},"node_errors":{}}"""), new StudioSettings());

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.QueuePromptAsync(new ComfyPromptRequest(workflow.RootElement.Clone())));

        Assert.Contains("Prompt has no outputs", exception.Message);
    }

    private static OllamaClient CreateClient(HttpStatusCode status, string body) =>
        new(CreateHttpClient(status, body), new StudioSettings());

    private static HttpClient CreateHttpClient(HttpStatusCode status, string body) =>
        new(new StubHttpMessageHandler(_ => Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        })));

    [Fact]
    public async Task PullModel_FollowsTheProgressAndReportsAFailure()
    {
        var seen = new List<double>();
        await CreateClient(HttpStatusCode.OK, """
            {"status":"pulling","total":20000000,"completed":5000000}
            {"status":"success"}
            """).PullModelAsync("phi4-mini", new Direct(seen.Add));
        Assert.Equal([0.25], seen);

        // Ollama already answered 200 when the failure comes.
        var failure = await Assert.ThrowsAsync<HttpRequestException>(
            () => CreateClient(HttpStatusCode.OK, """{"error":"file does not exist"}""").PullModelAsync("x"));
        Assert.Contains("file does not exist", failure.Message);
        await Assert.ThrowsAsync<IOException>(
            () => CreateClient(HttpStatusCode.OK, """{"status":"pulling"}""").PullModelAsync("x"));
    }

    [Fact]
    public async Task CompatibleServer_ReceivesTheKeyOnlyInSafety()
    {
        HttpRequestMessage? sent = null;
        var handler = new StubHttpMessageHandler(request =>
        {
            sent = request;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"model":"m","choices":[{"message":{"content":"Hi"}}]}""")
            });
        });
        var settings = new StudioSettings { CompatibleAddress = "https://ai.example/v1/", ApiKey = "k" };
        var client = new CompatibleChatClient(new HttpClient(handler), settings);
        var result = await client.GenerateAsync(new OllamaGenerationRequest("m", "Hello"));
        Assert.Equal("Hi", result.Response);
        Assert.Equal("https://ai.example/v1/chat/completions", sent!.RequestUri!.AbsoluteUri);
        Assert.Equal("Bearer k", sent.Headers.Authorization!.ToString());

        settings.CompatibleAddress = "http://ai.example/v1";
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GenerateAsync(new OllamaGenerationRequest("m", "Hello")));
    }

    private sealed class Direct(Action<double> report) : IProgress<double>
    {
        public void Report(double value) => report(value);
    }

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> sendAsync)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            sendAsync(request);
    }
}
