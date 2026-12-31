using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using Microsoft.Data.Sqlite;

namespace GBNews_PRJ1.Tables;

/// <summary>Writes one or several tables as JSON, XML, CSV (a ZIP when there are several) or a SQLite database.</summary>
public static class TableExporter
{
    public sealed record ExportFile(byte[] Content, string ContentType, string Name);

    public static ExportFile? Export(IReadOnlyList<WorkTable> tables, string format, string name)
    {
        var file = FileName(name);
        return format.ToLowerInvariant() switch
        {
            "json" => new(ToJson(tables), "application/json", $"{file}.json"),
            "xml" => new(ToXml(tables), "application/xml", $"{file}.xml"),
            "csv" when tables.Count == 1 => new(ToCsv(tables[0]), "text/csv", $"{file}.csv"),
            "csv" => new(ToZip(tables), "application/zip", $"{file}-csv.zip"),
            "database" => new(ToDatabase(tables), "application/vnd.sqlite3", $"{file}.db"),
            _ => null
        };
    }

    public static string FileName(string name) =>
        string.Concat(name.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '-'));

    private static byte[] ToJson(IReadOnlyList<WorkTable> tables)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        return tables.Count == 1
            ? JsonSerializer.SerializeToUtf8Bytes(tables[0].OrderedRows(), options)
            : JsonSerializer.SerializeToUtf8Bytes(
                UniqueNames(tables.Select(x => x.Name)).Zip(tables).ToDictionary(x => x.First, x => x.Second.OrderedRows()), options);
    }

    private static byte[] ToXml(IReadOnlyList<WorkTable> tables)
    {
        using var output = new MemoryStream();
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = true,
            NewLineHandling = NewLineHandling.Entitize
        };
        using (var writer = XmlWriter.Create(output, settings))
        {
            writer.WriteStartElement("dataset");
            foreach (var table in tables)
            {
                writer.WriteStartElement("table");
                writer.WriteAttributeString("name", CleanXml(table.Name));
                foreach (var row in table.Rows)
                {
                    writer.WriteStartElement("row");
                    foreach (var column in table.Columns)
                    {
                        writer.WriteStartElement(column.Length == 0 ? "_" : XmlConvert.EncodeLocalName(column));
                        writer.WriteString(CleanXml(WorkTable.Text(row, column)));
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteEndElement();
        }
        return output.ToArray();
    }

    // XML 1.0 cannot represent most control characters, even escaped.
    private static string CleanXml(string value)
    {
        var cleaned = new StringBuilder(value.Length);
        for (var index = 0; index < value.Length; index++)
        {
            if (index + 1 < value.Length && char.IsSurrogatePair(value[index], value[index + 1]))
            {
                cleaned.Append(value, index++, 2);
            }
            else if (XmlConvert.IsXmlChar(value[index]))
            {
                cleaned.Append(value[index]);
            }
        }
        return cleaned.ToString();
    }

    private static byte[] ToCsv(WorkTable table)
    {
        var csv = new StringBuilder("\uFEFF");
        csv.AppendJoin(',', table.Columns.Select(EscapeCsv)).Append("\r\n");
        foreach (var row in table.Rows)
        {
            csv.AppendJoin(',', table.Columns.Select(column => EscapeCsv(WorkTable.Text(row, column)))).Append("\r\n");
        }
        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    private static string EscapeCsv(string value) =>
        value.AsSpan().IndexOfAny(",\"\r\n") >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;

    private static byte[] ToZip(IReadOnlyList<WorkTable> tables)
    {
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, table) in UniqueNames(tables.Select(x => FileName(x.Name))).Zip(tables))
            {
                using var entry = zip.CreateEntry($"{name}.csv").Open();
                entry.Write(ToCsv(table));
            }
        }
        return output.ToArray();
    }

    private static byte[] ToDatabase(IReadOnlyList<WorkTable> tables)
    {
        var path = Path.Combine(Path.GetTempPath(), $"dprm-{Guid.NewGuid():N}.db");
        try
        {
            using (var connection = new SqliteConnection($"Data Source={path};Pooling=False"))
            {
                connection.Open();
                using var transaction = connection.BeginTransaction();
                // SQLite reserves the names that begin with sqlite_.
                var names = UniqueNames(tables.Select(x =>
                    x.Name.StartsWith("sqlite_", StringComparison.OrdinalIgnoreCase) ? "_" + x.Name : x.Name));
                foreach (var (name, table) in names.Zip(tables)) WriteTable(connection, transaction, name, table);
                transaction.Commit();
            }
            return File.ReadAllBytes(path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void WriteTable(SqliteConnection connection, SqliteTransaction transaction, string name, WorkTable table)
    {
        // SQLite ignores the case of the field names; JSON does not.
        var columns = UniqueNames(table.Columns);
        using (var create = connection.CreateCommand())
        {
            create.Transaction = transaction;
            create.CommandText = $"CREATE TABLE {Quote(name)} ({string.Join(", ", columns.Select(Quote))});";
            create.ExecuteNonQuery();
        }

        using var insert = connection.CreateCommand();
        insert.Transaction = transaction;
        insert.CommandText = $"INSERT INTO {Quote(name)} VALUES ({string.Join(", ", columns.Select((_, i) => "$p" + i))});";
        var parameters = columns.Select((_, i) => insert.Parameters.Add(new SqliteParameter { ParameterName = "$p" + i })).ToList();
        foreach (var row in table.Rows)
        {
            for (var index = 0; index < parameters.Count; index++)
            {
                parameters[index].Value = Value(row.GetValueOrDefault(table.Columns[index], WorkTable.Null));
            }
            insert.ExecuteNonQuery();
        }
    }

    private static object Value(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Null or JsonValueKind.Undefined => DBNull.Value,
        JsonValueKind.True => 1L,
        JsonValueKind.False => 0L,
        JsonValueKind.Number => value.TryGetInt64(out var integer) ? integer : value.GetDouble(),
        _ => value.ToString()
    };

    private static string Quote(string name) => $"\"{name.Replace("\0", "").Replace("\"", "\"\"")}\"";

    private static List<string> UniqueNames(IEnumerable<string> names)
    {
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();
        foreach (var original in names)
        {
            var name = original.Length == 0 ? "_" : original;
            for (var n = 2; !used.Add(name); n++) name = $"{original}_{n}";
            result.Add(name);
        }
        return result;
    }
}
