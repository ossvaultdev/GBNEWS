using MCPSoftMaker.Core;
using Microsoft.Data.Sqlite;

namespace MCPSoftMaker.Tests;

public class CoreTests
{
    public static TheoryData<string> Frameworks => new(Catalog.Frameworks.Select(f => f.Id));

    [Theory, MemberData(nameof(Frameworks))]
    public async Task Every_framework_creates_a_committed_project(string id)
    {
        using var workspace = new TemporaryWorkspace();
        var framework = Catalog.Framework(id);

        var created = await workspace.Projects.CreateAsync(
            workspace.Options("My-App", id, framework.Type, framework.Language) with { Docker = true, Storage = "SQLite" });

        Assert.True(created.Warnings.Count == 0, string.Join('\n', created.Warnings));
        var folder = created.Project.Folder;
        foreach (var file in new[] { "README.md", "LICENSE", ".gitignore", ".editorconfig", ".vscode/extensions.json", ".github/workflows/build.yml", DesignDocument.RelativePath })
        {
            Assert.True(File.Exists(Path.Combine(folder, file)), file);
        }
        Assert.Equal(Catalog.IsServer(framework.Type), File.Exists(Path.Combine(folder, "Dockerfile")));
        Assert.Equal("", await TemporaryWorkspace.GitAsync(folder, "status", "--porcelain"));
        Assert.NotEmpty(workspace.Store.Screens(created.Project.Id));
    }

    [Theory]
    [InlineData("react", "tsx", true)]
    [InlineData("react", "tsx", false)]
    [InlineData("react-jsx", "jsx", true)]
    [InlineData("react-jsx", "jsx", false)]
    public async Task React_pages_use_the_chosen_language(string framework, string extension, bool tests)
    {
        using var workspace = new TemporaryWorkspace();
        var created = await workspace.Projects.CreateAsync(workspace.Options("Pages", framework, ProjectType.WebServer, "typescript") with { Tests = tests, Docker = true });
        var folder = created.Project.Folder;
        Assert.True(File.Exists(Path.Combine(folder, "src", "App." + extension)));
        Assert.Contains($"/src/main.{extension}", File.ReadAllText(Path.Combine(folder, "index.html")));
        Assert.Equal(tests, File.Exists(Path.Combine(folder, "tests", "App.test." + extension)));
        Assert.Equal(extension == "tsx", File.Exists(Path.Combine(folder, "tsconfig.json")));
        var package = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(folder, "package.json")))!;
        Assert.Equal(tests, package["scripts"]!["test"] is not null);
        Assert.Equal(extension == "tsx", package["devDependencies"]!["typescript"] is not null);
        Assert.Contains("nginx", File.ReadAllText(Path.Combine(folder, "Dockerfile")));
    }

    [Theory]
    [InlineData("My-App", "my-app")]
    [InlineData("Match", "match-app")]
    [InlineData("Axum", "axum-app")]
    public async Task Rust_projects_have_a_name_that_Cargo_accepts(string name, string package)
    {
        using var workspace = new TemporaryWorkspace();
        var project = (await workspace.Projects.CreateAsync(workspace.Options(name, "axum", ProjectType.WebApi, "rust") with { Docker = true })).Project;
        Assert.Contains($"name = \"{package}\"", File.ReadAllText(Path.Combine(project.Folder, "Cargo.toml")));
        Assert.Contains($"/release/{package} ", File.ReadAllText(Path.Combine(project.Folder, "Dockerfile")));
        Assert.Contains("cargo test", File.ReadAllText(Path.Combine(project.Folder, ".github/workflows/build.yml")));
        Assert.Contains(ClaudeService.Arguments(project), a => a.Contains("cargo clippy"));
        Assert.Equal("cargo test", RunService.Plan(project).Test!.ToString());
    }

    [Fact]
    public void Each_system_starts_only_its_programs()
    {
        Assert.NotEqual("", Computer.Refusal("wpf", windows: false, mac: true));
        Assert.NotEqual("", Computer.Refusal(Catalog.MauiDesktop, windows: false, mac: false));
        Assert.Equal("", Computer.Refusal(Catalog.MauiDesktop, windows: false, mac: true));
        Assert.All(Catalog.Frameworks, f => Assert.Equal("", Computer.Refusal(f.Id, windows: true, mac: false)));
        Assert.Equal(["avalonia", FinanceService.Application, "tkinter", "pyside6", "electron", "swing", "egui", "qt", "wxwidgets", "wxpython", "javafx", "iced"],
            Catalog.Frameworks.Where(f => f.Type == ProjectType.Gui && Computer.Refusal(f.Id, false, false).Length == 0).Select(f => f.Id));
    }

    [Fact]
    public void The_folders_added_to_the_path_come_last_and_once()
    {
        var separator = Path.PathSeparator;
        Assert.Equal($"/a{separator}/b/{separator}/c", Computer.Extend($"/a{separator}/b/", ["/b", "/c", "/c"]));
        Assert.Equal("/c", Computer.Extend("", ["/c"]));
    }

    [Fact]
    public async Task Python_sites_use_the_right_templates_and_hold_no_secret()
    {
        using var workspace = new TemporaryWorkspace();
        async Task<SoftProject> Site(string framework) =>
            (await workspace.Projects.CreateAsync(workspace.Options("Site-" + framework, framework, ProjectType.WebServer, "python") with { Docker = true })).Project;
        var (django, fast, flask) = (await Site("django"), await Site("fastapi-jinja2"), await Site("flask"));

        Assert.Contains("{% static 'site.css' %}", File.ReadAllText(Path.Combine(django.Folder, "app/templates/home.html")));
        Assert.Contains("path='site.css').path }}", File.ReadAllText(Path.Combine(fast.Folder, "app/templates/home.html")));
        Assert.Contains("filename='site.css') }}", File.ReadAllText(Path.Combine(flask.Folder, "app/templates/home.html")));
        Assert.Contains("get_random_secret_key()", File.ReadAllText(Path.Combine(django.Folder, "app/settings.py")));
        Assert.Contains("gunicorn app.wsgi", File.ReadAllText(Path.Combine(django.Folder, "Dockerfile")));
        Assert.Contains(ClaudeService.Arguments(django), a => a.Contains("python manage.py migrate"));
        Assert.DoesNotContain(ClaudeService.Arguments(flask), a => a.Contains("manage.py"));
    }

    [Fact]
    public async Task Maui_exists_for_computers_and_for_phones()
    {
        using var workspace = new TemporaryWorkspace();
        var desktop = (await workspace.CreateAsync("Desk", Catalog.MauiDesktop)).Folder;
        var phone = (await workspace.CreateAsync("Phone", "maui", ProjectType.Mobile)).Folder;

        var (computer, mobile) = (File.ReadAllText(Path.Combine(desktop, "src/Desk/Desk.csproj")), File.ReadAllText(Path.Combine(phone, "src/Phone/Phone.csproj")));
        Assert.Contains("-windows10.0", computer);
        Assert.Contains("-maccatalyst", computer);
        Assert.DoesNotContain("android", computer);
        Assert.Contains("-android", mobile);
        Assert.DoesNotContain("windows", mobile);
        Assert.Equal(["MacCatalyst", "Windows"], Directory.GetDirectories(Path.Combine(desktop, "src/Desk/Platforms")).Select(Path.GetFileName).Order());
        Assert.Equal(["Android", "iOS"], Directory.GetDirectories(Path.Combine(phone, "src/Phone/Platforms")).Select(Path.GetFileName).Order());
        foreach (var file in new[] { desktop, phone }.SelectMany(f => Directory.GetFiles(Path.Combine(f, "src"), "*.*", SearchOption.AllDirectories))
                     .Where(f => Path.GetExtension(f) is ".csproj" or ".xaml" or ".xml" or ".manifest" or ".svg"))
        {
            System.Xml.Linq.XDocument.Load(file);
        }
        Assert.DoesNotContain("LSRequiresIPhoneOS", File.ReadAllText(Path.Combine(desktop, "src/Desk/Platforms/MacCatalyst/Info.plist")));
        Assert.Contains("maui-windows", File.ReadAllText(Path.Combine(desktop, ".github/workflows/build.yml")));
        Assert.Contains("windows-latest", File.ReadAllText(Path.Combine(desktop, ".github/workflows/build.yml")));
    }

    [Fact]
    public async Task An_existing_folder_is_never_overwritten()
    {
        using var workspace = new TemporaryWorkspace();
        var folder = Directory.CreateDirectory(Path.Combine(workspace.Folder, "projects", "Sample")).FullName;
        File.WriteAllText(Path.Combine(folder, "mine.txt"), "mine");

        await Assert.ThrowsAsync<InvalidOperationException>(() => workspace.CreateAsync());

        Assert.Equal(["mine.txt"], Directory.GetFileSystemEntries(folder).Select(Path.GetFileName));
        Assert.Empty(workspace.Store.Projects());
    }

    [Theory]
    [InlineData("../escape")]
    [InlineData("a b")]
    [InlineData("System")]
    [InlineData("con")]
    [InlineData("1app")]
    public void Unsafe_project_names_are_refused(string name) =>
        Assert.Throws<InvalidOperationException>(() => Names.Project(name));

    [Theory]
    [InlineData("--upload-pack=calc")]
    [InlineData("ext::sh -c calc")]
    [InlineData("http://example.com/a.git")]
    [InlineData("https://user:secret@github.com/a/b.git")]
    public void Unsafe_repository_addresses_are_refused(string url) =>
        Assert.Throws<InvalidOperationException>(() => GitService.ValidateRemote(url));

    [Fact]
    public async Task Local_and_remote_changes_are_exchanged()
    {
        using var workspace = new TemporaryWorkspace();
        var (remote, other, project) = await WithRemoteAsync(workspace);
        await TemporaryWorkspace.GitAsync(workspace.Folder, "clone", remote, other);
        File.WriteAllText(Path.Combine(other, "colleague.txt"), "hello");
        await GitService.SynchronizeAsync(other, "Colleague", default);
        File.WriteAllText(Path.Combine(project.Folder, "local.txt"), "mine");

        await workspace.Projects.SynchronizeAsync(project, "Local", default);

        Assert.True(File.Exists(Path.Combine(project.Folder, "colleague.txt")));
        await GitService.SynchronizeAsync(other, "Again", default);
        Assert.True(File.Exists(Path.Combine(other, "local.txt")));
    }

    [Fact]
    public async Task A_conflict_keeps_the_local_work()
    {
        using var workspace = new TemporaryWorkspace();
        var (remote, other, project) = await WithRemoteAsync(workspace);
        await TemporaryWorkspace.GitAsync(workspace.Folder, "clone", remote, other);
        File.WriteAllText(Path.Combine(other, "README.md"), "theirs");
        await GitService.SynchronizeAsync(other, "Theirs", default);
        var readme = Path.Combine(project.Folder, "README.md");
        File.WriteAllText(readme, "mine");

        await Assert.ThrowsAsync<InvalidOperationException>(() => workspace.Projects.SynchronizeAsync(project, "Mine", default));

        Assert.Equal("mine", File.ReadAllText(readme));
        Assert.Equal("main", await TemporaryWorkspace.GitAsync(project.Folder, "symbolic-ref", "--short", "HEAD"));
        Assert.Equal("", await TemporaryWorkspace.GitAsync(project.Folder, "status", "--porcelain"));
    }

    [Fact]
    public async Task A_repository_with_a_program_keeps_its_files()
    {
        using var workspace = new TemporaryWorkspace();
        var remote = Path.Combine(workspace.Folder, "remote.git");
        var seed = Directory.CreateDirectory(Path.Combine(workspace.Folder, "seed")).FullName;
        await TemporaryWorkspace.GitAsync(workspace.Folder, "init", "--bare", "-b", "main", remote);
        // One pack instead of many small files, which an antivirus can hold while the tests load the computer.
        await TemporaryWorkspace.GitAsync(remote, "config", "receive.unpackLimit", "1");
        await GitService.InitializeAsync(seed, default);
        await TemporaryWorkspace.GitAsync(seed, "remote", "add", "origin", remote);
        File.WriteAllText(Path.Combine(seed, "app.py"), "print(1)");
        File.WriteAllText(Path.Combine(seed, "README.md"), "original");
        await GitService.SynchronizeAsync(seed, "Seed", default);

        var created = await workspace.Projects.CreateAsync(
            workspace.Options("Sample", "avalonia", ProjectType.Gui) with { RemoteUrl = remote });

        Assert.Single(created.Warnings);
        Assert.Equal("original", File.ReadAllText(Path.Combine(created.Project.Folder, "README.md")));
        Assert.False(Directory.Exists(Path.Combine(created.Project.Folder, "src")));
    }

    [Fact]
    public async Task The_design_document_describes_everything()
    {
        using var workspace = new TemporaryWorkspace();
        var design = workspace.Design;
        var project = await workspace.CreateAsync();
        var main = workspace.Store.Screens(project.Id)[0];
        var details = design.AddScreen(project, "Dialog", "Details");
        var save = design.AddControl(project, main, "Button", 10, 20, "Save", "Save | close");
        var viewer = design.AddControl(project, main, "TextViewer", 200, 20, "Result");
        design.LinkScreens(project, main, details, save);
        design.ConnectControls(project, save, viewer);
        design.AddDataSource(project, "SQLite", "Shop", "Customers: Id integer, Name text");

        var text = DesignDocument.Build(design, project);

        Assert.Contains("| Save | Button | Save \\| close | 10, 20 |", text);
        Assert.Contains("- MainWindow -> Details, opened by MainWindow.Save", text);
        Assert.Contains("### SaveToResult", text);
        Assert.Contains("1. Event: MainWindow.Save: Click -> then step 2", text);
        Assert.Contains("- Table Customers: Id integer, Name text", text);
    }

    [Fact]
    public async Task Deleting_a_screen_removes_what_depends_on_it()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var main = workspace.Store.Screens(project.Id)[0];
        var other = workspace.Design.AddScreen(project, "Window", "Other");
        var button = workspace.Design.AddControl(project, main, "Button", 0, 0);
        workspace.Design.LinkScreens(project, main, other, button);

        workspace.Store.Delete(button);
        Assert.Null(Assert.Single(workspace.Store.ScreenLinks(project.Id)).ControlId);
        workspace.Store.Delete(main);
        Assert.Empty(workspace.Store.ScreenLinks(project.Id));
        workspace.Store.Delete(project);
        Assert.Empty(workspace.Store.Screens(project.Id));
        Assert.True(Directory.Exists(project.Folder));
    }

    [Fact]
    public async Task A_locked_workspace_refuses_changes()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        project.Locked = true;
        workspace.Store.Update(project);

        Assert.Throws<InvalidOperationException>(() => workspace.Design.AddScreen(project, "Window"));
        Assert.Throws<InvalidOperationException>(() => workspace.Design.AddFunction(project));
    }

    [Fact]
    public void Data_files_are_created_once_and_inside_the_project()
    {
        using var workspace = new TemporaryWorkspace();
        var source = new DataSource { Kind = "SQLite", Name = "Shop", Location = "data/shop.db", Tables = "Customers: Id integer, Name text\nOrders: Id integer, Total real" };

        var path = DataFiles.Create(workspace.Folder, source);

        using (var connection = new SqliteConnection($"Data Source={path};Pooling=False"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Customers (Name) VALUES ('A'); SELECT COUNT(*) FROM sqlite_master WHERE type = 'table';";
            Assert.Equal(2L, command.ExecuteScalar());
        }
        Assert.Throws<InvalidOperationException>(() => DataFiles.Create(workspace.Folder, source));
        source.Location = "../outside.db";
        Assert.Throws<InvalidOperationException>(() => DataFiles.Create(workspace.Folder, source));
        Assert.Throws<InvalidOperationException>(() => DataFiles.Parse("Customers; DROP: Id integer"));
        Assert.Throws<InvalidOperationException>(() => DataFiles.Parse("Customers: Id integer\ncustomers: Id integer"));
        source.Location = " ";
        Assert.Throws<InvalidOperationException>(() => DataFiles.Create(workspace.Folder, source));
    }

    [Fact]
    public void A_database_that_fails_leaves_no_file()
    {
        using var workspace = new TemporaryWorkspace();
        // SQLite reserves the names that start with sqlite_.
        var source = new DataSource { Kind = "SQLite", Location = "data/a.db", Tables = "sqlite_a: Id integer" };

        Assert.Throws<SqliteException>(() => DataFiles.Create(workspace.Folder, source));

        Assert.False(File.Exists(Path.Combine(workspace.Folder, "data", "a.db")));
    }

    [Fact]
    public async Task A_step_never_follows_a_deleted_object_to_a_new_one()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var screen = workspace.Store.Screens(project.Id)[0];
        var button = workspace.Design.AddControl(project, screen, "Button", 0, 0);
        workspace.Design.AddNode(workspace.Design.AddFunction(project), "Event", 0, 0, $"control:{button.Id}");
        workspace.Store.Delete(button);

        var other = workspace.Design.AddControl(project, screen, "Button", 0, 0, "Other");

        Assert.Equal(button.Id, other.Id);
        Assert.Contains("1. Event: (deleted object)", DesignDocument.Build(workspace.Design, project));
    }

    [Fact]
    public async Task A_small_control_keeps_its_place_near_the_edge()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();

        var control = workspace.Design.AddControl(
            project, workspace.Store.Screens(project.Id)[0], "Button", 760, 10, width: 40, height: 20);

        Assert.Equal((760, 40), (control.X, control.Width));
    }

    [Fact]
    public async Task Synchronizing_never_uses_the_repository_of_a_parent_folder()
    {
        using var workspace = new TemporaryWorkspace();
        await GitService.InitializeAsync(workspace.Folder, default);
        var inside = Directory.CreateDirectory(Path.Combine(workspace.Folder, "inside")).FullName;
        File.WriteAllText(Path.Combine(inside, "a.txt"), "a");

        await Assert.ThrowsAsync<InvalidOperationException>(() => GitService.SynchronizeAsync(inside, "Wrong", default));

        Assert.Equal("", await TemporaryWorkspace.GitAsync(workspace.Folder, "diff", "--cached", "--name-only"));
    }

    [Fact]
    public async Task A_request_that_cannot_start_is_not_left_running()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var request = workspace.Store.Add(new ClaudeRequest { ProjectId = project.Id, Prompt = "Work" });
        project.Folder = Path.Combine(workspace.Folder, "missing");

        await Assert.ThrowsAsync<InvalidOperationException>(() => workspace.Projects.GenerateAsync(project, request, null, default));

        Assert.Equal(RequestStatus.Failed, workspace.Store.Find<ClaudeRequest>(request.Id)!.Status);
        Assert.False(Directory.Exists(project.Folder));
    }

    [Fact]
    public void Claude_output_is_read_line_by_line()
    {
        string session = "", answer = "";
        var failed = true;
        Assert.Equal(["Hello", "  > Write a.cs"], ClaudeService.Read(
            """{"type":"assistant","session_id":"s1","message":{"content":[{"type":"text","text":"Hello"},{"type":"tool_use","name":"Write","input":{"file_path":"a.cs"}}]}}""",
            ref session, ref answer, ref failed));
        Assert.Empty(ClaudeService.Read("not json", ref session, ref answer, ref failed));
        ClaudeService.Read("""{"type":"result","is_error":false,"result":"Done","session_id":"s1"}""", ref session, ref answer, ref failed);
        Assert.Equal(("s1", "Done", false), (session, answer, failed));
    }

    [Fact]
    public async Task A_request_is_taken_only_once()
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        workspace.Store.Add(new ClaudeRequest { ProjectId = project.Id, Prompt = "Work" });
        using var second = new MetadataStore(workspace.Store.DatabasePath);

        Assert.True(second.TryStart(second.Requests(project.Id)[0]));
        Assert.False(workspace.Store.TryStart(new ClaudeRequest { Id = 1 }));
    }

    private static async Task<(string Remote, string Other, SoftProject Project)> WithRemoteAsync(TemporaryWorkspace workspace)
    {
        var remote = Path.Combine(workspace.Folder, "remote.git");
        await TemporaryWorkspace.GitAsync(workspace.Folder, "init", "--bare", "-b", "main", remote);
        // One pack instead of many small files, which an antivirus can hold while the tests load the computer.
        await TemporaryWorkspace.GitAsync(remote, "config", "receive.unpackLimit", "1");
        var created = await workspace.Projects.CreateAsync(
            workspace.Options("Sample", "avalonia", ProjectType.Gui) with { RemoteUrl = remote });
        Assert.True(created.Warnings.Count == 0, string.Join('\n', created.Warnings));
        return (remote, Path.Combine(workspace.Folder, "other"), created.Project);
    }
}
