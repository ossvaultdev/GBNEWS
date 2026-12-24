using System.Net.Http.Json;
using System.Text.Json;

namespace MCPSoftMaker.Core.Portable;

/// <summary>A model run by Ollama on this computer. Choose one that can use tools, such as qwen3 or llama3.1.</summary>
/// <param name="context">Number of tokens that the model remembers. More needs more memory.</param>
public sealed class OllamaAgentModel(string model, int maxAnswerTokens = 4000, string address = "http://127.0.0.1:11434/", int context = 16384) : IAgentModel
{
    // The time limit of the agent ends a request that lasts too long.
    private readonly HttpClient _client = new() { BaseAddress = new Uri(address), Timeout = Timeout.InfiniteTimeSpan };

    public IAgentConversation Start(string instructions, IReadOnlyList<AgentTool> tools) => new Conversation(this, instructions, tools);

    private sealed class Conversation(OllamaAgentModel owner, string instructions, IReadOnlyList<AgentTool> tools) : IAgentConversation
    {
        private readonly List<object> _messages = instructions.Length > 0 ? [new { role = "system", content = instructions }] : [];
        private readonly object[] _tools = tools.Select(t => (object)new
        {
            type = "function", function = new { name = t.Name, description = t.Description, parameters = AgentArguments.Schema(t) }
        }).ToArray();
        private int _calls;

        public Task<AgentTurn> AskAsync(string task, CancellationToken cancellationToken)
        {
            _messages.Add(new { role = "user", content = task });
            return owner.SendAsync(this, cancellationToken);
        }

        public Task<AgentTurn> AnswerAsync(IReadOnlyList<AgentCallResult> results, CancellationToken cancellationToken)
        {
            foreach (var result in results)
            {
                _messages.Add(new { role = "tool", tool_name = result.Call.Tool, content = result.Failed ? $"Error: {result.Text}" : result.Text });
            }
            return owner.SendAsync(this, cancellationToken);
        }

        public object Body(string model, int maxAnswerTokens, int context) =>
            new { model, messages = _messages, tools = _tools, stream = false, options = new { num_predict = maxAnswerTokens, num_ctx = context } };

        public AgentTurn Read(JsonElement answer)
        {
            var message = answer.GetProperty("message");
            _messages.Add(message.Clone());
            var calls = new List<AgentCall>();
            if (message.TryGetProperty("tool_calls", out var list) && list.ValueKind == JsonValueKind.Array)
            {
                foreach (var function in list.EnumerateArray().Select(c => c.GetProperty("function")))
                {
                    var arguments = function.TryGetProperty("arguments", out var given) && given.ValueKind == JsonValueKind.Object
                        ? given.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone()) : [];
                    calls.Add(new AgentCall($"call{++_calls}", function.GetProperty("name").GetString() ?? "", arguments));
                }
            }
            var cut = answer.TryGetProperty("done_reason", out var reason) && reason.GetString() == "length";
            return new AgentTurn(message.TryGetProperty("content", out var text) ? text.GetString() ?? "" : "", calls,
                Count("prompt_eval_count") + Count("eval_count"), cut ? "The answer is longer than the limit for one answer." : "");

            long Count(string name) => answer.TryGetProperty(name, out var value) && value.TryGetInt64(out var number) ? number : 0;
        }
    }

    private async Task<AgentTurn> SendAsync(Conversation conversation, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _client.PostAsJsonAsync("api/chat", conversation.Body(model, maxAnswerTokens, context), cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Ollama refused the request: {text}");
            using var document = JsonDocument.Parse(text);
            return conversation.Read(document.RootElement);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or KeyNotFoundException)
        {
            throw new InvalidOperationException($"Ollama does not answer correctly at {_client.BaseAddress}. Start it, then try again.", exception);
        }
    }
}
