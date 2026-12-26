using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public class DomainTests
{
    public static IEnumerable<object[]> Cases =>
        from domain in DomainService.Domains from framework in new[] { "avalonia", "flask", "expo", "minimalapi" } select new object[] { domain.Name, framework };

    [Theory, MemberData(nameof(Cases))]
    public async Task Ready_made_screens_suit_every_type_of_project(string domain, string id)
    {
        using var workspace = new TemporaryWorkspace();
        var framework = Catalog.Framework(id);
        var created = await workspace.Projects.CreateAsync(workspace.Options("Sample", id, framework.Type, framework.Language));
        var service = new DomainService(workspace.Design);
        var first = service.AddScreens(created.Project, domain);
        var (screens, functions) = (workspace.Store.Screens(created.Project.Id), workspace.Store.Functions(created.Project.Id));
        foreach (var screen in screens)
        {
            var controls = workspace.Store.Controls(screen.Id);
            foreach (var control in controls)
            {
                Assert.InRange(control.X + control.Width, 0, screen.Width);
                Assert.InRange(control.Y + control.Height, 0, screen.Height);
                Assert.DoesNotContain(controls, other => other.Id != control.Id && other.X < control.X + control.Width && control.X < other.X + other.Width
                                                         && other.Y < control.Y + control.Height && control.Y < other.Y + other.Height);
            }
        }
        if (framework.Type != ProjectType.WebApi)
        {
            var definition = DomainService.Find(domain);
            Assert.Equal(definition.Functions.Length, functions.Count);
            foreach (var function in functions)
            {
                // Every step that names a plug or a screen has found it.
                var steps = definition.Functions.Single(f => f.Name == function.Name).Steps;
                Assert.Equal(steps.Count(s => s.Target.Length > 0) + 1, workspace.Store.Nodes(function.Id).Count(n => n.Target.Length > 0));
            }
        }

        // A second time changes nothing.
        Assert.Equal(first.Id, service.AddScreens(created.Project, domain).Id);
        Assert.Equal((screens.Count, functions.Count), (workspace.Store.Screens(created.Project.Id).Count, workspace.Store.Functions(created.Project.Id).Count));
    }

    [Fact]
    public async Task The_design_explains_the_plugs_and_their_rules()
    {
        using var workspace = new TemporaryWorkspace();
        var created = await workspace.Projects.CreateAsync(workspace.Options("Sample", "kivy", ProjectType.Mobile, "python") with
        {
            Domains = [DomainService.Media, DomainService.Game], Agents = [AgentService.Examples[0]], Navigation = NavigationMode.BottomTabs
        });
        var text = File.ReadAllText(Path.Combine(created.Project.Folder, DesignDocument.RelativePath));
        foreach (var expected in new[] { "- Timeline: Video and audio tracks", "- Games: Separate the rules", "- Mobile: Ask for a permission", "HomeTab (Tab, 390 x 780)", "POST /api/agents/Assistant/run" }) Assert.Contains(expected, text);
        // The agent, and its key, stay on the server.
        Assert.DoesNotContain("await Sample.Agents", text);
        Assert.True(ModelProject.HasServer(created.Project));
        await Assert.ThrowsAsync<InvalidOperationException>(() => workspace.Projects.CreateAsync(workspace.Options("Other", "wpf", ProjectType.Gui) with { Domains = ["Cooking"] }));
        Assert.False(Directory.Exists(Path.Combine(workspace.Folder, "projects", "Other")));
    }

    [Fact]
    public void The_catalog_is_consistent()
    {
        foreach (var type in Enum.GetValues<ProjectType>())
        {
            var kinds = Catalog.ControlsFor(type).Select(c => c.Kind).ToArray();
            Assert.Equal(kinds.Length, kinds.Distinct().Count());
            Assert.All(kinds, k => Assert.Equal(k, Catalog.Control(k).Kind));
        }
        // Every language can build a desktop application; a phone application needs a language that targets phones.
        Assert.All(Catalog.Languages, l => Assert.NotEmpty(Catalog.FrameworksFor(l.Id, ProjectType.Gui)));
        // Every kind of project can be built by at least one language.
        Assert.All(Enum.GetValues<ProjectType>(), t => Assert.Contains(Catalog.Languages, l => Catalog.FrameworksFor(l.Id, t).Count > 0));
        Assert.Equal(Catalog.Nodes.Count, Catalog.Nodes.Select(n => n.Kind).Distinct().Count());
        Assert.DoesNotContain(Catalog.NodesFor(ProjectType.Gui), n => n.Category == "Mobile");
        foreach (var category in new[] { "Science", "Administration", "Finance", "Video and audio", "Games" })
        {
            Assert.Contains(Catalog.ControlsFor(ProjectType.Gui), c => c.Category == category);
            Assert.Contains(Catalog.Nodes, n => n.Category == category);
            Assert.Contains(category, DomainService.Rules.Keys);
        }
    }
}
