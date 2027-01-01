using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GBNews_PRJ1.Ai;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OmniAI.Core.Creation;

namespace DPRM.Tests;

/// <summary>The models on the tables: real training and real ONNX, with a pretended Ollama.</summary>
public sealed class AiTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("dprm-ai-").FullName;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly PretendedOllama _ollama = new();

    public AiTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Development")
            .UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={Path.Combine(_folder, "test.db")};Pooling=False")
            .UseSetting("Ai:Folder", Path.Combine(_folder, "ai"))
            .ConfigureTestServices(services => services.AddHttpClient(AiWorkshop.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => _ollama)));
        _client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        AiWorkshop.DeleteFolder(_folder);
    }

    private sealed class PretendedOllama : HttpMessageHandler
    {
        public List<string> Questions { get; } = [];
        public string? Key { get; private set; }
        public bool IsStopped { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            if (IsStopped) throw new HttpRequestException(HttpRequestError.ConnectionError, "refused");
            Key = request.Headers.Authorization?.Parameter ?? Key;
            switch (request.RequestUri!.AbsolutePath)
            {
                case "/api/version": return Json("""{"version":"1"}""");
                case "/api/tags": return Json("""{"models":[{"name":"small:1b","size":1,"modified_at":null},{"name":"nomic-embed-text","size":1,"modified_at":null}]}""");
                case "/v1/models": return Json("""{"data":[{"id":"online-one"}]}""");
            }
            var body = JsonElement.Parse(await request.Content!.ReadAsStringAsync(token));
            var messages = body.GetProperty("messages").EnumerateArray().Select(x => x.GetProperty("content").GetString()!).ToArray();
            lock (Questions) Questions.Add(messages[^1]);
            var answer = messages[^1].Contains("WAIT") ? "slow" : messages[0].Contains("JSON") ? "Here it is: {\"COUNTRY\":\"Italy\",\"PEOPLE\":2800000}" : "<think>hm</think>\"Answer for " + messages[^1].Split(' ')[^1] + "\"";
            if (answer == "slow") await Task.Delay(Timeout.Infinite, token);
            return Json(request.RequestUri.AbsolutePath == "/api/chat"
                ? JsonSerializer.Serialize(new { model = "small:1b", message = new { content = answer }, done = true })
                : JsonSerializer.Serialize(new { model = "online-one", choices = new[] { new { message = new { content = answer } } } }));
        }

        private static HttpResponseMessage Json(string text) => new(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8, "application/json") };
    }

    private ApplicationDbContext Db() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();

    private async Task<string> PostAsync(string page, string handler, (string Name, string Value)[] values, params (string Name, string Content)[] files)
    {
        var token = Regex.Match(await _client.GetStringAsync(page), "__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)").Groups[1].Value;
        using var form = new MultipartFormDataContent { { new StringContent(token), "__RequestVerificationToken" } };
        foreach (var (name, value) in values) form.Add(new StringContent(value), name);
        foreach (var (name, content) in files) form.Add(new ByteArrayContent(Encoding.Latin1.GetBytes(content)), "files", name);
        using var response = await _client.PostAsync($"{page}{(page.Contains('?') ? '&' : '?')}handler={handler}", form);
        var answer = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{handler}: {response.StatusCode}\n{answer}");
        return WebUtility.HtmlDecode(answer);
    }

    private async Task<int> SignInAsync()
    {
        await PostAsync("/Legal", "Accept", []);
        await PostAsync("/", "TestLogin", []);
        return (await Db().DprmWorkspaces.SingleAsync()).Id;
    }

    private async Task<string> FinishAsync(string page)
    {
        for (var attempt = 0; attempt < 600; attempt++)
        {
            var html = WebUtility.HtmlDecode(await _client.GetStringAsync(page));
            if (!html.Contains("ai-job running")) return html;
            await Task.Delay(100);
        }
        throw new TimeoutException();
    }

    private async Task<(DprmTransformationDataSet Set, WorkTable Table)> TableAsync(string name)
    {
        var set = await Db().DprmTransformationDataSets.SingleAsync(x => x.Name == name);
        return (set, WorkTable.FromStorage(set.Name, set.Content));
    }

    private async Task<string> ApplyAsync(string page, string table, params (string, string)[] values)
    {
        var (set, _) = await TableAsync(table);
        await PostAsync(page, "ApplyModel", [("table", $"{set.Id}"), ("version", $"{set.CreatedAt.Ticks}"), ("rows", "0"), .. values]);
        return await FinishAsync(page);
    }

    [Fact]
    public async Task AFileBecomesATableAModelAndANewField()
    {
        var id = await SignInAsync();
        var (datasets, models, tables) = ($"/Workspace/Datasets?workspaceId={id}", $"/Workspace/Models?workspaceId={id}", $"/Workspace/Transformation?workspaceId={id}");
        var csv = "surface;town;code;price\n" + string.Concat(Enumerable.Range(0, 120).Select(i => $"{20 + i};{(i % 2 == 0 ? "Bern" : "Basel")};00{i};{(20 + i) * 10 + (i % 2 == 0 ? 100 : 0)}\n"));
        var html = await PostAsync(datasets, "Import", [("texts", "file"), ("size", "800"), ("overlap", "100"), ("unique", "true")],
            ("houses.csv", csv), ("people.jsonl", "{\"name\":\"Ann\"}\n{\"name\":\"Ann\"}\n"));
        Assert.Contains("Imported: 2 table(s), 121 rows. Duplicate rows removed: 1.", html);
        Assert.Contains("from 20 to 139", html);
        var (houses, table) = await TableAsync("houses");
        Assert.Equal(JsonValueKind.Number, table.Rows[0]["price"].ValueKind);
        // A code keeps its zeros.
        Assert.Equal("005", WorkTable.Text(table.Rows[5], "code"));

        await PostAsync(models, "Train", [("table", $"{houses.Id}"), ("kind", "numbers"), ("name", "Price"), ("label", "price"), ("effort", "1")]);
        Assert.Contains("Price is ready.", await FinishAsync(models));
        Assert.StartsWith("{", await _client.GetStringAsync($"{models}&handler=File&name=Price&format=model"));
        var onnx = await _client.GetByteArrayAsync($"{models}&handler=File&name=Price&format=onnx");
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"{models}&handler=File&name=..%2F..%2Ftest&format=model")).StatusCode);

        // A trial changes nothing; the real calculation adds the field.
        html = await ApplyAsync(tables, "houses", ("models", "own:Price"), ("modelFields", "surface"), ("trial", "true"));
        Assert.Contains("→ Price", html);
        Assert.False((await TableAsync("houses")).Table.HasColumn("Price"));
        await ApplyAsync(tables, "houses", ("models", "own:Price"), ("newField", "GUESS"));
        table = (await TableAsync("houses")).Table;
        Assert.All(table.Rows, row => Assert.InRange(row["GUESS"].GetDouble(), row["price"].GetDouble() - 120, row["price"].GetDouble() + 120));
        Assert.True((await Db().DprmWorkspaces.SingleAsync()).TablesModified);

        // The same model as an ONNX file, added from the computer, gives the same numbers.
        html = await PostAsync(models, "Upload", [("name", "PriceOnnx")], ("price.onnx", Encoding.Latin1.GetString(onnx)));
        Assert.Contains("Model added: PriceOnnx.", html);
        await ApplyAsync(tables, "houses", ("models", "own:PriceOnnx"), ("modelFields", "surface"), ("modelFields", "town"), ("modelFields", "code"));
        table = (await TableAsync("houses")).Table;
        Assert.All(table.Rows, row => Assert.Equal(row["GUESS"].GetDouble(), row["PriceOnnx"].GetDouble(), 0.01));

        await PostAsync(models, "Delete", [("name", "Price")]);
        Assert.DoesNotContain("value=\"own:Price\"", await _client.GetStringAsync(tables));
    }

    [Fact]
    public async Task LanguageModelsAddOneOrSeveralFieldsAndVote()
    {
        var id = await SignInAsync();
        var (datasets, models, tables) = ($"/Workspace/Datasets?workspaceId={id}", $"/Workspace/Models?workspaceId={id}", $"/Workspace/Transformation?workspaceId={id}");
        await PostAsync(datasets, "Import", [("texts", "lines"), ("size", "800"), ("overlap", "100")], ("towns.txt", "Rome\nMilan\n"));
        await PostAsync(models, "Server", [("address", "https://ai.test/v1"), ("key", "secret-key")]);
        Assert.DoesNotContain("secret-key", string.Concat(Directory.GetFiles(Path.Combine(_folder, "ai"), "*", SearchOption.AllDirectories).Select(File.ReadAllText)));
        var engines = JsonElement.Parse(await _client.GetStringAsync($"{models}&handler=Engines"));
        Assert.Equal("""["small:1b"]""", engines.GetProperty("ollamaModels").GetRawText());
        Assert.Equal("secret-key", _ollama.Key);

        await ApplyAsync(tables, "towns", ("models", "ollama:small:1b"), ("models", "server:online-one"), ("modelFields", "TEXT"), ("instruction", "Country of {text}"), ("newField", "LAND"), ("vote", "true"));
        var table = (await TableAsync("towns")).Table;
        Assert.Equal(["FILE", "TEXT", "LAND_small:1b", "LAND_online-one", "LAND_VOTE"], table.Columns);
        Assert.Equal("Answer for Rome", WorkTable.Text(table.Rows[0], "LAND_VOTE"));
        Assert.Contains("Country of Milan", _ollama.Questions);

        await ApplyAsync(tables, "towns", ("models", "ollama:small:1b"), ("modelFields", "TEXT"), ("instruction", "Describe"), ("newField", "COUNTRY, PEOPLE"));
        table = (await TableAsync("towns")).Table;
        Assert.Equal("Italy", WorkTable.Text(table.Rows[1], "COUNTRY"));
        Assert.Equal(2800000, table.Rows[1]["PEOPLE"].GetDouble());

        // A specialist keeps its role and its examples.
        var (set, _) = await TableAsync("towns");
        await PostAsync(models, "Specialist", [("name", "Guide"), ("engine", "small:1b"), ("role", "You know the towns."), ("examples", "2"), ("table", $"{set.Id}"), ("text", "TEXT"), ("label", "COUNTRY")]);
        await ApplyAsync(tables, "towns", ("models", "own:Guide"), ("modelFields", "TEXT"), ("replace", "true"));
        Assert.Equal("Answer for Milan", WorkTable.Text((await TableAsync("towns")).Table.Rows[1], "TEXT"));

        // A stopped work changes nothing, and a stopped server is explained.
        (set, _) = await TableAsync("towns");
        await PostAsync(tables, "ApplyModel", [("table", $"{set.Id}"), ("version", $"{set.CreatedAt.Ticks}"), ("rows", "0"), ("models", "ollama:small:1b"), ("instruction", "WAIT")]);
        Assert.Contains("already working", await PostAsync(tables, "ApplyModel", [("table", $"{set.Id}"), ("version", $"{set.CreatedAt.Ticks}"), ("rows", "0"), ("models", "ollama:small:1b"), ("instruction", "WAIT")]));
        await PostAsync(models, "Stop", [("from", "/Workspace/Transformation")]);
        Assert.Contains("Stopped: nothing was changed.", await FinishAsync(tables));
        Assert.Equal(set.Content, (await TableAsync("towns")).Set.Content);
        _ollama.IsStopped = true;
        Assert.Contains("The AI server does not answer", await ApplyAsync(tables, "towns", ("models", "ollama:small:1b"), ("instruction", "Again")));
    }

    [Fact]
    public async Task EachUserHasTheirOwnModels()
    {
        var id = await SignInAsync();
        var csv = "text,label\n" + string.Concat(Enumerable.Range(0, 40).Select(i => i % 2 == 0 ? $"great good nice day {i},good\n" : $"bad awful sad night {i},bad\n"));
        await PostAsync($"/Workspace/Datasets?workspaceId={id}", "Import", [("texts", "file")], ("opinions.csv", csv));
        var (set, _) = await TableAsync("opinions");
        var models = $"/Workspace/Models?workspaceId={id}";
        await PostAsync(models, "Train", [("table", $"{set.Id}"), ("kind", "sorter"), ("name", "Opinion"), ("text", "text"), ("label", "label"), ("effort", "1")]);
        Assert.Contains("Opinion is ready.", await FinishAsync(models));
        await ApplyAsync($"/Workspace/Transformation?workspaceId={id}", "opinions", ("models", "own:Opinion"), ("modelFields", "text"));
        Assert.All((await TableAsync("opinions")).Table.Rows, row => Assert.Equal(WorkTable.Text(row, "label"), WorkTable.Text(row, "Opinion")));

        using var other = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        Assert.Equal(HttpStatusCode.Redirect, (await other.GetAsync($"{models}&handler=File&name=Opinion&format=model")).StatusCode);
    }

    private static WorkTable Table(params string[] texts)
    {
        var table = new WorkTable { Name = "T" };
        table.AddColumn("A");
        foreach (var text in texts) table.Rows.Add(new() { ["A"] = TableAi.Cell(text) });
        return table;
    }

    [Fact]
    public void ThePreparationsOfATable()
    {
        var table = Table([.. Enumerable.Range(0, 100).Select(x => $"{x}")]);
        TableAi.Split(table, "", 10, 20);
        var counts = table.Rows.CountBy(x => WorkTable.Text(x, "SPLIT")).ToDictionary();
        Assert.Equal((70, 10, 20), (counts["train"], counts["validation"], counts["test"]));
        Assert.Throws<TableException>(() => TableAi.Split(table, "", 50, 50));

        var chunks = TableAi.Chunk(Table(string.Join(' ', Enumerable.Repeat("word", 100))), "A", 100, 20);
        Assert.True(chunks.Rows.Count > 4);
        Assert.All(chunks.Rows, x => Assert.InRange(WorkTable.Text(x, "A").Length, 1, 100));

        var holes = Table("1", "", "3");
        Assert.Equal(1, TableAi.FillEmpty(holes, "A", "average", null));
        Assert.Equal(2, holes.Rows[1]["A"].GetDouble());
    }

    [Theory]
    [InlineData("<think>so\nmuch</think>\n \"Paris\" ", "Paris")]
    [InlineData("```json\n42\n```", "42")]
    [InlineData("« Oui »", "Oui")]
    [InlineData("   ", null)]
    public void TheAnswersAreCleaned(string answer, string? expected) => Assert.Equal(expected, TableAi.Clean(answer));

    [Fact]
    public void TheInstructionTakesTheValuesOfTheRow()
    {
        var row = Table("x{B}").Rows[0];
        Assert.Equal("Do x{B} and {B}", TableAi.Prompt("Do {a} and {B}", row, ["A"], []));
        Assert.Equal("Do\n\nA: x{B}", TableAi.Prompt("Do", row, ["A"], ["A"]));
        Assert.Equal("yes", TableAi.Vote(["no", "Yes ", "yes", null])!.ToLowerInvariant());
    }
}
