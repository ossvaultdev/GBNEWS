namespace OmniAI.Core.DTOs;

public sealed record OllamaModelInfo(
    string Name,
    long SizeInBytes,
    DateTimeOffset? ModifiedAt);
