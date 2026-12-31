using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

namespace GBNews_PRJ1.Tables;

/// <summary>
/// Splits an API response into tables. A nested object or list becomes a table of its own: the parent
/// cell holds a link such as "address_3", found again in the KEY_LINK_ID field of the child table.
/// </summary>
public sealed class TableExtractor
{
    public const string LinkField = "KEY_LINK_ID";
    public const string MainTable = "MAIN";
    public const string ValueField = "VALUE";
    public const string ListField = "FIELD_LIST_";

    private readonly List<WorkTable> _tables = [];
    private readonly Dictionary<string, WorkTable> _byPath = new(StringComparer.Ordinal);
    private readonly HashSet<string> _listPaths = new(StringComparer.Ordinal);
    private int _linkCounter;

    /// <summary>Reads a JSON or XML response. Returns no table when the text is neither.</summary>
    public static List<WorkTable> FromContent(string content)
    {
        JsonElement root;
        try
        {
            root = JsonElement.Parse(content);
        }
        catch (JsonException)
        {
            if (XmlToJson(content) is not { } json) return [];
            root = JsonSerializer.SerializeToElement(json);
        }

        var extractor = new TableExtractor();
        extractor.Read(root, string.Empty, null);
        return extractor.Result();
    }

    private List<WorkTable> Result()
    {
        // One-row envelopes such as {"page":1,"data":[...]} would hide the real tables.
        var hasList = _listPaths.Any(path => _byPath[path].Rows.Count > 0);
        var tables = _byPath
            .Where(x => x.Value.Columns.Any(column => column != LinkField))
            .Where(x => !hasList || _listPaths.Contains(x.Key) || x.Value.Rows.Count > 1)
            .Select(x => x.Value)
            .ToHashSet();
        return _tables.Where(tables.Contains).ToList();
    }

    private WorkTable Table(string path)
    {
        if (!_byPath.TryGetValue(path, out var table))
        {
            table = new WorkTable { Name = path.Length == 0 ? MainTable : path };
            _byPath.Add(path, table);
            _tables.Add(table);
        }
        return table;
    }

    private void Read(JsonElement element, string path, string? link)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            AddObject(element, path, link);
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            var table = Table(path);
            _listPaths.Add(path);
            foreach (var item in element.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object)
                {
                    AddObject(item, path, link);
                }
                else if (item.ValueKind == JsonValueKind.Array)
                {
                    if (item.EnumerateArray().Any(IsNested)) Read(item, path, link);
                    else AddList(table, item, link);
                }
                else
                {
                    var row = NewRow(table);
                    Set(table, row, ValueField, item);
                    SetLink(table, row, link);
                }
            }
        }
        else if (path.Length == 0)
        {
            var table = Table(path);
            Set(table, NewRow(table), ValueField, element);
        }
    }

    private void AddObject(JsonElement item, string path, string? link)
    {
        var table = Table(path);
        var row = NewRow(table);
        foreach (var property in item.EnumerateObject())
        {
            if (!IsNested(property.Value))
            {
                Set(table, row, property.Name, property.Value);
                continue;
            }

            var childLink = $"{property.Name}_{++_linkCounter}";
            Set(table, row, property.Name, JsonSerializer.SerializeToElement(childLink));
            Read(property.Value, path.Length == 0 ? property.Name : $"{path}.{property.Name}", childLink);
        }
        SetLink(table, row, link);
    }

    // A list of plain values inside a list is a row: [[time, price], [time, price]].
    private static void AddList(WorkTable table, JsonElement item, string? link)
    {
        var row = NewRow(table);
        var index = 0;
        foreach (var value in item.EnumerateArray()) Set(table, row, ListField + index++, value);
        SetLink(table, row, link);
    }

    private static bool IsNested(JsonElement value) =>
        value.ValueKind is JsonValueKind.Object or JsonValueKind.Array;

    private static Dictionary<string, JsonElement> NewRow(WorkTable table)
    {
        var row = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        table.Rows.Add(row);
        return row;
    }

    private static void Set(WorkTable table, Dictionary<string, JsonElement> row, string column, JsonElement value)
    {
        table.AddColumn(column);
        row[column] = value;
    }

    private static void SetLink(WorkTable table, Dictionary<string, JsonElement> row, string? link)
    {
        if (link is not null) Set(table, row, LinkField, JsonSerializer.SerializeToElement(link));
    }

    private static JsonNode? XmlToJson(string content)
    {
        if (!content.AsSpan().TrimStart("\uFEFF \t\r\n").StartsWith("<")) return null;
        try
        {
            using var reader = XmlReader.Create(new StringReader(content),
                new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var root = XDocument.Load(reader).Root!;
            return Convert(root, 0) as JsonObject ?? new JsonObject { [root.Name.LocalName] = root.Value };
        }
        catch (XmlException)
        {
            return null;
        }
    }

    private static JsonNode? Convert(XElement element, int depth)
    {
        if (depth > 50) return element.Value;
        var attributes = element.Attributes().Where(x => !x.IsNamespaceDeclaration).ToList();
        if (!element.HasElements && attributes.Count == 0) return element.Value;

        var result = new JsonObject();
        foreach (var attribute in attributes) result[attribute.Name.LocalName] = attribute.Value;
        foreach (var group in element.Elements().GroupBy(x => x.Name.LocalName))
        {
            var items = group.Select(x => Convert(x, depth + 1)).ToArray();
            result[group.Key] = items.Length == 1 ? items[0] : new JsonArray(items);
        }
        if (!element.HasElements && element.Value.Length > 0) result["text"] = element.Value;
        return result;
    }
}
