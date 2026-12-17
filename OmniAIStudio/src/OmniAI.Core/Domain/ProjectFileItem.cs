namespace OmniAI.Core.Domain;

public sealed record ProjectFileItem(
    string Name,
    string FullPath,
    long SizeInBytes,
    DateTimeOffset LastModifiedUtc);
