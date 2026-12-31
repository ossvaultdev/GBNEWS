using System.IO.Compression;
using System.Text;
using GBNews_PRJ1.Tables;
using Microsoft.Data.Sqlite;

namespace DPRM.Tests;

public class TableTests
{
    private const string Users = """
        [{"id":1,"name":"Ann","address":{"city":"Geneva"},"tags":["a","b"]},
         {"id":2,"name":"Bob","address":{"city":"Bern"},"tags":[]}]
        """;

    private static WorkTable Table(string json) => TableExtractor.FromContent(json).First();
    private static string[] Column(WorkTable table, string name) => table.Rows.Select(x => WorkTable.Text(x, name)).ToArray();

    [Fact]
    public void NestedDataBecomesLinkedTables()
    {
        var tables = TableExtractor.FromContent(Users);

        Assert.Equal(["MAIN", "address", "tags"], tables.Select(x => x.Name));
        Assert.Equal(Column(tables[0], "address"), Column(tables[1], TableExtractor.LinkField));
        Assert.Equal(["a", "b"], Column(tables[2], TableExtractor.ValueField));

        var joined = TableFunctions.Join(tables[0], tables[1], "address", TableExtractor.LinkField, keepAll: false);
        Assert.Equal(["Geneva", "Bern"], Column(joined, "city"));
    }

    [Fact]
    public void AnEnvelopeDoesNotHideTheListAndASingleObjectIsATable()
    {
        Assert.Equal(["data"], TableExtractor.FromContent("""{"page":1,"data":[{"x":1},{"x":2}]}""").Select(x => x.Name));
        Assert.Equal(["Ann"], Column(Table("""{"name":"Ann"}"""), "name"));
        Assert.Equal(["2", "4"], Column(Table("[[1,2],[3,4]]"), "FIELD_LIST_1"));
        Assert.Empty(TableExtractor.FromContent("plain text"));
        Assert.Empty(TableExtractor.FromContent("[]"));
    }

    [Fact]
    public void XmlIsRead()
    {
        var table = Assert.Single(TableExtractor.FromContent(
            "<?xml version=\"1.0\"?><list><item id=\"1\"><n>A</n></item><item id=\"2\"><n>B</n></item></list>"));
        Assert.Equal(["1", "2"], Column(table, "id"));
        Assert.Equal(["A", "B"], Column(table, "n"));
        // An external document type is refused, not loaded.
        Assert.Empty(TableExtractor.FromContent("<!DOCTYPE a [<!ENTITY x SYSTEM \"file:///c:/x\">]><a>&x;</a>"));
    }

    [Theory]
    [InlineData("add", "10", "11,12,14")]
    [InlineData("multiply", "2", "2,4,8")]
    [InlineData("cumulative", null, "1,3,7")]
    [InlineData("difference", null, ",1,2")]
    [InlineData("moving-average", "2", "1,1.5,3")]
    public void FieldFunctions(string function, string? operand, string expected)
    {
        var table = Table("""[{"v":1},{"v":"2"},{"v":4}]""");
        TableFunctions.Calculate(table, "v", function, operand, null, "result");
        Assert.Equal(expected.Split(','), Column(table, "result"));
        Assert.Equal(["1", "2", "4"], Column(table, "v"));
    }

    [Fact]
    public void AFailedFunctionLeavesTheTableUnchanged()
    {
        var table = Table("""[{"v":1},{"v":"x"}]""");
        Assert.Throws<TableException>(() => TableFunctions.Calculate(table, "v", "add", "1", null, null));
        Assert.Throws<TableException>(() => TableFunctions.Calculate(table, "v", "divide", "0", null, null));
        Assert.Equal(["1", "x"], Column(table, "v"));
        Assert.Equal(["v"], table.Columns);
    }

    [Fact]
    public void FilterSortGroupAndDelete()
    {
        var table = Table("""[{"c":"b","v":10},{"c":"a","v":9},{"c":"b","v":null},{"c":"b","v":10}]""");
        TableFunctions.Sort(table, "v", descending: true);
        Assert.Equal(["10", "10", "9", ""], Column(table, "v"));
        Assert.Equal(1, TableFunctions.RemoveDuplicates(table));

        var sum = TableFunctions.Aggregate(table, "c", "sum", "v");
        Assert.Equal(["10", "9"], Column(sum, "sum_v"));

        TableFunctions.Filter(table, "v", "greater", "9.5");
        Assert.Single(table.Rows);
        TableFunctions.DeleteRows(table, [0, 7]);
        Assert.Empty(table.Rows);
        Assert.Throws<TableException>(() => TableFunctions.DeleteFields(table, ["c", "v"]));
        Assert.Throws<TableException>(() => TableFunctions.RenameField(table, "c", "V"));
        TableFunctions.RenameField(table, "c", "code");

        // A table without rows keeps its fields once stored.
        Assert.Equal(["code", "v"], WorkTable.FromStorage("t", table.ToStorage()).Columns);
    }

    [Fact]
    public void TheDatasetsOfTheEarlierVersionsAreRead() =>
        Assert.Equal(["1", "2"], Column(WorkTable.FromStorage("old", """[{"a":1},{"a":2}]"""), "a"));

    [Fact]
    public void Exports()
    {
        var tables = TableExtractor.FromContent(Users);
        tables[1].Name = "main"; // the same name for SQLite and for the files of Windows

        using var zip = new ZipArchive(new MemoryStream(TableExporter.Export(tables, "csv", "X")!.Content));
        Assert.Equal(["MAIN.csv", "main_2.csv", "tags.csv"], zip.Entries.Select(x => x.Name));
        Assert.Contains("\"a,\"\"b\"", Encoding.UTF8.GetString(
            TableExporter.Export([Table("""[{"v":"a,\"b"}]""")], "csv", "X")!.Content));
        Assert.Contains("<city>Geneva</city>", Encoding.UTF8.GetString(TableExporter.Export(tables, "xml", "X")!.Content));
        Assert.Null(TableExporter.Export(tables, "exe", "X"));

        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllBytes(path, TableExporter.Export(tables, "database", "X")!.Content);
            using var connection = new SqliteConnection($"Data Source={path};Pooling=False");
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT m.name || a.city FROM MAIN m JOIN main_2 a ON a.KEY_LINK_ID = m.address WHERE m.id = 2";
            Assert.Equal("BobBern", command.ExecuteScalar());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
