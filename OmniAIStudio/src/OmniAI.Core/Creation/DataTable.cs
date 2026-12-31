using System.Text;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>A table read from a CSV or TSV file whose first line names the columns.</summary>
public sealed record DataTable(IReadOnlyList<string> Header, IReadOnlyList<string[]> Rows)
{
    private const long MostBytes = 50_000_000;

    public int Place(string column)
    {
        for (var i = 0; i < Header.Count; i++)
        {
            if (Header[i].Equals(column, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        throw new InvalidDataException(UiText.F("There is no column “{0}”. Columns: {1}", column, string.Join(", ", Header)));
    }

    public IEnumerable<Labeled> Pairs(string text, string label)
    {
        var (first, second) = (Place(text), Place(label));
        return first != second
            ? Rows.Select(row => new Labeled(row[first], row[second]))
            : throw new InvalidDataException(UiText.T("Choose two different columns."));
    }

    public static DataTable Read(string path)
    {
        var text = ReadFile(path);
        var firstLine = text.Split('\n', 2)[0];
        var separator = new[] { ',', ';', '\t' }.MaxBy(c => firstLine.Count(letter => letter == c));
        var rows = Split(text, separator);
        if (rows.Count < 2)
        {
            throw new InvalidDataException(UiText.T("Use a CSV file whose first line gives the names of the columns."));
        }

        var header = rows[0].Select(name => name.Trim()).ToArray();
        return header.Distinct(StringComparer.OrdinalIgnoreCase).Count() == header.Length
            ? new DataTable(header, rows.Skip(1).Where(row => row.Length == header.Length).ToArray())
            : throw new InvalidDataException(UiText.T("Two columns of this file have the same name."));
    }

    /// <summary>A text file, or every .txt and .md file of a folder.</summary>
    public static string ReadText(string path)
    {
        if (!Directory.Exists(path))
        {
            return ReadFile(path);
        }

        var files = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
            .Where(file => Path.GetExtension(file).ToLowerInvariant() is ".txt" or ".md").Order(StringComparer.OrdinalIgnoreCase).ToArray();
        if (files.Length == 0)
        {
            throw new InvalidDataException(UiText.T("This folder has no .txt or .md file."));
        }

        return files.Sum(file => new FileInfo(file).Length) <= MostBytes
            ? string.Join("\n\n", files.Select(ReadFile))
            : throw new InvalidDataException(UiText.T("Use at most 50 MB of data."));
    }

    private static string ReadFile(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(UiText.F("The file was not found: {0}", path));
        }

        if (new FileInfo(path).Length > MostBytes)
        {
            throw new InvalidDataException(UiText.T("Use at most 50 MB of data."));
        }

        var bytes = File.ReadAllBytes(path);
        string text;
        try
        {
            using var reader = new StreamReader(new MemoryStream(bytes), new UTF8Encoding(false, throwOnInvalidBytes: true));
            text = reader.ReadToEnd();
        }
        catch (DecoderFallbackException)
        {
            // Many older Windows programs still write this encoding.
            text = Encoding.Latin1.GetString(bytes);
        }

        return text.Contains('\0') ? throw new InvalidDataException(UiText.T("This is not a text file.")) : text;
    }

    private static List<string[]> Split(string text, char separator)
    {
        var (rows, row, cell, inQuotes) = (new List<string[]>(), new List<string>(), new StringBuilder(), false);
        for (var i = 0; i <= text.Length; i++)
        {
            var letter = i < text.Length ? text[i] : '\n';
            if (inQuotes && i < text.Length)
            {
                if (letter != '"')
                {
                    cell.Append(letter);
                }
                else if (i + 1 < text.Length && text[i + 1] == '"')
                {
                    cell.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = false;
                }
            }
            else if (letter == '"' && cell.Length == 0)
            {
                inQuotes = true;
            }
            else if (letter == separator || letter == '\n')
            {
                row.Add(cell.ToString());
                cell.Clear();
                if (letter == '\n')
                {
                    if (row.Count > 1 || row[0].Length > 0)
                    {
                        rows.Add(row.ToArray());
                    }

                    row.Clear();
                }
            }
            else if (letter != '\r')
            {
                cell.Append(letter);
            }
        }

        return rows;
    }
}
