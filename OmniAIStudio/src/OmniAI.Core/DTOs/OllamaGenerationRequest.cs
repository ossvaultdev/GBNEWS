namespace OmniAI.Core.DTOs;

public sealed record OllamaGenerationRequest(
    string Model,
    string Prompt);
