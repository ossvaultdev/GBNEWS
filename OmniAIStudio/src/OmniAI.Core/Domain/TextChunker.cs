namespace OmniAI.Core.Domain;

/// <summary>Cuts a text into chunks of a limited size, at the end of a paragraph, a sentence or a word when possible.</summary>
public static class TextChunker
{
    private static readonly string[] Breaks = ["\n\n", "\n", ". ", " "];

    public static IEnumerable<string> Split(string text, int size, int overlap)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 50);
        ArgumentOutOfRangeException.ThrowIfNegative(overlap);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(overlap, size / 2);
        text = text.ReplaceLineEndings("\n");
        var start = 0;
        while (start < text.Length)
        {
            var end = Math.Min(start + size, text.Length);
            if (end < text.Length)
            {
                end = FindBreak(text, start + size / 2, end);
            }

            var chunk = text[start..end].Trim();
            if (chunk.Length > 0)
            {
                yield return chunk;
            }

            if (end == text.Length)
            {
                yield break;
            }

            start = overlap == 0 ? end : FindWordStart(text, end - overlap, end);
        }
    }

    private static int FindBreak(string text, int from, int to)
    {
        foreach (var separator in Breaks)
        {
            var position = text.LastIndexOf(separator, to - 1, to - from, StringComparison.Ordinal);
            if (position >= from)
            {
                return position + separator.Length;
            }
        }

        // Never between the two halves of one character.
        return char.IsLowSurrogate(text[to]) ? to - 1 : to;
    }

    private static int FindWordStart(string text, int from, int to)
    {
        var space = text.IndexOf(' ', from, to - from);
        return space >= 0 ? space + 1 : to;
    }
}
