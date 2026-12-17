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
