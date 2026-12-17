namespace OmniAI.Core.Domain;

public sealed record ChatTurn(
    string Role,
    string Content,
    IReadOnlyList<string>? Images = null);
