namespace MCPSoftMaker.Core;

/// <summary>The rules for changing a design, shared by the interface and the MCP server.</summary>
public sealed class DesignService(MetadataStore store)
{
    public MetadataStore Store { get; } = store;

    /// <summary>A locked workspace keeps its design until the user unlocks it.</summary>
    public void EnsureUnlocked(long projectId)
    {
        if (Store.Find<SoftProject>(projectId) is { Locked: true } project)
        {
            throw new InvalidOperationException($"The workspace {project.Name} is locked. Unlock it first.");
        }
    }

    public Screen AddScreen(SoftProject project, string kind, string? name = null, string notes = "")
    {
        EnsureUnlocked(project.Id);
        var kinds = Catalog.ScreenKinds(project.Type);
        kind = kinds.FirstOrDefault(x => x.Equals(kind, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Screen kinds of this project: {string.Join(", ", kinds)}.");
        var screens = Store.Screens(project.Id);
        var screen = new Screen
        {
            ProjectId = project.Id,
            Kind = kind,
            Name = Available(name, kind.Replace(" ", ""), screens.Select(x => x.Name)),
            Notes = notes,
            Width = project.Type == ProjectType.Mobile ? 390 : kind is "Dialog" ? 480 : 800,
            Height = project.Type == ProjectType.Mobile ? 780 : kind is "Dialog" ? 320 : 500,
            MapX = 40 + screens.Count % 4 * 220,
            MapY = 40 + screens.Count / 4 * 120
        };
        return Store.Add(screen);
    }

    public ScreenControl AddControl(
        SoftProject project, Screen screen, string kind, double x, double y, string? name = null, string? text = null,
        double width = 0, double height = 0, string notes = "")
    {
        EnsureUnlocked(project.Id);
        var kinds = Catalog.ControlsFor(project.Type);
        var info = kinds.FirstOrDefault(k => k.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException(
                $"Control kinds of this project: {string.Join(", ", kinds.Select(k => k.Kind))}.");
        var control = new ScreenControl
        {
            ScreenId = screen.Id,
            Kind = info.Kind,
            Name = Available(name, info.Kind, Store.Controls(screen.Id).Select(c => c.Name)),
            Text = text ?? info.DefaultText,
            X = x,
            Y = y,
            Width = width > 0 ? width : info.Width,
            Height = height > 0 ? height : info.Height,
            Notes = notes
        };
        KeepInside(screen, control);
        return Store.Add(control);
    }

    public static void KeepInside(Screen screen, ScreenControl control)
    {
        control.Width = Math.Clamp(control.Width, 16, screen.Width);
        control.Height = Math.Clamp(control.Height, 16, screen.Height);
        control.X = Math.Clamp(control.X, 0, screen.Width - control.Width);
        control.Y = Math.Clamp(control.Y, 0, screen.Height - control.Height);
    }

    public ScreenLink LinkScreens(SoftProject project, Screen from, Screen to, ScreenControl? trigger = null, string label = "")
    {
        EnsureUnlocked(project.Id);
        if (from.Id == to.Id)
        {
            throw new InvalidOperationException("A screen cannot be linked to itself.");
        }
        return Store.ScreenLinks(project.Id).FirstOrDefault(
                x => x.FromScreenId == from.Id && x.ToScreenId == to.Id && x.ControlId == trigger?.Id)
            ?? Store.Add(new ScreenLink
            {
                ProjectId = project.Id, FromScreenId = from.Id, ToScreenId = to.Id, ControlId = trigger?.Id, Label = label
            });
    }

    public SoftFunction AddFunction(SoftProject project, string? name = null, string notes = "")
    {
        EnsureUnlocked(project.Id);
        return Store.Add(new SoftFunction
        {
            ProjectId = project.Id,
            Name = Available(name, "Function", Store.Functions(project.Id).Select(x => x.Name)),
            Notes = notes
        });
    }

    public FunctionNode AddNode(SoftFunction function, string kind, double x, double y, string target = "", string detail = "")
    {
        EnsureUnlocked(function.ProjectId);
        var info = Catalog.Nodes.FirstOrDefault(n => n.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Step kinds: {string.Join(", ", Catalog.Nodes.Select(n => n.Kind))}.");
        return Store.Add(new FunctionNode
        {
            FunctionId = function.Id, Kind = info.Kind, Target = target, Detail = detail,
            X = Math.Max(0, x), Y = Math.Max(0, y)
        });
    }

    public NodeLink? LinkNodes(SoftFunction function, FunctionNode from, FunctionNode to, string label = "")
    {
        EnsureUnlocked(function.ProjectId);
        if (from.Id == to.Id || Store.NodeLinks(function.Id).Any(x => x.FromNodeId == from.Id && x.ToNodeId == to.Id))
        {
            return null;
        }
        return Store.Add(new NodeLink { FunctionId = function.Id, FromNodeId = from.Id, ToNodeId = to.Id, Label = label });
    }

    /// <summary>Plugs a control into another one: creates the function that connects them.</summary>
    public SoftFunction ConnectControls(SoftProject project, ScreenControl from, ScreenControl to)
    {
        var prefix = $"{from.Name}To{to.Name}";
        var names = Store.Functions(project.Id).Select(x => x.Name).ToArray();
        var function = AddFunction(project,
            names.Contains(prefix, StringComparer.OrdinalIgnoreCase) ? Names.Unique(prefix, names) : prefix);
        var first = AddNode(function, "Event", 40, 60, $"control:{from.Id}", Catalog.Control(from.Kind).Event);
        var second = AddNode(function, "Set value", 300, 60, $"control:{to.Id}");
        LinkNodes(function, first, second);
        return function;
    }

    public DataSource AddDataSource(SoftProject project, string kind, string? name = null, string tables = "")
    {
        EnsureUnlocked(project.Id);
        kind = Catalog.StorageKinds.FirstOrDefault(x => x.Equals(kind, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Storage kinds: {string.Join(", ", Catalog.StorageKinds)}.");
        DataFiles.Parse(tables);
        name = Available(name, "Data", Store.DataSources(project.Id).Select(x => x.Name));
        return Store.Add(new DataSource
        {
            ProjectId = project.Id, Kind = kind, Name = name, Tables = tables,
            Location = DataFiles.DefaultLocation(kind, name)
        });
    }

    /// <summary>The readable name of every object that a step can use, by target.</summary>
    public static IReadOnlyDictionary<string, string> TargetNames(
        IReadOnlyList<Screen> screens, IEnumerable<ScreenControl> controls, IEnumerable<DataSource> sources, IEnumerable<AiModel> models)
    {
        var names = screens.ToDictionary(s => $"screen:{s.Id}", s => s.Name);
        foreach (var control in controls) names[$"control:{control.Id}"] = $"{names[$"screen:{control.ScreenId}"]}.{control.Name}";
        foreach (var source in sources) names[$"data:{source.Id}"] = source.Name;
        foreach (var model in models) names[$"model:{model.Id}"] = model.Name;
        return names;
    }

    public static string DescribeTarget(IReadOnlyDictionary<string, string> names, string target) =>
        target.Length == 0 ? "" : names.GetValueOrDefault(target, "(deleted object)");

    private static string Available(string? name, string prefix, IEnumerable<string> existing)
    {
        var names = existing.ToArray();
        if (string.IsNullOrWhiteSpace(name))
        {
            return Names.Unique(prefix, names);
        }
        name = Names.Item(name);
        return names.Contains(name, StringComparer.OrdinalIgnoreCase)
            ? throw new InvalidOperationException($"The name \"{name}\" is already used.")
            : name;
    }
}
