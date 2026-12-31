using System.Globalization;
using System.Text.Json;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Tables;

/// <summary>An operation that cannot be done, with a message for the user.</summary>
public sealed class TableException(string message) : Exception(message);

/// <summary>The functions of the Transformation page. None of them depends on the web page or the database.</summary>
public static class TableFunctions
{
    public const int RowLimit = 50_000;
    public const int NameLimit = 100;

    public static readonly string[] SeriesFunctions = ["cumulative", "moving-average", "difference"];
    public static readonly string[] ArithmeticFunctions = ["add", "subtract", "multiply", "divide", "round"];
    public static readonly string[] TextFunctions = ["upper", "lower", "trim", "replace", "to-number"];

    public static void RenameField(WorkTable table, string field, string? newName)
    {
        RequireField(table, field);
        table.RenameColumn(field, NewFieldName(table, newName, field));
    }

    public static void DeleteFields(WorkTable table, IEnumerable<string> fields)
    {
        var known = fields.Where(table.HasColumn).Distinct().ToList();
        if (known.Count == table.Columns.Count && known.Count > 0)
        {
            throw new TableException(T("A table must keep at least one field. Delete the whole table instead."));
        }
        foreach (var field in known) table.RemoveColumn(field);
    }

    public static void DeleteRows(WorkTable table, IEnumerable<int> indexes)
    {
        foreach (var index in indexes.Where(x => x >= 0 && x < table.Rows.Count).Distinct().OrderDescending())
        {
            table.Rows.RemoveAt(index);
        }
    }

    /// <summary>Applies a function to each value of a field. Without a new name, the field is replaced.</summary>
    public static void Calculate(WorkTable table, string field, string function, string? operand, string? replacement, string? newField)
    {
        RequireField(table, field);
        var target = string.IsNullOrWhiteSpace(newField) ? field : NewFieldName(table, newField, null);
        var number = 0d;
        if (ArithmeticFunctions.Contains(function) && !TryNumber(operand, out number))
        {
            throw new TableException(T("Enter a valid number."));
        }
        if (function == "divide" && number == 0) throw new TableException(T("Cannot divide by zero."));
        if (function == "round" && number is < 0 or > 15)
        {
            throw new TableException(T("The number of decimals must be between 0 and 15."));
        }
        var window = 0;
        if (function == "moving-average" &&
            (!int.TryParse(operand, NumberStyles.None, CultureInfo.InvariantCulture, out window) || window is < 1 or > 1000))
        {
            throw new TableException(T("The moving average window must be between 1 and 1000 rows."));
        }
        if (function == "replace" && string.IsNullOrEmpty(operand))
        {
            throw new TableException(T("Enter the text to replace."));
        }

        // Everything is computed first: an error leaves the table unchanged.
        var results = new JsonElement[table.Rows.Count];
        var total = 0d;
        double? previous = null;
        var history = new Queue<double>();
        for (var index = 0; index < results.Length; index++)
        {
            var text = WorkTable.Text(table.Rows[index], field);
            if (TextFunctions.Contains(function) && function != "to-number")
            {
                results[index] = JsonSerializer.SerializeToElement(function switch
                {
                    "upper" => text.ToUpperInvariant(),
                    "lower" => text.ToLowerInvariant(),
                    "trim" => text.Trim(),
                    _ => text.Replace(operand!, replacement ?? string.Empty, StringComparison.OrdinalIgnoreCase)
                });
                continue;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                results[index] = WorkTable.Null;
                continue;
            }
            if (!TryNumber(text, out var value))
            {
                throw new TableException(F("Field '{0}' contains a value that is not a number: {1}", field, Shorten(text)));
            }

            double? result;
            switch (function)
            {
                case "add": result = value + number; break;
                case "subtract": result = value - number; break;
                case "multiply": result = value * number; break;
                case "divide": result = value / number; break;
                case "round": result = Math.Round(value, (int)number, MidpointRounding.AwayFromZero); break;
                case "to-number": result = value; break;
                case "cumulative": result = total += value; break;
                case "difference": result = value - previous; break;
                case "moving-average":
                    history.Enqueue(value);
                    if (history.Count > window) history.Dequeue();
                    result = history.Average();
                    break;
                default: throw new TableException(T("Choose a function in the list."));
            }
            previous = value;
            results[index] = Number(result);
        }

        table.AddColumn(target);
        for (var index = 0; index < results.Length; index++) table.Rows[index][target] = results[index];
    }

    public static void Filter(WorkTable table, string field, string condition, string? value)
    {
        RequireField(table, field);
        var text = value ?? string.Empty;
        var number = 0d;
        if (condition is "greater" or "less" && !TryNumber(text, out number))
        {
            throw new TableException(T("Enter a valid number."));
        }
        Func<string, bool> keep = condition switch
        {
            "contains" => cell => cell.Contains(text, StringComparison.OrdinalIgnoreCase),
            "not-contains" => cell => !cell.Contains(text, StringComparison.OrdinalIgnoreCase),
            "equals" => cell => string.Equals(cell, text, StringComparison.OrdinalIgnoreCase),
            "not-empty" => cell => !string.IsNullOrWhiteSpace(cell),
            "greater" => cell => TryNumber(cell, out var x) && x > number,
            "less" => cell => TryNumber(cell, out var x) && x < number,
            _ => throw new TableException(T("Choose a function in the list."))
        };
        table.Rows.RemoveAll(row => !keep(WorkTable.Text(row, field)));
    }

    public static void Sort(WorkTable table, string field, bool descending)
    {
        RequireField(table, field);
        // The empty values stay at the end in both directions.
        var filled = table.Rows.Where(row => WorkTable.Text(row, field).Length > 0).ToList();
        var empty = table.Rows.Where(row => WorkTable.Text(row, field).Length == 0).ToList();
        IEnumerable<Dictionary<string, JsonElement>> ordered;
        if (filled.All(row => TryNumber(WorkTable.Text(row, field), out _)))
        {
            double Key(Dictionary<string, JsonElement> row) => TryNumber(WorkTable.Text(row, field), out var x) ? x : 0;
            ordered = descending ? filled.OrderByDescending(Key) : filled.OrderBy(Key);
        }
        else
        {
            string Key(Dictionary<string, JsonElement> row) => WorkTable.Text(row, field);
            ordered = descending
                ? filled.OrderByDescending(Key, StringComparer.OrdinalIgnoreCase)
                : filled.OrderBy(Key, StringComparer.OrdinalIgnoreCase);
        }
        var rows = ordered.Concat(empty).ToList();
        table.Rows.Clear();
        table.Rows.AddRange(rows);
    }

    public static int RemoveDuplicates(WorkTable table)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        return table.Rows.RemoveAll(row => !seen.Add(
            JsonSerializer.Serialize(table.Columns.Select(column => WorkTable.Text(row, column)))));
    }

    public static WorkTable Aggregate(WorkTable table, string field, string function, string? valueField)
    {
        RequireField(table, field);
        if (function is not ("count" or "sum" or "average" or "min" or "max"))
        {
            throw new TableException(T("Choose a function in the list."));
        }
        if (function != "count") RequireField(table, valueField);

        var output = new WorkTable { Name = table.Name };
        var resultField = function == "count" ? "count" : $"{function}_{valueField}";
        if (resultField == field) resultField += "_value";
        output.AddColumn(field);
        output.AddColumn(resultField);
        foreach (var group in table.Rows.GroupBy(row => WorkTable.Text(row, field), StringComparer.Ordinal))
        {
            double? result = group.Count();
            if (function != "count")
            {
                var values = new List<double>();
                foreach (var text in group.Select(row => WorkTable.Text(row, valueField!)).Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    if (!TryNumber(text, out var value))
                    {
                        throw new TableException(F("Field '{0}' contains a value that is not a number: {1}", valueField, Shorten(text)));
                    }
                    values.Add(value);
                }
                result = values.Count == 0 ? null : function switch
                {
                    "sum" => values.Sum(),
                    "average" => values.Average(),
                    "min" => values.Min(),
                    _ => values.Max()
                };
            }
            output.Rows.Add(new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                [field] = JsonSerializer.SerializeToElement(group.Key),
                [resultField] = Number(result)
            });
        }
        return output;
    }

    /// <summary>Crosses two tables. The fields of the second table that exist in the first get its name in front.</summary>
    public static WorkTable Join(WorkTable left, WorkTable right, string leftField, string rightField, bool keepAll)
    {
        RequireField(left, leftField);
        RequireField(right, rightField);
        var output = new WorkTable { Name = $"{left.Name} + {right.Name}" };
        foreach (var column in left.Columns) output.AddColumn(column);
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var column in right.Columns)
        {
            var name = column;
            for (var n = 1; output.HasColumn(name); n++) name = n == 1 ? $"{right.Name}.{column}" : $"{right.Name}.{column}_{n}";
            names[column] = name;
            output.AddColumn(name);
        }

        var lookup = right.Rows
            .Where(row => WorkTable.Text(row, rightField).Length > 0)
            .ToLookup(row => WorkTable.Text(row, rightField), StringComparer.OrdinalIgnoreCase);
        foreach (var leftRow in left.Rows)
        {
            var key = WorkTable.Text(leftRow, leftField);
            var found = false;
            foreach (var rightRow in key.Length == 0 ? [] : lookup[key])
            {
                found = true;
                var row = new Dictionary<string, JsonElement>(leftRow, StringComparer.Ordinal);
                foreach (var (column, value) in rightRow) row[names[column]] = value;
                Add(row);
            }
            if (!found && keepAll) Add(new Dictionary<string, JsonElement>(leftRow, StringComparer.Ordinal));
        }
        return output;

        void Add(Dictionary<string, JsonElement> row)
        {
            if (output.Rows.Count >= RowLimit)
            {
                throw new TableException(F("The result exceeds the limit of {0} rows.", RowLimit));
            }
            output.Rows.Add(row);
        }
    }

    public static bool TryNumber(string? text, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);

    private static JsonElement Number(double? value)
    {
        if (value is null) return WorkTable.Null;
        if (!double.IsFinite(value.Value)) throw new TableException(T("The calculation gives a number that is too large."));
        return JsonSerializer.SerializeToElement(value.Value);
    }

    private static void RequireField(WorkTable table, string? field)
    {
        if (!table.HasColumn(field)) throw new TableException(T("Choose a field of the table."));
    }

    private static string NewFieldName(WorkTable table, string? name, string? current)
    {
        name = name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > NameLimit)
        {
            throw new TableException(F("Enter a name of 1 to {0} characters.", NameLimit));
        }
        if (table.Columns.Any(x => x != current && string.Equals(x, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new TableException(F("The field '{0}' already exists in this table.", name));
        }
        return name;
    }

    private static string Shorten(string text) => text.Length > 40 ? text[..40] + "…" : text;
}
