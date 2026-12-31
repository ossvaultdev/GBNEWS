namespace OmniAI.Core.DTOs;

public sealed record OllamaGenerationRequest(
    string Model,
    string Prompt,
    IReadOnlyList<string>? Images = null,
    IReadOnlyList<OllamaChatMessage>? History = null,
    ChatOptions? Options = null);

/// <summary>How the model writes its answer.</summary>
public sealed record ChatOptions(
    string? SystemPrompt = null,
    double Temperature = 0.7,
    double TopP = 0.9,
    int ContextLength = 4096,
    int MaximumTokens = 1024);
