using System.Text;
using Microsoft.Data.Sqlite;

namespace MCPSoftMaker.Core;

public sealed record DataField(string Name, string Type);

public sealed record DataTable(string Name, IReadOnlyList<DataField> Fields);

/// <summary>Creates the empty database or file of a data source inside the project folder.</summary>
public static class DataFiles
{
    private static readonly string[] Types = ["integer", "real", "text", "boolean", "date"];

    public static string? Extension(string kind) => kind switch
    {
        "SQLite" => ".db",
        "JSON file" => ".json",
        "CSV file" => ".csv",
        "XML file" => ".xml",
        _ => null
    };

    /// <summary>The file proposed for a new data source, or nothing for a database server.</summary>
    public static string DefaultLocation(string kind, string name) =>
        Extension(kind) is { } extension ? $"data/{name}{extension}" : "";

    public static IReadOnlyList<DataTable> Parse(string text)
    {
        var tables = new List<DataTable>();
        foreach (var line in text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split(':', 2);
            var fields = (parts.Length == 2 ? parts[1] : "")
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(ParseField)
                .ToArray();
            if (fields.Length == 0)
            {
                throw new InvalidOperationException(
                    $"Table \"{parts[0]}\": write its fields after a colon, for example Customers: Id integer, Name text.");
            }
            if (fields.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase).FirstOrDefault(x => x.Count() > 1) is { } twice)
            {
                throw new InvalidOperationException($"Table \"{parts[0]}\" has two fields named {twice.Key}.");
            }
            var table = new DataTable(Names.Item(parts[0]), fields);
            if (tables.Any(x => x.Name.Equals(table.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Two tables are named {table.Name}.");
            }
            tables.Add(table);
        }
        return tables;

        static DataField ParseField(string text)
        {
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var type = words.Length > 1 ? words[1].ToLowerInvariant() : "text";
            return words.Length <= 2 && Types.Contains(type)
                ? new DataField(Names.Item(words[0]), type)
                : throw new InvalidOperationException($"Field \"{text}\": use a name and a type among {string.Join(", ", Types)}.");
        }
    }

    /// <summary>Creates the file and returns its path. An existing file is never replaced.</summary>
    public static string Create(string projectFolder, DataSource source)
    {
        if (Extension(source.Kind) is null)
        {
            throw new InvalidOperationException($"{source.Kind} runs on a server: Claude Code creates its tables from the design.");
        }

        if (source.Location.Trim().Length == 0)
        {
            throw new InvalidOperationException("Enter the location of the file in the project first.");
        }
        var root = Path.GetFullPath(projectFolder) + Path.DirectorySeparatorChar;
        var path = Path.GetFullPath(Path.Combine(root, source.Location));
        if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The file must be inside the project folder.");
        }
        if (Path.Exists(path))
        {
            throw new InvalidOperationException($"{source.Location} already exists. It was not changed.");
        }

        var tables = Parse(source.Tables);
        if (source.Kind == "CSV file" && tables.Count != 1)
        {
            throw new InvalidOperationException("A CSV file holds exactly one table.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        switch (source.Kind)
        {
            case "SQLite":
                try
                {
                    CreateDatabase(path, tables);
                }
                catch (SqliteException)
                {
                    // An incomplete database would prevent a second attempt.
                    File.Delete(path);
                    throw;
                }
                break;
            case "JSON file":
                File.WriteAllText(path, "{\n" + string.Join(",\n", tables.Select(t => $"  \"{t.Name}\": []")) + "\n}\n");
                break;
            case "CSV file":
                File.WriteAllText(path, string.Join(',', tables[0].Fields.Select(f => f.Name)) + "\n");
                break;
            default:
                File.WriteAllText(path,
                    "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<Data>\n" +
                    string.Concat(tables.Select(t => $"  <{t.Name} />\n")) + "</Data>\n");
                break;
        }
        return path;
    }

    private static void CreateDatabase(string path, IReadOnlyList<DataTable> tables)
    {
        var sql = new StringBuilder("PRAGMA user_version = 1;");
        foreach (var table in tables)
        {
            var fields = table.Fields.Select(field =>
                $"\"{field.Name}\" " + (field.Name.Equals("Id", StringComparison.OrdinalIgnoreCase) && field.Type == "integer"
                    ? "INTEGER PRIMARY KEY"
                    : field.Type switch { "integer" or "boolean" => "INTEGER", "real" => "REAL", _ => "TEXT" }));
            sql.Append($"CREATE TABLE \"{table.Name}\" ({string.Join(", ", fields)});");
        }

        using var connection = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql.ToString();
        command.ExecuteNonQuery();
    }
}
