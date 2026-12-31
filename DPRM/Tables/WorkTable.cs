using System.Text.Json;

namespace GBNews_PRJ1.Tables;

/// <summary>A table shown in a tab: named columns and rows of JSON values.</summary>
public sealed class WorkTable
{
    public static readonly JsonElement Null = JsonSerializer.SerializeToElement<object?>(null);

    private readonly HashSet<string> _names = new(StringComparer.Ordinal);
    private readonly List<string> _columns = [];

    public required string Name { get; set; }
    public IReadOnlyList<string> Columns => _columns;
    public List<Dictionary<string, JsonElement>> Rows { get; } = [];

    public void AddColumn(string name)
    {
        if (_names.Add(name)) _columns.Add(name);
    }

    public bool HasColumn(string? name) => name is not null && _names.Contains(name);

    public void RemoveColumn(string name)
    {
        if (!_names.Remove(name)) return;
        _columns.Remove(name);
        foreach (var row in Rows) row.Remove(name);
    }

    public void RenameColumn(string name, string newName)
    {
        _names.Remove(name);
        _names.Add(newName);
        _columns[_columns.IndexOf(name)] = newName;
        foreach (var row in Rows)
        {
            if (row.Remove(name, out var value)) row[newName] = value;
        }
    }

    public static string Text(Dictionary<string, JsonElement> row, string column) =>
        row.TryGetValue(column, out var value) ? value.ToString() : string.Empty;

    /// <summary>The storage format keeps the columns, so that a table without rows keeps its fields.</summary>
    public string ToStorage() => JsonSerializer.Serialize(new { columns = _columns, rows = OrderedRows() });

    /// <summary>The rows as a plain JSON array, for the exports.</summary>
    public List<Dictionary<string, JsonElement>> OrderedRows() => Rows
        .Select(row => _columns.ToDictionary(column => column, column => row.GetValueOrDefault(column, Null)))
        .ToList();

    /// <summary>Reads the storage format, or the plain array of rows written by the earlier versions.</summary>
    public static WorkTable FromStorage(string name, string content)
    {
        var table = new WorkTable { Name = name };
        var root = JsonElement.Parse(content);
        var rows = root;
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("rows", out rows) &&
            root.TryGetProperty("columns", out var columns))
        {
            foreach (var column in columns.EnumerateArray()) table.AddColumn(column.GetString() ?? string.Empty);
        }
        if (rows.ValueKind != JsonValueKind.Array) return table;

        foreach (var item in rows.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            var row = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            foreach (var property in item.EnumerateObject())
            {
                table.AddColumn(property.Name);
                row[property.Name] = property.Value;
            }
            table.Rows.Add(row);
        }
        return table;
    }
}
