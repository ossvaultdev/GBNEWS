using System.Net;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public class RunPlanTests
{
    [Fact]
    public void Every_framework_can_be_started()
    {
        foreach (var framework in Catalog.Frameworks)
        {
            var plan = RunService.Plan(new SoftProject
            {
                Name = "Sample", Folder = Path.GetTempPath(), Language = framework.Language, Framework = framework.Id, Type = framework.Type
            });
            Assert.NotEqual("", plan.Start.Program);
            Assert.Null(plan.Test);
            var phone = framework.Type == ProjectType.Mobile && framework.Id != "pwa";
            Assert.Equal(framework.Type != ProjectType.Gui && !phone, plan.Address is not null);
        }
    }

    [Theory]
    [InlineData("      Now listening on: http://localhost:5231", "http://localhost:5000", "http://localhost:5231/")]
    [InlineData("INFO: Uvicorn running on http://127.0.0.1:8000 (Press CTRL+C)", "http://127.0.0.1:8000/docs", "http://127.0.0.1:8000/docs")]
    [InlineData("listening on http://0.0.0.0:3000/", "http://localhost:3000", "http://localhost:3000/")]
    [InlineData("Tomcat started on port 8081 (http) with context path '/'", "http://localhost:8080/api/status", "http://localhost:8081/api/status")]
    [InlineData("See http://example.com:80/help", "http://localhost:3000", null)]
    [InlineData("http://localhost:3000", null, null)]
    public void The_address_of_a_server_is_found(string line, string? expected, string? found) => Assert.Equal(found, RunService.FindAddress(line, expected));
}

/// <summary>Tests, finalizes and starts the working examples. Slow: they are built, and their packages are downloaded the first time.</summary>
[Collection("Servers")]
public class ExampleRunTests
{
    private const string CSharpPrograms = "Calculator TaskList UnitConverter TipCalculator", CSharpServers = "NotesSite ContactsApi BooksApi PollSite",
        PythonPrograms = "TextEditor SnakeGame Guestbook", PythonServers = "WeatherStationApi QuizSite InventoryAdmin",
        RustPrograms = "FocusTimer WaterTracker", RustServers = "RecipeBook ParkingApi";

    [Theory]
    [InlineData(CSharpPrograms)]
    [InlineData(CSharpServers)]
    [InlineData(PythonPrograms)]
    [InlineData(PythonServers)]
    public async Task The_tests_of_the_working_examples_pass(string names)
    {
        await TestAsync(names);
    }

    [RustTheory]
    [InlineData(RustPrograms)]
    [InlineData(RustServers)]
    public Task The_tests_of_the_Rust_examples_pass(string names) => TestAsync(names);

    private static async Task TestAsync(string names)
    {
        using var workspace = new TemporaryWorkspace();
        foreach (var name in names.Split(' '))
        {
            // Another name than the example: the code must not depend on it.
            var project = await ImportAsync(workspace, name, "My-" + name);
            if (Computer.Refusal(project.Framework, OperatingSystem.IsWindows(), OperatingSystem.IsMacOS()) is { Length: > 0 } reason)
            {
                Assert.Equal(reason, (await Assert.ThrowsAsync<InvalidOperationException>(() => RunService.TestAsync(project, _ => { }, Limit()))).Message);
                continue;
            }
            var output = new Lines();
            var result = await RunService.TestAsync(project, output.Add, Limit());
            Assert.True(result.Success, $"{name}:\n{output}");
            Assert.DoesNotContain("warning CS", output.ToString());
        }
    }

    [Fact]
    public void No_working_example_is_forgotten() => Assert.Equal(
        PackageService.Examples().Where(e => e.HasCode).Select(e => e.Name).Order(),
        string.Join(' ', CSharpPrograms, CSharpServers, PythonPrograms, PythonServers, RustPrograms, RustServers).Split(' ').Order());

    [Theory]
    [InlineData("Guestbook")]
    [InlineData("WeatherStationApi")]
    [InlineData("QuizSite")]
    [InlineData("InventoryAdmin")]
    [InlineData("PollSite")]
    [InlineData("TipCalculator")]
    public Task A_server_runs_until_it_is_stopped(string name) => RunUntilStoppedAsync(name);

    [RustTheory]
    [InlineData("RecipeBook")]
    [InlineData("ParkingApi")]
    public Task A_Rust_server_runs_until_it_is_stopped(string name) => RunUntilStoppedAsync(name);

    /// <summary>A Rust program becomes an executable, which does not need Rust any more.</summary>
    [RustTheory]
    [InlineData("ParkingApi")]
    public async Task A_Rust_program_is_finalized_and_used(string name)
    {
        using var workspace = new TemporaryWorkspace();
        var apps = new AppService(workspace.Design);
        var project = await ImportAsync(workspace, name, "My-" + name);
        var app = await apps.FinishAsync(project, "1.0", "", _ => { }, Limit());
        Assert.Equal(name.ToLowerInvariant() + (OperatingSystem.IsWindows() ? ".exe" : ""), app.Program);
        Directory.Delete(Path.Combine(project.Folder, "target"), true);
        var running = apps.Launch(project);
        try
        {
            await AnswersAsync(await AddressAsync(running));
        }
        finally
        {
            apps.StopServers();
            await running.Completion;
        }
        apps.Remove(project);
        Assert.False(Directory.Exists(apps.Folder(project)));
    }

    private static async Task RunUntilStoppedAsync(string name)
    {
        using var workspace = new TemporaryWorkspace();
        var project = await ImportAsync(workspace, name, name);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(Limit());
        var (output, ready, plan) = (new Lines(), new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously), RunService.Plan(project));
        var run = RunService.StartAsync(project, plan, line =>
        {
            output.Add(line);
            if (RunService.FindAddress(line, plan.Address) is { } address) ready.TrySetResult(address);
        }, stop.Token);
        Assert.True(await Task.WhenAny(ready.Task, run) == ready.Task, output.ToString());
        await AnswersAsync(await ready.Task);
        await stop.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
        await StoppedAsync(await ready.Task);
    }

    [Fact]
    public async Task A_program_is_finalized_used_and_replaced()
    {
        using var workspace = new TemporaryWorkspace();
        var apps = new AppService(workspace.Design);
        var output = new Lines();
        var notes = await ImportAsync(workspace, "NotesSite", "MyNotes");
        var contacts = await ImportAsync(workspace, "ContactsApi", "ContactsApi");
        Assert.Throws<InvalidOperationException>(() => apps.Launch(notes));
        foreach (var project in new[] { notes, contacts })
        {
            var added = await apps.FinishAsync(project, " 1.0 ", "First", output.Add, Limit());
            Assert.Equal(("1.0", project.Code + (OperatingSystem.IsWindows() ? ".exe" : "")), (added.Version, added.Program));
        }

        // Both expect the port 5000: they run together all the same.
        var (first, second) = (apps.Launch(notes), apps.Launch(contacts));
        try
        {
            await UseAsync();
        }
        finally
        {
            apps.StopServers();
            await Task.WhenAll(first.Completion, second.Completion);
        }

        // The data of the user follows the new version; a test that fails keeps the previous one.
        var data = Path.Combine(apps.Folder(notes), "mine.json");
        File.WriteAllText(data, "mine");
        await apps.FinishAsync(notes, "2.0", "Second", output.Add, Limit());
        Assert.Equal("mine", File.ReadAllText(data));
        Assert.Equal(("2.0", 1), (workspace.Store.App(notes.Id)!.Version, workspace.Store.Apps().Count(a => a.ProjectId == notes.Id)));
        File.WriteAllText(Path.Combine(notes.Folder, "tests/NotesSite.Tests/Broken.cs"), "not C#");
        await Assert.ThrowsAsync<InvalidOperationException>(() => apps.FinishAsync(notes, "3.0", "", output.Add, Limit()));
        Assert.Equal("2.0", workspace.Store.App(notes.Id)!.Version);
        Assert.True(File.Exists(data));

        apps.Remove(notes);
        Assert.False(Directory.Exists(apps.Folder(notes)));
        Assert.Equal(contacts.Id, workspace.Store.Apps().Single().ProjectId);
        Assert.Equal(2, workspace.Store.Projects().Count);

        async Task UseAsync()
        {
            var (one, two) = (await AddressAsync(first), await AddressAsync(second));
            Assert.NotEqual(new Uri(one).Port, new Uri(two).Port);
            await AnswersAsync(one);
            await AnswersAsync(two);
            Assert.Same(first, apps.Launch(notes));
            await Assert.ThrowsAsync<InvalidOperationException>(() => apps.FinishAsync(notes, "2.0", "", output.Add, default));
            Assert.Throws<InvalidOperationException>(() => apps.Remove(notes));
            apps.StopServers();
            Assert.Equal(("", ""), (await first.Completion, await second.Completion));
            await StoppedAsync(one);
            Assert.Null(apps.Running(notes.Id));
            Assert.Equal(1, workspace.Store.App(notes.Id)!.Launches);
        }
    }

    private static async Task<SoftProject> ImportAsync(TemporaryWorkspace workspace, string example, string name) =>
        (await new PackageService(workspace.Design, workspace.Projects).ImportAsync(Path.Combine(PackageTests.ExamplesFolder, example), Path.Combine(workspace.Folder, "projects"), name)).Project;

    private static CancellationToken Limit() => new CancellationTokenSource(TimeSpan.FromMinutes(8)).Token;

    private static async Task<string> AddressAsync(RunningApp app)
    {
        for (var i = 0; i < 120 && app.Address is null && !app.Completion.IsCompleted; i++) await Task.Delay(500);
        return app.Address ?? throw new InvalidOperationException(app.Output + (app.Completion.IsCompleted ? app.Completion.Result : ""));
    }

    private static async Task AnswersAsync(string address)
    {
        using var http = new HttpClient();
        for (var i = 0; ; i++)
        {
            try
            {
                Assert.Equal(HttpStatusCode.OK, (await http.GetAsync(address)).StatusCode);
                return;
            }
            catch (HttpRequestException) when (i < 40)
            {
                await Task.Delay(500);
            }
        }
    }

    /// <summary>Its child programs end too: nothing keeps the port.</summary>
    private static async Task StoppedAsync(string address)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        // A loaded machine can take some time to free the port after the program ends.
        for (var i = 0; i < 60; i++)
        {
            try
            {
                await http.GetAsync(address);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                return;
            }
            await Task.Delay(500);
        }
        Assert.Fail($"{address} still answers.");
    }

    private sealed class Lines
    {
        private readonly List<string> _lines = [];
        public void Add(string line) { lock (_lines) _lines.Add(line); }
        public override string ToString() { lock (_lines) return string.Join('\n', _lines.TakeLast(200)); }
    }
}

/// <summary>Skipped, and shown as such, on a computer without Rust.</summary>
public sealed class RustTheoryAttribute : TheoryAttribute
{
    public RustTheoryAttribute()
    {
        if (ProcessRunner.FindOnPath("cargo", "cargo.exe") is null) Skip = "Rust is not installed.";
    }
}
