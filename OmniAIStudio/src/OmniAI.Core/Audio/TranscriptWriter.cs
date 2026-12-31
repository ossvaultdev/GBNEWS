using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using OmniAI.Core.DTOs;

namespace OmniAI.Core.Audio;

/// <summary>Writes a transcription as a text, subtitles or data.</summary>
public static class TranscriptWriter
{
    public const string Text = "txt";
    public const string TimedText = "timed";
    public const string SubRip = "srt";
    public const string WebVtt = "vtt";
    public const string Json = "json";

    public static IReadOnlyList<string> Formats { get; } = [Text, TimedText, SubRip, WebVtt, Json];

    public static string Extension(string format) => format == TimedText ? ".txt" : "." + format;

    public static string Write(TranscriptionResult result, string format)
    {
        var text = new StringBuilder();
        switch (format)
        {
            case TimedText:
                foreach (var segment in result.Segments)
                {
                    text.AppendLine(CultureInfo.InvariantCulture, $"[{Time(segment.Start, '.')}] {segment.Text.Trim()}");
                }

                return text.ToString();
            case SubRip:
                var number = 0;
                foreach (var segment in result.Segments)
                {
                    text.AppendLine(CultureInfo.InvariantCulture, $"{++number}")
                        .AppendLine($"{Time(segment.Start, ',')} --> {Time(segment.End, ',')}")
                        .AppendLine(segment.Text.Trim())
                        .AppendLine();
                }

                return text.ToString();
            case WebVtt:
                text.AppendLine("WEBVTT").AppendLine();
                foreach (var segment in result.Segments)
                {
                    text.AppendLine($"{Time(segment.Start, '.')} --> {Time(segment.End, '.')}")
                        .AppendLine(segment.Text.Trim())
                        .AppendLine();
                }

                return text.ToString();
            case Json:
                return JsonSerializer.Serialize(
                    new
                    {
                        language = result.Language,
                        duration = result.Duration.TotalSeconds,
                        text = result.Text,
                        segments = result.Segments.Select(segment => new
                        {
                            start = segment.Start.TotalSeconds,
                            end = segment.End.TotalSeconds,
                            text = segment.Text.Trim()
                        })
                    },
                    new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
            default:
                return result.Text;
        }
    }

    private static string Time(TimeSpan time, char separator) => string.Create(
        CultureInfo.InvariantCulture,
        $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}{separator}{time.Milliseconds:000}");
}
