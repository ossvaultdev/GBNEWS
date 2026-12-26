using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MCPSoftMaker.Controls;
using MCPSoftMaker.Core;
using MCPSoftMaker.ViewModels;
using MCPSoftMaker.Views;

namespace MCPSoftMaker.Tests;

public static class HeadlessApp
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseSkia().WithInterFont().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

/// <summary>Uses the real windows with a simulated mouse, without showing them.</summary>
public partial class InterfaceTests
{
    internal static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(HeadlessApp));

    [Fact]
    public Task A_program_is_designed_with_the_mouse() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("CustomerManager");
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        Settle();
        var page = Assert.IsType<WorkspaceViewModel>(model.Page);
        var surface = window.GetVisualDescendants().OfType<ScreenSurface>().Single();

        // Two plugs dragged from the palette, then linked from the orange point.
        DragFromPalette(window, "Button", surface, new Point(200, 150));
        DragFromPalette(window, "TextViewer", surface, new Point(500, 300));
        var screen = workspace.Store.Screens(project.Id).Single();
        var controls = workspace.Store.Controls(screen.Id);
        Assert.Equal(["Button1", "TextViewer1"], controls.Select(c => c.Name));
        var (button, viewer) = (controls[0], controls[1]);
        Drag(window, surface, Out(button), Center(viewer));
        var function = Assert.Single(workspace.Store.Functions(project.Id));
        Assert.Equal("Button1ToTextViewer1", function.Name);
        Assert.Single(page.CurrentWires);

        // Moving snaps to the grid and is saved.
        Drag(window, surface, Center(button), Center(button) + new Vector(81, 43));
        var moved = workspace.Store.Find<ScreenControl>(button.Id)!;
        Assert.Equal((button.X + 80, button.Y + 40), (moved.X, moved.Y));

        page.Stage = Stage.Links;
        Settle();
        var map = window.GetVisualDescendants().OfType<GraphSurface>().Single(g => g.Name == "MapSurface");
        DragFromPalette(window, "Dialog", map, new Point(500, 200));
        var dialog = workspace.Store.Screens(project.Id).Single(s => s.Kind == "Dialog");
        Drag(window, map, new Point(screen.MapX + 176, screen.MapY + 30), new Point(dialog.MapX + 60, dialog.MapY + 30));
        Assert.Single(workspace.Store.ScreenLinks(project.Id));

        page.Stage = Stage.Functions;
        Settle();
        var steps = window.GetVisualDescendants().OfType<GraphSurface>().Single(g => g.Name == "StepSurface");
        DragFromPalette(window, "Condition", steps, new Point(300, 260));
        Assert.Equal(3, workspace.Store.Nodes(function.Id).Count);

        page.Stage = Stage.Data;
        Settle();
        var area = window.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "DataArea");
        DragFromPalette(window, "SQLite", area, new Point(100, 100));
        Assert.Single(workspace.Store.DataSources(project.Id));
        window.Close();
    });

    [Fact]
    public Task Properties_are_checked_before_they_are_saved() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var screen = workspace.Store.Screens(project.Id)[0];
        var control = workspace.Design.AddControl(project, screen, "Button", 0, 0);
        workspace.Design.AddControl(project, screen, "Button", 0, 100);
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;

        Set("Name", "SaveButton");
        Assert.Equal("SaveButton", Saved().Name);
        Set("Name", "Button2");
        Assert.Equal("SaveButton", Saved().Name);
        Assert.Equal("This name is already used.", page.Status);
        Set("Name", "not valid!");
        Assert.Equal("SaveButton", Saved().Name);
        Set("Left", "2900");
        Assert.Equal(screen.Width - control.Width, Saved().X);

        page.ToggleLockCommand.Execute(null);
        Set("Text", "Changed");
        Assert.Equal("Button", Saved().Text);
        Assert.Contains("locked", page.Status);
        window.Close();

        ScreenControl Saved() => workspace.Store.Find<ScreenControl>(control.Id)!;
        void Set(string label, string value)
        {
            page.Select(Saved(), Stage.Design);
            page.Fields.Single(f => f.Label == label).Value = value;
            Settle();
        }
    });

    [Fact]
    public Task The_first_page_creates_a_project() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var (window, model) = Open(workspace);
        var page = Assert.IsType<NewProjectViewModel>(model.Page);
        Assert.DoesNotContain(page.Tools, t => t.Tool.Paid);
        page.FreeOnly = false;
        Assert.Contains(page.Tools, t => t.Tool.Paid);
        page.SelectedType = page.Types.Single(t => t.Value == ProjectType.WebServer);
        Assert.Equal(["razor", "mvc", "blazor"], page.Frameworks.Select(f => f.Id));
        page.ParentFolder = Path.Combine(workspace.Folder, "projects");

        await page.CreateCommand.ExecuteAsync(null);
        Assert.StartsWith("Project name", page.Error);

        page.Name = "Shop";
        await page.CreateCommand.ExecuteAsync(null);
        Settle();
        var created = Assert.IsType<WorkspaceViewModel>(model.Page);
        Assert.Equal("Shop", created.Project.Name);
        Assert.Equal(created.Project.Id, model.SelectedProject!.Project.Id);
        window.Close();
    });

    [Fact]
    public Task Changes_of_another_process_appear() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        using var other = new MetadataStore(workspace.Store.DatabasePath);
        new DesignService(other).AddScreen(project, "Dialog", "FromClaude");

        model.RefreshIfChanged();

        Assert.Contains(((WorkspaceViewModel)model.Page!).MapNodes, n => n.Title == "FromClaude");
        window.Close();
    });

    [Fact]
    public Task Leaving_a_field_does_not_stop_the_drag_that_follows() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var screen = workspace.Store.Screens(project.Id)[0];
        var control = workspace.Design.AddControl(project, screen, "Button", 80, 80);
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Select(control, Stage.Design);
        Settle();
        var surface = window.GetVisualDescendants().OfType<ScreenSurface>().Single();
        var field = window.GetVisualDescendants().OfType<TextBox>()
            .Single(t => t.IsVisible && (t.DataContext as PropertyField)?.Label == "Text");
        field.Focus();
        field.Text = "Save";

        var from = surface.TranslatePoint(Center(control), window)!.Value;
        window.MouseMove(from);
        window.MouseDown(from, MouseButton.Left);
        Settle();
        window.MouseMove(from + new Vector(80, 40));
        window.MouseUp(from + new Vector(80, 40), MouseButton.Left);
        Settle();

        var saved = workspace.Store.Find<ScreenControl>(control.Id)!;
        Assert.Equal(("Save", 160, 120), (saved.Text, saved.X, saved.Y));
        window.Close();
    });

    [Fact]
    public Task Changes_of_Claude_are_kept_when_the_user_edits_the_same_object() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var control = workspace.Design.AddControl(project, workspace.Store.Screens(project.Id)[0], "Button", 0, 0);
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Select(control, Stage.Design);
        using var other = new MetadataStore(workspace.Store.DatabasePath);
        var theirs = other.Find<ScreenControl>(control.Id)!;
        theirs.Notes = "Written by Claude";
        other.Update(theirs);

        page.Fields.Single(f => f.Label == "Text").Value = "Save";
        Settle();

        var saved = workspace.Store.Find<ScreenControl>(control.Id)!;
        Assert.Equal(("Save", "Written by Claude"), (saved.Text, saved.Notes));
        window.Close();
    });

    [Fact]
    public Task The_tree_keeps_its_items_and_its_closed_branches() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var screen = workspace.Store.Screens(project.Id)[0];
        var first = workspace.Design.AddControl(project, screen, "Button", 0, 0);
        workspace.Design.AddControl(project, screen, "Button", 0, 80);
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        var branch = page.Tree[0].Children[0].Children[0];
        branch.IsExpanded = false;

        workspace.Store.Delete(first);
        workspace.Design.AddControl(project, screen, "Label", 0, 160);
        page.Reload();

        Assert.Same(branch, page.Tree[0].Children[0].Children[0]);
        Assert.False(branch.IsExpanded);
        Assert.Equal(["Button2  (Button)", "Label1  (Label)"], branch.Children.Select(i => i.Title));
        page.SelectQuietly(page.CurrentControls[1]);
        Assert.True(branch.IsExpanded);
        Assert.Equal("Label1  (Label)", page.SelectedTreeItem!.Title);
        window.Close();
    });

    [Fact]
    public Task A_data_file_that_cannot_be_created_is_explained() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var source = workspace.Design.AddDataSource(project, "SQLite", "Shop", "Customers: Id integer");
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Select(source, Stage.Data);
        page.Fields.Single(f => f.Label == "Kind").Value = "JSON file";
        Settle();
        Assert.Equal("data/Shop.json", workspace.Store.Find<DataSource>(source.Id)!.Location);

        // A file stands where the folder should be created.
        File.WriteAllText(Path.Combine(project.Folder, "data"), "");
        page.CreateDataFileCommand.Execute(null);

        Assert.DoesNotContain("was created", page.Status);
        window.Close();
    });

    [Fact]
    public Task Closing_the_window_stops_Claude_and_ends_its_request() => RunAsync(async () =>
    {
        if (!OperatingSystem.IsWindows()) return;
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var (started, finished) = (Path.Combine(workspace.Folder, "started"), Path.Combine(workspace.Folder, "finished"));
        var program = Path.Combine(workspace.Folder, "claude.cmd");
        File.WriteAllText(program, $"@echo x>\"{started}\"\r\n@ping -n 4 127.0.0.1 >nul\r\n@echo x>\"{finished}\"\r\n");
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        Environment.SetEnvironmentVariable("MCPSOFTMAKER_CLAUDE", program);
        try
        {
            page.Prompt = "Write the program";
            page.GenerateCommand.Execute(null);
            for (var i = 0; i < 100 && !File.Exists(started); i++) await Task.Delay(50);
            Assert.True(File.Exists(started));

            window.Close();

            Assert.Equal(RequestStatus.Failed, workspace.Store.Requests(project.Id).Single().Status);
            await Task.Delay(4500);
            Assert.False(File.Exists(finished));
            Assert.False(page.IsBusy);
        }
        finally
        {
            Environment.SetEnvironmentVariable("MCPSOFTMAKER_CLAUDE", null);
        }
    });

    [Fact]
    public Task Claude_tools_are_chosen_before_and_after_the_creation() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var form = new NewProjectViewModel(workspace.Projects, Path.Combine(workspace.Folder, "projects"), [], (_, _) => Task.CompletedTask) { Name = "Sample" };
        form.SelectedFramework = form.Frameworks.First(f => f.Id == "avalonia");
        form.ClaudeTools.Example = "check-design";
        form.ClaudeTools.AddCommand.Execute(null);
        form.ClaudeTools.AddCommand.Execute(null);
        Assert.NotEqual("", form.ClaudeTools.Error);
        await form.CreateCommand.ExecuteAsync(null);
        Assert.Equal("", form.Error);
        var project = workspace.Store.Projects().Single();
        Assert.Contains("Skill check-design", File.ReadAllText(Path.Combine(project.Folder, DesignDocument.RelativePath)));

        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Stage = Stage.Tools;
        Settle();
        var tools = page.ClaudeTools;
        Assert.Equal("Skill: check-design", tools.Items.Single().Title);
        tools.Kind = tools.Kinds.Single(k => k.Value == ClaudeToolKind.Hook);
        Settle();
        tools.Example = "Protect the secret files";
        Settle();
        tools.AddCommand.Execute(null);
        Assert.Equal("", tools.Error);
        tools.Selected = tools.Items.Single(i => i.Written!.Kind == ClaudeToolKind.Hook);
        Settle();
        tools.Content = tools.Content.Replace("10", "20");
        tools.SaveCommand.Execute(null);
        Assert.Contains("\"timeout\": 20", tools.Items.Last().Written!.Content);

        page.ToggleLockCommand.Execute(null);
        tools.Selected = tools.Items[0];
        tools.SaveCommand.Execute(null);
        Assert.NotEqual("", tools.Error);
        window.Close();
    });

    [Fact]
    public Task Agents_are_made_before_and_after_the_creation() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var form = new NewProjectViewModel(workspace.Projects, Path.Combine(workspace.Folder, "projects"), [], (_, _) => Task.CompletedTask) { Name = "Sample" };
        form.SelectedFramework = form.Frameworks.First(f => f.Id == "avalonia");
        form.Agents.Example = form.Agents.Examples[1];
        form.Agents.AddCommand.Execute(null);
        form.Agents.AddCommand.Execute(null);
        Assert.Single(form.Agents.Items);
        await form.CreateCommand.ExecuteAsync(null);
        Assert.Equal("", form.Error);

        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Stage = Stage.Agents;
        Settle();
        var agents = page.Agents;
        agents.Selected = agents.Items.Single();
        Settle();
        Assert.Equal("Assistant", agents.Name);
        agents.Example = agents.Examples[2];
        Settle();
        agents.Provider = AgentService.Ollama;
        Settle();
        Assert.Equal(AgentService.OllamaModels[0], agents.Model);
        agents.MaxTurns = "many";
        agents.AddCommand.Execute(null);
        Assert.NotEqual("", agents.Error);
        agents.MaxTurns = "12";
        agents.AddCommand.Execute(null);
        Settle();
        Assert.Equal("", agents.Error);
        Assert.Equal(["Assistant", "Researcher"], agents.Items.Select(i => i.Name).Order());
        Assert.Equal(12, agents.Items.Single(i => i.Name == "Researcher").MaxTurns);
        Assert.Equal(Stage.Agents, page.Stage);
        Assert.Empty(page.Models.Items);
        page.ToggleLockCommand.Execute(null);
        agents.AddCommand.Execute(null);
        Assert.NotEqual("", agents.Error);
        window.Close();
    });

    [Fact]
    public Task A_mobile_application_uses_the_plugs_of_its_field() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var form = new NewProjectViewModel(workspace.Projects, Path.Combine(workspace.Folder, "projects"), [], (_, _) => Task.CompletedTask) { Name = "Sample" };
        form.SelectedType = form.Types.Single(t => t.Value == ProjectType.Mobile);
        Assert.False(form.IsServer);
        Assert.Equal("avalonia-mobile", form.SelectedFramework?.Id);
        form.SelectedNavigation = form.Navigations.Single(n => n.Value == NavigationMode.BottomTabs);
        form.Domains.Single(d => d.Domain.Name == DomainService.Game).IsChosen = true;
        await form.CreateCommand.ExecuteAsync(null);
        Assert.Equal("", form.Error);

        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Stage = Stage.Design;
        page.Category = "Mobile";
        Settle();
        Assert.All(page.Palette, p => Assert.Equal("Mobile", Catalog.Control(p.Kind).Category));
        page.Select(workspace.Store.Screens(page.Project.Id).Single(s => s.Name == "PlayScreen"), Stage.Design);
        page.Add(page.Palette.Single(p => p.Kind == "VirtualJoystick" || p.Kind == "CameraView"));
        Settle();
        Assert.Contains(page.CurrentControls, c => c.Kind == "CameraView");
        page.AddDomainCommand.Execute(DomainService.Find(DomainService.Science));
        Settle();
        Assert.Contains(workspace.Store.Screens(page.Project.Id), s => s is { Name: "LabScreen", Width: 390 });

        page.Stage = Stage.Functions;
        page.Category = "Games";
        Settle();
        Assert.Equal(Catalog.Nodes.Count(n => n.Category == "Games"), page.Palette.Count);
        page.Category = "Objects of the project";
        Settle();
        Assert.Contains(page.Palette, p => p.Title.StartsWith("PlayScreen", StringComparison.Ordinal));
        page.Stage = Stage.Data;
        Settle();
        Assert.NotEmpty(page.Palette);
        window.Close();
    });

    [Fact]
    public Task A_classifier_is_created_with_the_wizard() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync();
        var data = Path.Combine(workspace.Folder, "data.csv");
        File.WriteAllLines(data, ["text,label", .. Enumerable.Range(0, 80).Select(i => i % 2 == 0 ? $"great phone number {i},good" : $"awful phone number {i},bad")]);
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Stage = Stage.Models;
        Settle();
        var wizard = page.Models;
        wizard.Kind = wizard.Kinds.Single(k => k.Name == ModelService.Classification);
        wizard.NextCommand.Execute(null);
        wizard.NextCommand.Execute(null);
        Assert.True(wizard.IsData);
        Assert.NotEqual("", wizard.Message);
        wizard.SourcePath = data;
        wizard.NextCommand.Execute(null);
        Assert.Equal(("text", "label"), (wizard.TextColumn, wizard.LabelColumn));
        Assert.True(wizard.IsTrain);
        await wizard.TrainCommand.ExecuteAsync(null);
        wizard.Step = 3;
        wizard.TryText = "great phone";
        await wizard.TryCommand.ExecuteAsync(null);
        Assert.Contains("good", wizard.Answer);
        wizard.Name = "Opinion";
        wizard.AddToProjectCommand.Execute(null);
        Settle();
        Assert.Equal("Opinion", workspace.Store.Models(project.Id).Single().Name);
        Assert.True(File.Exists(Path.Combine(project.Folder, "src/Sample.Models/Opinion.cs")), wizard.Message);
        window.Close();
    });

    [Fact]
    public Task Projects_are_managed_from_their_page() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Shop");
        var (window, model) = Open(workspace);
        var file = Path.Combine(workspace.Folder, "shop.softmaker");
        var (answer, sure) = ((string?)null, false);
        model.Dialogs.AskText = (_, proposed) => Task.FromResult<string?>(answer ?? proposed);
        model.Dialogs.Confirm = _ => Task.FromResult(sure);
        model.Dialogs.ChooseExport = _ => Task.FromResult<string?>(file);
        model.Dialogs.ChooseImport = () => Task.FromResult<string?>(file);
        model.ShowProjectsCommand.Execute(null);
        Settle();
        var page = Assert.IsType<ProjectsViewModel>(model.Page);
        var row = window.GetVisualDescendants().OfType<ListBox>().Single(l => l.Name == "ProjectList").GetVisualDescendants().OfType<ListBoxItem>().Single();
        Click(window, row);
        Assert.Equal("Shop", page.Selected?.Project.Name);

        await page.DuplicateCommand.ExecuteAsync(null);
        Assert.Equal(["Shop", "Shop-copy"], page.Rows.Select(r => r.Project.Name));
        Assert.Equal("Shop-copy", page.Selected?.Project.Name);
        Assert.Equal(2, model.Projects.Count);

        answer = "Boutique";
        await page.RenameCommand.ExecuteAsync(null);
        Assert.Equal(["Boutique", "Shop"], model.Projects.Select(p => p.Title));
        await page.ExportCommand.ExecuteAsync(null);
        Assert.True(File.Exists(file), page.Status);
        await page.ImportCommand.ExecuteAsync(null);
        Assert.Contains("already named", page.Status);
        answer = "Third";
        await page.ImportCommand.ExecuteAsync(null);
        Assert.Contains("only if you trust", page.Status);
        Assert.Equal(3, page.Rows.Count);

        page.Search = "third";
        Assert.Equal("Third", page.Rows.Single().Project.Name);
        await page.RemoveCommand.ExecuteAsync(null);
        Assert.Equal(3, workspace.Store.Projects().Count);
        sure = true;
        var folder = page.Selected!.Project.Folder;
        await page.RemoveCommand.ExecuteAsync(null);
        Assert.Equal(2, workspace.Store.Projects().Count);
        Assert.True(Directory.Exists(folder));
        Assert.False(page.HasSelection);

        page.Search = "";
        page.Selected = page.Rows.Single(r => r.Project.Id == project.Id);
        page.OpenCommand.Execute(null);
        Assert.Equal(project.Id, Assert.IsType<WorkspaceViewModel>(model.Page).Project.Id);
        window.Close();
    });

    [Fact]
    public Task An_example_is_imported_and_opened() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var (window, model) = Open(workspace);
        model.ShowExamplesCommand.Execute(null);
        Settle();
        var page = Assert.IsType<ExamplesViewModel>(model.Page);
        Assert.Equal(PackageService.Examples().Count, page.Items.Count);
        page.Category = "Working programs";
        Assert.All(page.Items, e => Assert.True(e.HasCode));
        page.Category = "Finance";
        page.Search = "java";
        Settle();
        Assert.Equal(("BankApi", "BankApi"), (page.Items.Single().Name, page.Name));
        page.ParentFolder = Path.Combine(workspace.Folder, "projects");
        page.Name = "not valid!";
        await page.ImportCommand.ExecuteAsync(null);
        Assert.NotEqual("", page.Status);
        Assert.Same(page, model.Page);
        page.Name = "MyBank";
        await page.ImportCommand.ExecuteAsync(null);
        Settle();
        var opened = Assert.IsType<WorkspaceViewModel>(model.Page);
        Assert.Equal(("MyBank", "EXAMPLES"), (opened.Project.Name, opened.Project.GroupName));
        Assert.Contains("CLAUDE CODE", opened.Status);
        window.Close();
    });

    /// <summary>Without a .csproj, the commands end at once with an error: the page must show it and offer to correct it.</summary>
    [Fact]
    public Task A_program_that_fails_can_be_given_to_Claude() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Shop");
        File.Delete(Path.Combine(project.Folder, "src/Shop/Shop.csproj"));
        var (window, model) = Open(workspace);
        model.SelectedProject = model.Projects.Single();
        var page = (WorkspaceViewModel)model.Page!;
        page.Stage = Stage.Run;
        Settle();
        Assert.Contains("dotnet run --project src/Shop", page.RunHint);
        var run = page.RunCommand.ExecuteAsync(null);
        Assert.True(page.IsBusy);
        // The page of a program that runs stays open.
        model.ShowProjectsCommand.Execute(null);
        Assert.Same(page, model.Page);
        Assert.Contains("STOP", page.Status);
        await run;
        Assert.True(page.HasFailed);
        Assert.Contains("> dotnet run", page.RunOutput);
        await page.FinishCommand.ExecuteAsync(null);
        Assert.Contains("A test fails", page.RunOutput);
        Assert.Empty(workspace.Store.Apps());
        page.PromptFixCommand.Execute(null);
        Assert.Equal(Stage.Claude, page.Stage);
        Assert.Contains("A test fails", page.Prompt);
        window.Close();
    });

    [Fact]
    public Task Applications_are_managed_from_their_page() => RunAsync(async () =>
    {
        using var workspace = new TemporaryWorkspace();
        var project = await workspace.CreateAsync("Shop");
        var (window, model) = Open(workspace);
        model.ShowApplicationsCommand.Execute(null);
        Assert.True(Assert.IsType<ApplicationsViewModel>(model.Page).IsEmpty);
        workspace.Store.Add(new SoftApp { ProjectId = project.Id, Version = "1.2", Notes = "First version", Program = "Shop.exe" });
        model.ShowApplicationsCommand.Execute(null);
        Settle();
        var page = (ApplicationsViewModel)model.Page!;
        Assert.Equal(("Shop  1.2", "First version"), (page.Selected?.Title, page.Selected?.Description));
        page.LaunchCommand.Execute(null);
        Assert.Contains("Finalize the project again", page.Status);
        page.UpdateCommand.Execute(null);
        Assert.Equal(("1.2", Stage.Run), (((WorkspaceViewModel)model.Page!).Version, ((WorkspaceViewModel)model.Page!).Stage));

        model.ShowApplicationsCommand.Execute(null);
        page = (ApplicationsViewModel)model.Page!;
        model.Dialogs.Confirm = _ => Task.FromResult(true);
        await page.RemoveCommand.ExecuteAsync(null);
        Assert.True(page.IsEmpty);
        Assert.Single(workspace.Store.Projects());
        window.Close();
    });

    private static void Click(Window window, Control control)
    {
        var point = control.TranslatePoint(new Point(20, 10), window)!.Value;
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Settle();
    }

    private static Task RunAsync(Func<Task> test) => Session.Dispatch(async () =>
    {
        await test();
        return true;
    }, CancellationToken.None);

    private static (MainWindow, MainViewModel) Open(TemporaryWorkspace workspace)
    {
        // The interface tests exercise the full version: a license in the workspace folder.
        var license = new LicenseService(workspace.Folder);
        license.Activate("MSM-0000000000000000");
        license.AcceptLegal();
        var model = new MainViewModel(workspace.Store, [], license);
        var window = new MainWindow { DataContext = model };
        window.Show();
        Settle();
        return (window, model);
    }

    private static void Settle()
    {
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private static Point Center(ScreenControl c) => new(24 + c.X + c.Width / 2, 52 + c.Y + c.Height / 2);
    private static Point Out(ScreenControl c) => new(24 + c.X + c.Width, 52 + c.Y + c.Height / 2);

    private static void DragFromPalette(Window window, string kind, Control target, Point position)
    {
        var list = window.GetVisualDescendants().OfType<ListBox>().Single(l => l.Name == "PaletteList");
        list.ScrollIntoView(list.Items.Cast<PaletteItem>().First(i => i.Kind == kind));
        Settle();
        var item = list.GetVisualDescendants().OfType<ListBoxItem>().First(i => (i.DataContext as PaletteItem)?.Kind == kind);
        Drag(window, item.TranslatePoint(new Point(20, 10), window)!.Value, target.TranslatePoint(position, window)!.Value);
    }

    private static void Drag(Window window, Control surface, Point from, Point to) =>
        Drag(window, surface.TranslatePoint(from, window)!.Value, surface.TranslatePoint(to, window)!.Value);

    private static void Drag(Window window, Point from, Point to)
    {
        window.MouseMove(from);
        window.MouseDown(from, MouseButton.Left);
        window.MouseMove(from + (to - from) / 2);
        window.MouseMove(to);
        window.MouseUp(to, MouseButton.Left);
        Settle();
    }
}
