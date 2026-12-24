using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;

namespace LMMarketPulse;

/// <summary>
/// Claude, through the official Anthropic package. The key is read from the environment variable ANTHROPIC_API_KEY,
/// or from the sign-in of the program "ant". It is never written in the source code.
/// </summary>
/// <param name="effort">low, medium, high, xhigh or max. Empty: the usual one of the model.</param>
public sealed class ClaudeAgentModel(string model, int maxAnswerTokens = 16000, string effort = "") : IAgentModel
{
    // When these models decline a request, the API can answer with the model that it recommends instead.
    private static readonly HashSet<string> WithFallback =
        ["claude-opus-5-6", "claude-opus-5-5", "claude-opus-5", "claude-sonnet-5-6", "claude-sonnet-5-5", "claude-fable-5-2", "claude-fable-5-1"];

    private readonly AnthropicClient _client = new();

    public IAgentConversation Start(string instructions, IReadOnlyList<AgentTool> tools) => new Conversation(this, instructions, tools);

    private sealed class Conversation(ClaudeAgentModel owner, string instructions, IReadOnlyList<AgentTool> tools) : IAgentConversation
    {
        // Messages are only added: Claude checks that its earlier reasoning has not been changed.
        private readonly List<BetaMessageParam> _messages = [];
        private readonly BetaToolUnion[] _tools = tools.Select(t => (BetaToolUnion)new BetaTool
        {
            Name = t.Name, Description = t.Description, InputSchema = new InputSchema { Properties = AgentArguments.Properties(t), Required = AgentArguments.Required(t) }
        }).ToArray();

        public Task<AgentTurn> AskAsync(string task, CancellationToken cancellationToken)
        {
            _messages.Add(new BetaUserMessageParam { Content = task });
            return SendAsync(cancellationToken);
        }

        public Task<AgentTurn> AnswerAsync(IReadOnlyList<AgentCallResult> results, CancellationToken cancellationToken)
        {
            // All the results go back in one message.
            _messages.Add(new BetaUserMessageParam
            {
                Content = results.Select(r => (BetaContentBlockParam)new BetaToolResultBlockParam { ToolUseID = r.Call.Id, Content = r.Text, IsError = r.Failed }).ToList()
            });
            return SendAsync(cancellationToken);
        }

        private async Task<AgentTurn> SendAsync(CancellationToken cancellationToken)
        {
            var request = new MessageCreateParams
            {
                Model = owner.Model, MaxTokens = owner.MaxAnswerTokens, Messages = _messages.ToList(), Tools = _tools,
                // The beginning of the conversation is read again at each turn: the cache makes it cheaper.
                CacheControl = new BetaCacheControlEphemeral()
            };
            if (instructions.Length > 0) request = request with { System = instructions };
            if (owner.Effort.Length > 0) request = request with { OutputConfig = new BetaOutputConfig { Effort = Enum.Parse<Effort>(owner.Effort, true) } };
            if (WithFallback.Contains(owner.Model)) request = request with { Fallbacks = new Default(), Betas = ["server-side-fallback-2026-07-01"] };

            BetaMessage answer;
            try
            {
                answer = await owner._client.Beta.Messages.Create(request, cancellationToken);
            }
            catch (AnthropicUnauthorizedException exception)
            {
                throw new InvalidOperationException("Claude refused the key. Check the environment variable ANTHROPIC_API_KEY.", exception);
            }
            catch (AnthropicRateLimitException exception)
            {
                throw new InvalidOperationException("The limit of your Claude account is reached. Try again later.", exception);
            }
            catch (AnthropicException exception)
            {
                throw new InvalidOperationException($"Claude did not answer: {exception.Message}", exception);
            }

            _messages.Add(new BetaAssistantMessageParam { Content = answer.Content.Select(b => new BetaContentBlockParam(b.Json)).ToList() });
            var calls = new List<AgentCall>();
            var text = new List<string>();
            foreach (var block in answer.Content)
            {
                if (block.TryPickText(out var part)) text.Add(part.Text);
                else if (block.TryPickToolUse(out var use)) calls.Add(new AgentCall(use.ID, use.Name, use.Input));
            }
            var stop = answer.StopReason?.Raw() ?? "";
            var tokens = answer.Usage.InputTokens + answer.Usage.OutputTokens + (answer.Usage.CacheReadInputTokens ?? 0) + (answer.Usage.CacheCreationInputTokens ?? 0);
            return new AgentTurn(string.Join("\n", text), stop == "tool_use" ? calls : [], tokens, stop switch
            {
                "tool_use" or "end_turn" or "stop_sequence" => "",
                "max_tokens" => "The answer is longer than the limit for one answer.",
                "refusal" => "Claude declined this request.",
                _ => $"Claude stopped: {stop}."
            });
        }
    }

    private string Model { get; } = model;
    private int MaxAnswerTokens { get; } = maxAnswerTokens;
    private string Effort { get; } = effort;
}
