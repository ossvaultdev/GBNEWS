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
public class InterfaceTests
{
    private static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(HeadlessApp));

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

    private static Task RunAsync(Func<Task> test) => Session.Dispatch(async () =>
    {
        await test();
        return true;
    }, CancellationToken.None);

    private static (MainWindow, MainViewModel) Open(TemporaryWorkspace workspace)
    {
        var model = new MainViewModel(workspace.Store, []);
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
