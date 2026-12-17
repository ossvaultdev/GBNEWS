namespace OmniAI.Core.DTOs;

public sealed record OllamaGenerationResult(
    string Model,
    string Response,
    bool Done);
