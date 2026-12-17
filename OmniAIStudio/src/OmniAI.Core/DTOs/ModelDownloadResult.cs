namespace OmniAI.Core.DTOs;

public sealed record ModelDownloadResult(
    string FilePath,
    long SizeInBytes,
    string Sha256);
