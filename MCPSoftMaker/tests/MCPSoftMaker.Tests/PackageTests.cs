using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Nodes;
using MCPSoftMaker.Core;
using Microsoft.Data.Sqlite;

namespace MCPSoftMaker.Tests;

/// <summary>Export, import, copy, rename and removal of the projects, and the examples.</summary>
public class PackageTests
{
    public static readonly string ExamplesFolder = PackageService.ExamplesFolder;

    [Fact]
    public async Task An_exported_project_is_imported_whole()
    {
        using var workspace = new TemporaryWorkspace();
        var packages = new PackageService(workspace.Design, workspace.Projects);
        var project = await workspace.CreateAsync("Shop");
        Fill(workspace, project);
        var folder = project.Folder;
        File.WriteAllText(Path.Combine(folder, "src/Shop/Été.cs"), "// été");
        foreach (var secret in new[] { ".env", "server.pem", "secrets.json" }) File.WriteAllText(Path.Combine(folder, secret), "secret");
        File.WriteAllText(Path.Combine(folder, ".env.example"), "KEY=");
        Directory.CreateDirectory(Path.Combine(folder, "bin"));
        File.WriteAllText(Path.Combine(folder, "bin/Shop.dll"), "built");

        var file = Path.Combine(workspace.Folder, "out", "Shop.softmaker");
        var exported = await packages.ExportAsync(project, file, true);
        Assert.Equal(["secrets.json", "server.pem"], exported.LeftOut.Order());
        using (var archive = ZipFile.OpenRead(file))
        {
            var names = archive.Entries.Select(e => e.FullName).ToArray();
            Assert.Equal(exported.Files + 1, names.Length);
            Assert.Contains("files/src/Shop/Été.cs", names);
            Assert.Contains("files/.env.example", names);
            Assert.DoesNotContain(names, n => n.Contains("bin/") || n.Contains(".git/") || n.EndsWith(".env", StringComparison.Ordinal));
        }
        Assert.False(File.Exists(file + ".tmp"));

        // On another computer: another database and another folder.
        using var other = new TemporaryWorkspace();
        var there = new PackageService(other.Design, other.Projects);
        var imported = (await there.ImportAsync(file, Path.Combine(other.Folder, "projects"), "Store")).Project;
        Assert.Equal(("Store", "Shop", "Shop"), (imported.Name, imported.CodeName, imported.Code));
        Assert.Equal("", imported.RemoteUrl);
        Assert.Equal(Design(workspace, project), Design(other, imported));
        Assert.Equal("// été", File.ReadAllText(Path.Combine(imported.Folder, "src/Shop/Été.cs")));
        Assert.Equal("", await TemporaryWorkspace.GitAsync(imported.Folder, "status", "--porcelain"));
        Assert.Contains("src/Shop", RunService.Plan(imported).Start.ToString());
    }

    [Fact]
    public async Task A_design_alone_starts_a_new_program()
    {
        using var workspace = new TemporaryWorkspace();
        var packages = new PackageService(workspace.Design, workspace.Projects);
        var project = await workspace.CreateAsync("Shop");
        Fill(workspace, project);
        var file = Path.Combine(workspace.Folder, "Shop-design.softmaker");
        Assert.Equal(0, (await packages.ExportAsync(project, file, false)).Files);
        var imported = (await packages.ImportAsync(file, Path.Combine(workspace.Folder, "projects"), "Store")).Project;
        Assert.Equal("", imported.CodeName);
        Assert.True(File.Exists(Path.Combine(imported.Folder, "src/Store/Store.csproj")));
        Assert.Equal(Design(workspace, project), Design(workspace, imported));
    }

    [Fact]
    public async Task Projects_are_copied_renamed_and_removed()
    {
        using var workspace = new TemporaryWorkspace();
        var packages = new PackageService(workspace.Design, workspace.Projects);
        var project = await workspace.CreateAsync("Shop");
        Fill(workspace, project);
        Assert.Equal("Shop-copy", packages.ProposeCopyName(project));
        var copy = (await packages.DuplicateAsync(project, "Shop-copy")).Project;
        Assert.Equal(Design(workspace, project), Design(workspace, copy));
        Assert.NotEqual(project.Folder, copy.Folder);
        Assert.Equal("Shop-copy2", packages.ProposeCopyName(project));
        await Assert.ThrowsAsync<InvalidOperationException>(() => packages.DuplicateAsync(project, "shop"));

        // The copy of a copy still knows the names of its code.
        var second = (await packages.DuplicateAsync(copy, "Third")).Project;
        Assert.Equal("Shop", second.Code);

        packages.Rename(project, "Boutique");
        var renamed = workspace.Store.Find<SoftProject>(project.Id)!;
        Assert.Equal(("Boutique", "Shop", project.Folder), (renamed.Name, renamed.Code, renamed.Folder));
        Assert.Contains("Boutique", File.ReadAllText(Path.Combine(project.Folder, DesignDocument.RelativePath)));
        Assert.Throws<InvalidOperationException>(() => packages.Rename(renamed, "third"));
        packages.Rename(renamed, "Shop");
        Assert.Equal("", workspace.Store.Find<SoftProject>(project.Id)!.CodeName);

        workspace.Store.Delete(copy);
        Assert.Equal(["Shop", "Third"], workspace.Store.Projects().Select(p => p.Name));
        Assert.True(Directory.Exists(copy.Folder));
        Assert.Empty(workspace.Store.Screens(copy.Id));
    }

    [Theory]
    [InlineData("../evil.txt")]
    [InlineData("a/../../evil.txt")]
    [InlineData("..\\evil.txt")]
    [InlineData("C:/evil.txt")]
    [InlineData("/evil.txt")]
    [InlineData(".git/hooks/post-commit")]
    [InlineData("sub/.GIT/config")]
    [InlineData("a.txt:stream")]
    [InlineData(".git./config")]
    public async Task A_file_never_leaves_the_project(string path)
    {
        using var workspace = new TemporaryWorkspace();
        var file = Write(workspace, new JsonObject(), path);
        await RefusedAsync(workspace, file, "is refused");
        Assert.DoesNotContain(Directory.EnumerateFiles(workspace.Folder, "*", SearchOption.AllDirectories), f => Path.GetFileName(f).StartsWith("evil", StringComparison.Ordinal));
    }

    public static TheoryData<string, string> WrongDesigns => new()
    {
        { """{"format":2}""", "newer version" },
        { """{"name":"../x"}""", "" },
        { """{"framework":"cobol"}""", "Unknown framework" },
        { """{"navigation":"Pages"}""", "navigation" },
        { """{"screens":[{"name":"A","kind":"Page"}]}""", "unknown kind of screen" },
        { """{"screens":[{"name":"A","kind":"Window"},{"name":"a","kind":"Window"}]}""", "Two screens" },
        { """{"screens":[{"name":"A","kind":"Window","controls":[{"name":"B","kind":"Laser"}]}]}""", "unknown kind of control" },
        { """{"links":[{"from":"A","to":"B"}]}""", "is not valid" },
        { """{"functions":[{"name":"F","steps":[{"kind":"Event"}],"links":[{"from":0,"to":7}]}]}""", "links between its steps" },
        { """{"functions":[{"name":"F","steps":[{"kind":"Explode"}]}]}""", "unknown step" },
        { """{"data":[{"name":"D","kind":"Punch cards"}]}""", "unknown kind of storage" },
        { """{"models":[{"name":"M","kind":"Oracle"}]}""", "unknown kind of model" },
        { """{"screens":null}""", "is not valid" },
        { """{"type":"Spaceship"}""", "is not valid" }
    };

    [Theory]
    [MemberData(nameof(WrongDesigns))]
    public async Task A_wrong_design_is_refused(string change, string reason)
    {
        using var workspace = new TemporaryWorkspace();
        await RefusedAsync(workspace, Write(workspace, JsonNode.Parse(change)!.AsObject()), reason);
    }

    [Fact]
    public async Task A_damaged_package_is_refused()
    {
        using var workspace = new TemporaryWorkspace();
        var file = Path.Combine(workspace.Folder, "bad.softmaker");
        File.WriteAllText(file, "not an archive");
        await RefusedAsync(workspace, file, "damaged");
        using (var archive = new ZipArchive(File.Create(file), ZipArchiveMode.Create)) archive.CreateEntry("hello.txt");
        await RefusedAsync(workspace, file, "was not exported");
        await RefusedAsync(workspace, file + "2", "was not found");
    }

    [Fact]
    public async Task An_import_never_writes_into_a_folder_that_holds_something()
    {
        using var workspace = new TemporaryWorkspace();
        var mine = Path.Combine(workspace.Folder, "projects", "Calculator", "mine.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(mine)!);
        File.WriteAllText(mine, "mine");
        await Assert.ThrowsAsync<InvalidOperationException>(() => new PackageService(workspace.Design, workspace.Projects)
            .ImportAsync(Path.Combine(ExamplesFolder, "Calculator"), Path.Combine(workspace.Folder, "projects")));
        Assert.Equal("mine", File.ReadAllText(mine));
        Assert.Empty(workspace.Store.Projects());
    }

    /// <summary>The database of the earlier version had neither code names nor applications.</summary>
    [Fact]
    public async Task An_older_database_is_updated()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        using (var connection = new SqliteConnection($"Data Source={workspace.Store.DatabasePath};Pooling=False"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DROP TABLE SoftApp; ALTER TABLE SoftProject DROP COLUMN CodeName;";
            command.ExecuteNonQuery();
        }
        using var store = new MetadataStore(workspace.Store.DatabasePath);
        Assert.Equal(("Sample", ""), (store.Projects().Single().Name, store.Projects().Single().CodeName));
        store.Add(new SoftApp { ProjectId = project.Id, Version = "1.0" });
        Assert.Null(store.App(project.Id)!.LastLaunchedAt);
        store.Delete(project);
        Assert.Empty(store.Apps());
    }

    // --------------------------------------------------------- Examples

    [Fact]
    public void Every_example_can_be_read_and_is_described()
    {
        var folders = Directory.EnumerateDirectories(ExamplesFolder).Select(f => Path.GetFileName(f)!).Order().ToArray();
        var examples = PackageService.Examples();
        Assert.Equal(folders, examples.Select(e => e.Name).Order());
        Assert.True(examples.Count >= 40);
        var index = File.ReadAllText(Path.Combine(ExamplesFolder, "README.md"));
        Assert.All(examples, e =>
        {
            Assert.True(e.Document.Description.Length > 20 && e.Document.Guide.Length > 20 && e.Document.Category.Length > 0, e.Name);
            Assert.Contains($"[{e.Name}]({e.Name})", index);
            Assert.Contains(e.Document.Description, index);
        });
        Assert.Empty(Catalog.Frameworks.Select(f => f.Id).Except(examples.Select(e => e.Document.Framework)));
    }

    [Fact]
    public Task Every_example_is_imported_without_a_warning() => Task.WhenAll(PackageService.Examples().Chunk(12).Select(examples => Task.Run(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var packages = new PackageService(workspace.Design, workspace.Projects);
        foreach (var example in examples)
        {
            var created = await packages.ImportAsync(example.Folder, Path.Combine(workspace.Folder, "projects"));
            Assert.True(created.Warnings.Count == 0, $"{example.Name}: {string.Join('\n', created.Warnings)}");
            var (id, d) = (created.Project.Id, example.Document);
            Assert.Equal(d.Screens.Select(s => s.Name), workspace.Store.Screens(id).Select(s => s.Name));
            Assert.Equal(d.Links.Count, workspace.Store.ScreenLinks(id).Count);
            Assert.Equal(d.Functions.Select(f => f.Name), workspace.Store.Functions(id).Select(f => f.Name));
            // Each step finds the object that it names.
            Assert.DoesNotContain(workspace.Store.ProjectNodes(id), n => n.Target.EndsWith(":0", StringComparison.Ordinal));
            Assert.All(workspace.Store.ProjectControls(id).Zip(d.Screens.SelectMany(s => s.Controls)),
                pair => Assert.Equal((pair.Second.X, pair.Second.Y, pair.Second.Width, pair.Second.Height), (pair.First.X, pair.First.Y, pair.First.Width, pair.First.Height)));
        }
    })));

    // ------------------------------------------------------------ Tools

    private static void Fill(TemporaryWorkspace workspace, SoftProject project)
    {
        var (store, design) = (workspace.Store, workspace.Design);
        var first = store.Screens(project.Id)[0];
        var dialog = design.AddScreen(project, "Dialog");
        var button = design.AddControl(project, first, "Button", 40, 40);
        var data = design.AddDataSource(project, "SQLite", "Main");
        store.Add(new ScreenLink { ProjectId = project.Id, FromScreenId = first.Id, ToScreenId = dialog.Id, ControlId = button.Id, Label = "Open" });
        var function = store.Add(new SoftFunction { ProjectId = project.Id, Name = "Save", Notes = "Keeps \"everything\"" });
        var one = store.Add(new FunctionNode { FunctionId = function.Id, Kind = "Event", Target = $"control:{button.Id}", Detail = "Click", X = 40, Y = 40 });
        var two = store.Add(new FunctionNode { FunctionId = function.Id, Kind = "Write data", Target = $"data:{data.Id}", Detail = "Customers", X = 260, Y = 40 });
        store.Add(new NodeLink { FunctionId = function.Id, FromNodeId = one.Id, ToNodeId = two.Id, Label = "then" });
        new ModelService(design).AddOllama(project, "Writer", "llama3.2");
        new AgentService(design).Add(project, AgentService.Examples[0]);
    }

    /// <summary>The design, without what a copy changes: its names.</summary>
    private static string Design(TemporaryWorkspace workspace, SoftProject project) =>
        JsonSerializer.Serialize(ProjectPackage.Describe(workspace.Design, project, true) with { Name = "", CodeName = "" }, ProjectPackage.Json);

    private static string Write(TemporaryWorkspace workspace, JsonObject change, string? file = null)
    {
        var design = new JsonObject { ["format"] = 1, ["name"] = "Bad", ["type"] = "Gui", ["navigation"] = "Windows", ["language"] = "csharp", ["framework"] = "avalonia" };
        foreach (var (key, value) in change) design[key] = value?.DeepClone();
        var path = Path.Combine(workspace.Folder, "bad.softmaker");
        using var archive = new ZipArchive(File.Create(path), ZipArchiveMode.Create);
        using (var writer = new StreamWriter(archive.CreateEntry("project.json").Open())) writer.Write(design.ToJsonString());
        if (file is not null)
        {
            using var writer = new StreamWriter(archive.CreateEntry("files/" + file).Open());
            writer.Write("evil");
        }
        return path;
    }

    /// <summary>Nothing remains of a refused package.</summary>
    private static async Task RefusedAsync(TemporaryWorkspace workspace, string file, string reason)
    {
        var projects = Path.Combine(workspace.Folder, "projects");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => new PackageService(workspace.Design, workspace.Projects).ImportAsync(file, projects));
        Assert.Contains(reason, error.Message);
        Assert.Empty(workspace.Store.Projects());
        Assert.True(!Directory.Exists(projects) || !Directory.EnumerateFileSystemEntries(projects).Any());
    }
}
