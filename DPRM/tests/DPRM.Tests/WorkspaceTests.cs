using System.Net;
using System.Text.RegularExpressions;
using GBNews_PRJ1.Data;
using GBNews_PRJ1.Pages.Workspace;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DPRM.Tests;

/// <summary>The whole way of a user, on a temporary database and with a pretended web API.</summary>
public sealed class WorkspaceTests : IDisposable
{
    private readonly string _database = Path.Combine(Path.GetTempPath(), $"dprm-test-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public WorkspaceTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Development")
            .UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_database};Pooling=False")
            .ConfigureTestServices(services => services
                .AddHttpClient(AcquisitionModel.HttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => new PretendedApi())));
        _client = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();
        File.Delete(_database);
    }

    private sealed class PretendedApi : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            request.RequestUri!.AbsolutePath switch
            {
                "/broken" => throw new HttpRequestException("no network"),
                "/people" => Json("""[{"id":1,"name":"Ann","address":{"city":"Geneva"}},{"id":2,"name":"Bob","address":{"city":"Bern"}}]"""),
                _ => Json("""[{"id":7,"price":10.5},{"id":8,"price":2}]""")
            };

        private static Task<HttpResponseMessage> Json(string text) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(text) });
    }

    private ApplicationDbContext Db() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();

    private async Task<string> PostAsync(string page, string handler, params (string, string)[] values)
    {
        var html = await _client.GetStringAsync(page);
        var token = Regex.Match(html, "__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)").Groups[1].Value;
        var form = values.Append(("__RequestVerificationToken", token)).Select(x => KeyValuePair.Create(x.Item1, x.Item2));
        var address = page + (page.Contains('?') ? "&" : "?") + "handler=" + handler;
        using var response = await _client.PostAsync(address, new FormUrlEncodedContent(form));
        var answer = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{address}: {response.StatusCode}\n{answer}");
        return answer;
    }

    private async Task<int> SignInAsync()
    {
        await PostAsync("/Legal", "Accept");
        await PostAsync("/", "TestLogin");
        return (await Db().DprmWorkspaces.SingleAsync()).Id;
    }

    private Task<string> AddRequestAsync(int id, string name, string path) => PostAsync(
        $"/Workspace/Acquisition?workspaceId={id}", "Save",
        ("Input.Name", name), ("Input.Url", "https://api.test" + path), ("Input.Method", "GET"));

    [Fact]
    public async Task FromTheRequestToTheExport()
    {
        var id = await SignInAsync();
        var shell = await _client.GetStringAsync($"/Workspace/Index?workspaceId={id}&stage=Acquisition");
        Assert.Equal(4, Regex.Count(shell, "<iframe "));

        var acquisition = $"/Workspace/Acquisition?workspaceId={id}";
        await AddRequestAsync(id, "PEOPLE", "/people");
        await AddRequestAsync(id, "PRICES", "/prices");
        var requests = await Db().DprmApiRequests.OrderBy(x => x.Id).ToListAsync();

        // Each execution replaces the last result.
        await PostAsync(acquisition, "Execute", ("id", $"{requests[1].Id}"));
        var html = await PostAsync(acquisition, "Execute", ("id", $"{requests[0].Id}"));
        Assert.Equal("PEOPLE", (await Db().DprmAcquisitionResults.SingleAsync()).RequestName);
        Assert.Equal(2, Regex.Count(html, "role=\"tab\""));

        // Transformation: the same tabs, on a copy.
        var transformation = $"/Workspace/Transformation?workspaceId={id}";
        html = await _client.GetStringAsync(transformation);
        Assert.Equal(2, Regex.Count(html, "role=\"tab\""));
        var tables = await Db().DprmTransformationDataSets.OrderBy(x => x.Id).ToListAsync();
        var main = tables[0];

        await PostAsync(transformation, "TableFunction", ("table", $"{main.Id}"), ("version", $"{main.CreatedAt.Ticks}"),
            ("function", "join-inner"), ("field", "address"), ("otherTable", $"{tables[1].Id}"), ("otherField", "KEY_LINK_ID"), ("name", "TOWNS"));
        var towns = await Db().DprmTransformationDataSets.SingleAsync(x => x.Name == "TOWNS");
        html = await PostAsync(transformation, "Transform", ("table", $"{towns.Id}"), ("version", $"{towns.CreatedAt.Ticks}"),
            ("fields", "KEY_LINK_ID"), ("fields", "address"), ("rows", "0"));
        Assert.Contains("Bern", html);

        // The same form sent twice changes nothing: the positions of the rows are no longer the same.
        await PostAsync(transformation, "Transform", ("table", $"{towns.Id}"), ("version", $"{towns.CreatedAt.Ticks}"), ("rows", "0"));
        Assert.Contains("Bob", (await Db().DprmTransformationDataSets.SingleAsync(x => x.Name == "TOWNS")).Content);

        // Exploitation opens with VALIDATION, and exports the changed table.
        var exploitation = $"/Workspace/Exploitation?workspaceId={id}";
        Assert.DoesNotContain("role=\"tab\"", await _client.GetStringAsync(exploitation));
        html = await PostAsync(transformation, "Validate");
        Assert.Equal(3, Regex.Count(html, "role=\"tab\""));
        var csv = await _client.GetStringAsync($"{exploitation}&handler=Export&format=csv&table={towns.Id}");
        Assert.Equal("id,name,city\r\n2,Bob,Bern\r\n", csv.TrimStart('\uFEFF'));

        // A new acquisition never replaces changed tables alone; RELOAD does.
        await PostAsync(acquisition, "Execute", ("id", $"{requests[1].Id}"));
        await _client.GetStringAsync(transformation);
        Assert.Equal(3, await Db().DprmTransformationDataSets.CountAsync());
        await PostAsync(transformation, "Reload");
        Assert.Contains("10.5", (await Db().DprmTransformationDataSets.SingleAsync()).Content);
        Assert.False((await Db().DprmWorkspaces.SingleAsync()).TransformationCompleted);
    }

    [Fact]
    public async Task ExecuteAllShowsEveryAnswerAndAFailureClearsTheResult()
    {
        var id = await SignInAsync();
        await AddRequestAsync(id, "PEOPLE", "/people");
        await AddRequestAsync(id, "PRICES", "/prices");
        var page = $"/Workspace/Acquisition?workspaceId={id}";
        await PostAsync(page, "ExecuteAll");
        var html = await PostAsync(page, "ExecuteAll");
        Assert.Equal(2, await Db().DprmAcquisitionResults.CountAsync());
        Assert.Equal(3, Regex.Count(html, "role=\"tab\""));

        await AddRequestAsync(id, "BROKEN", "/broken");
        var broken = await Db().DprmApiRequests.SingleAsync(x => x.Name == "BROKEN");
        html = await PostAsync(page, "Execute", ("id", $"{broken.Id}"));
        Assert.Contains("no network", html);
        Assert.Equal(0, await Db().DprmAcquisitionResults.CountAsync());
    }

    [Fact]
    public async Task ThePagesAreInFrenchOrEnglish()
    {
        var id = await SignInAsync();
        await _client.GetAsync("/Language?culture=fr-FR&returnUrl=/");
        foreach (var frame in new[] { "Frames/Header", "Frames/Navigation", "Frames/Footer", "Home", "Acquisition", "Transformation", "Exploitation" })
        {
            Assert.Contains("lang=\"fr\"", await _client.GetStringAsync($"/Workspace/{frame}?workspaceId={id}"));
        }
        Assert.Contains("Nouvel espace", await _client.GetStringAsync("/Workspace/Frames/Navigation"));
        Assert.Contains("Nom&#xA0;: entre 4 et 25 caractères.", await AddRequestAsync(id, "A", "/people"));

        // An address of another site is never followed.
        using var outside = _factory.CreateClient(new() { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
        var response = await outside.GetAsync("/Language?culture=en-GB&returnUrl=https://example.com");
        Assert.Equal("/", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task ADatabaseOfTheEarlierVersionIsCompleted()
    {
        var id = await SignInAsync();
        await Db().Database.ExecuteSqlRawAsync("""
            ALTER TABLE DprmWorkspaces DROP COLUMN TablesAcquiredAt;
            ALTER TABLE DprmWorkspaces DROP COLUMN TablesModified;
            """);
        await DatabaseSchemaInitializer.EnsureDprmTablesAsync(Db());
        await DatabaseSchemaInitializer.EnsureDprmTablesAsync(Db());
        var workspace = await Db().DprmWorkspaces.SingleAsync(x => x.Id == id);
        Assert.Null(workspace.TablesAcquiredAt);
        Assert.False(workspace.TablesModified);
    }
}
