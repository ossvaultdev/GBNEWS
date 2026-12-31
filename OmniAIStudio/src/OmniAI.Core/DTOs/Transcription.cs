namespace OmniAI.Core.DTOs;

/// <param name="Language">A code such as "fr", or "auto" to detect it.</param>
/// <param name="Prompt">Words that help the model: proper names, technical terms.</param>
public sealed record TranscriptionOptions(
    string Language = "auto",
    bool TranslateToEnglish = false,
    int Threads = 0,
    double Temperature = 0,
    string Prompt = "");

public sealed record TranscriptionSegment(TimeSpan Start, TimeSpan End, string Text);

public sealed record TranscriptionResult(
    IReadOnlyList<TranscriptionSegment> Segments,
    string? Language,
    TimeSpan Duration)
{
    public string Text => string.Concat(Segments.Select(segment => segment.Text)).Trim();
}
