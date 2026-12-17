namespace OmniAI.Core.DTOs;

public sealed record OllamaGenerationRequest(
    string Model,
    string Prompt,
    IReadOnlyList<string>? Images = null,
    IReadOnlyList<OllamaChatMessage>? History = null);
