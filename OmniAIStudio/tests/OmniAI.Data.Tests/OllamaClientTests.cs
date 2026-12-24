using System.Net;
using System.Text;
using System.Text.Json;
using OmniAI.Core.DTOs;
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
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:11434/")
        };
        var client = new OllamaClient(httpClient);

        var result = await client.GenerateAsync(new OllamaGenerationRequest(
            "llava",
            "What is in this picture?",
            ["aW1hZ2U="],
            [new OllamaChatMessage("user", "Hello")]));

        Assert.Equal("A red bicycle", result.Response);
        using var body = JsonDocument.Parse(submittedBody!);
        var messages = body.RootElement.GetProperty("messages");
        Assert.Equal(2, messages.GetArrayLength());
        Assert.Equal("Hello", messages[0].GetProperty("content").GetString());
        Assert.Equal(
            "aW1hZ2U=",
            messages[1].GetProperty("images")[0].GetString());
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
            """{"error":{"type":"prompt_no_outputs","message":"Prompt has no outputs"},"node_errors":{}}"""));

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.QueuePromptAsync(new ComfyPromptRequest(workflow.RootElement.Clone())));

        Assert.Contains("Prompt has no outputs", exception.Message);
    }

    private static OllamaClient CreateClient(HttpStatusCode status, string body) =>
        new(CreateHttpClient(status, body));

    private static HttpClient CreateHttpClient(HttpStatusCode status, string body) =>
        new(new StubHttpMessageHandler(_ => Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        })))
        {
            BaseAddress = new Uri("http://localhost/")
        };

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
