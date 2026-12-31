namespace OmniAI.Core.DTOs;

public sealed record ComfyPromptResult(string PromptId);

public sealed record ComfyServerInfo(string Version, string Device);

public sealed record ComfyImage(string FileName, string Subfolder, string Type);

/// <summary>The end of a task: its pictures, or the reason of its failure.</summary>
public sealed record ComfyOutcome(IReadOnlyList<ComfyImage> Images, string? Error = null);
