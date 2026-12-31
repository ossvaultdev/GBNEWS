using System.Text;

namespace OmniAI.Core.Creation;

/// <summary>
/// Turns a text into numbers: each word, beginning of word and pair of words adds to one of the cells of a vector.
/// The place of a word is calculated, so no dictionary is needed and an unknown word is never a problem.
/// </summary>
public static class TextFeatures
{
    public const int Cells = 1 << 14;

    /// <summary>The cells that are not zero, for a vector of length 1.</summary>
    public static Dictionary<int, float> Sparse(string text)
    {
        var words = Words(text);
        var cells = new Dictionary<int, float>();
        for (var i = 0; i < words.Count; i++)
        {
            Count(words[i], 1);
            if (words[i].Length > 5)
            {
                // "delivery" and "deliveries" share their beginning.
                Count(words[i][..5] + "*", 0.5f);
            }

            if (i > 0)
            {
                Count(words[i - 1] + " " + words[i], 0.7f);
            }
        }

        foreach (var cell in cells.Keys)
        {
            cells[cell] = MathF.Log(1 + cells[cell]);
        }

        Normalize(cells);
        return cells;

        void Count(string term, float value)
        {
            var cell = Cell(term);
            cells[cell] = cells.GetValueOrDefault(cell) + value;
        }
    }

    public static float[] Dense(string text)
    {
        var vector = new float[Cells];
        foreach (var (cell, value) in Sparse(text))
        {
            vector[cell] = value;
        }

        return vector;
    }

    /// <summary>A word that few texts hold says more than a word that is everywhere.</summary>
    public static float[] Rarity(IReadOnlyCollection<Dictionary<int, float>> texts)
    {
        var seen = new int[Cells];
        foreach (var text in texts)
        {
            foreach (var cell in text.Keys)
            {
                seen[cell]++;
            }
        }

        return seen.Select(count => MathF.Log((texts.Count + 1f) / (count + 1f)) + 0.2f).ToArray();
    }

    public static Dictionary<int, float> Weigh(Dictionary<int, float> text, float[] rarity)
    {
        var weighed = text.ToDictionary(cell => cell.Key, cell => cell.Value * rarity[cell.Key]);
        Normalize(weighed);
        return weighed;
    }

    public static List<string> Words(string text)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        foreach (var letter in text.Normalize(NormalizationForm.FormC).ToLowerInvariant() + " ")
        {
            if (char.IsLetterOrDigit(letter))
            {
                word.Append(letter);
            }
            else if (word.Length > 0)
            {
                words.Add(word.ToString());
                word.Clear();
            }
        }

        return words;
    }

    private static void Normalize(Dictionary<int, float> cells)
    {
        var length = MathF.Sqrt(cells.Values.Sum(value => value * value));
        if (length == 0)
        {
            return;
        }

        foreach (var cell in cells.Keys)
        {
            cells[cell] /= length;
        }
    }

    // string.GetHashCode changes at each start of the program: a saved model needs a stable place (FNV-1a).
    private static int Cell(string term)
    {
        var hash = 2166136261u;
        foreach (var value in Encoding.UTF8.GetBytes(term))
        {
            hash = unchecked((hash ^ value) * 16777619u);
        }

        return (int)((hash ^ (hash >> 14)) % Cells);
    }
}
