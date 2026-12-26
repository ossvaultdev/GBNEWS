using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Controls;
using MCPSoftMaker.Core;
using static MCPSoftMaker.Languages.Translator;

namespace MCPSoftMaker.ViewModels;

public enum Stage { Design, Links, Functions, Data, Models, Agents, Tools, Claude, Run }

public sealed partial class TreeItem(string title, object? entity, string key) : ObservableObject
{
    [ObservableProperty] public partial string Title { get; set; } = title;
    public object? Entity { get; set; } = entity;
    public string Key { get; } = key;
    public ObservableCollection<TreeItem> Children { get; } = [];
    [ObservableProperty] public partial bool IsExpanded { get; set; } = true;
}

/// <summary>Something that can be dragged from the palette onto the drawing area.</summary>
public sealed record PaletteItem(string Title, string Subtitle, string Kind, string Target = "")
{
    /// <summary>A small glyph that describes the kind, or null to show the label alone.</summary>
    public Avalonia.Media.StreamGeometry? Icon => Iconography.For(Kind);
}

public sealed record PlugEntry(ScreenControl Control, string Text);

public sealed partial class WorkspaceViewModel : ObservableObject, IPage
{
    private const string AllCategories = "All plugs", ProjectObjects = "Objects of the project";
    private IReadOnlyList<AiModel> _agents = [];
    private readonly DesignService _design;
    private readonly ProjectService _projects;
    private readonly IReadOnlyList<EditorInfo> _editors;
    private readonly Func<string, Task<bool>> _confirm;
    private readonly Action _projectChanged;
    private readonly AppService _apps;
    private readonly LicenseService _license;
    private readonly OutputBuffer _claudeOutput, _runOutput;

    private CancellationTokenSource? _cancellation;
    private bool _loading;
    private object? _selection;
    private long? _screenId;
    private long? _functionId;
    private ClaudeRequest? _running;
    private IReadOnlyList<Screen> _screens = [];
    private ILookup<long, ScreenControl> _controls = Array.Empty<ScreenControl>().ToLookup(c => c.ScreenId);
    private IReadOnlyDictionary<string, string> _targets = new Dictionary<string, string>();

    public WorkspaceViewModel(
        SoftProject project, int number, DesignService design, ProjectService projects,
        IReadOnlyList<EditorInfo> editors, Func<string, Task<bool>> confirm, Action projectChanged, AppService apps,
        LicenseService license)
    {
        Project = project;
        Number = number.ToString("000", CultureInfo.InvariantCulture);
        _design = design;
        _projects = projects;
        _editors = editors;
        _confirm = confirm;
        _projectChanged = projectChanged;
        _apps = apps;
        _license = license;
        _claudeOutput = new OutputBuffer(text => Output = text);
        _runOutput = new OutputBuffer(text => RunOutput = text);
        RunTargets = RunService.Targets(project);
        RunTarget = RunTargets[0];
        Models = new ModelsViewModel(this, new ModelService(design), WorkAsync);
        Agents = new AgentsViewModel(project, new AgentService(design), confirm, agent =>
        {
            Select(agent, null);
            DesignDocument.Write(design, Project);
        });
        ClaudeTools = new ClaudeToolsViewModel(project, () => _design.EnsureUnlocked(project.Id), confirm);
        Status = Directory.Exists(project.Folder)
            ? "Drag a plug from the palette onto the screen. Drag from an orange point to a control to link them."
            : $"The folder {project.Folder} no longer exists.";
        Reload();
    }

    private MetadataStore Store => _design.Store;

    /// <summary>Raised when the drawing areas must be drawn again.</summary>
    public event Action? SurfacesChanged;

    [ObservableProperty] public partial SoftProject Project { get; private set; }
    public string Number { get; }
    public string Summary => $"{T(Catalog.Describe(Project.Type))}  |  {T(Catalog.Framework(Project.Framework).Display)}  |  {Project.Folder}";
    public string LockText => Project.Locked ? "UNLOCK" : "LOCK";

    /// <summary>The wizard of the MODELS stage.</summary>
    public ModelsViewModel Models { get; }
    public AgentsViewModel Agents { get; }
    public ClaudeToolsViewModel ClaudeTools { get; }

    public ObservableCollection<TreeItem> Tree { get; } = [];
    public ObservableCollection<PropertyField> Fields { get; } = [];
    public ObservableCollection<PaletteItem> Palette { get; } = [];
    public ObservableCollection<PlugEntry> Plugs { get; } = [];
    public ObservableCollection<DataSource> DataSources { get; } = [];
    public ObservableCollection<ClaudeRequest> Requests { get; } = [];
    public IReadOnlyList<string> Categories { get; private set; } = [AllCategories];

    [ObservableProperty] public partial Stage Stage { get; set; }
    [ObservableProperty] public partial TreeItem? SelectedTreeItem { get; set; }
    [ObservableProperty] public partial PlugEntry? SelectedPlug { get; set; }
    [ObservableProperty] public partial DataSource? SelectedDataSource { get; set; }
    [ObservableProperty] public partial ClaudeRequest? SelectedRequest { get; set; }
    [ObservableProperty] public partial string Category { get; set; } = AllCategories;
    [ObservableProperty] public partial string PropertiesTitle { get; set; } = "";
    [ObservableProperty] public partial string Status { get; set; }
    [ObservableProperty] public partial string Prompt { get; set; } = "";
    [ObservableProperty] public partial string Output { get; set; } = "";
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GenerateCommand))]
    [NotifyPropertyChangedFor(nameof(CanGenerate))]
    [NotifyCanExecuteChangedFor(nameof(SynchronizeCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    [NotifyCanExecuteChangedFor(nameof(RunCommand))]
    [NotifyCanExecuteChangedFor(nameof(TestCommand))]
    [NotifyCanExecuteChangedFor(nameof(FinishCommand))]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    public partial bool IsBusy { get; set; }

    public int StageIndex
    {
        get => (int)Stage;
        set { if (value >= 0) Stage = (Stage)value; }
    }

    public bool IsDesign => Stage == Stage.Design;
    public bool IsLinks => Stage == Stage.Links;
    public bool IsFunctions => Stage == Stage.Functions;
    public bool IsData => Stage == Stage.Data;
    public bool IsModels => Stage == Stage.Models;
    public bool IsAgents => Stage == Stage.Agents;
    public bool IsTools => Stage == Stage.Tools;
    public bool IsClaude => Stage == Stage.Claude;
    public bool IsRun => Stage == Stage.Run;
    public bool IsIdle => !IsBusy;
    /// <summary>True when Claude Code is installed. When it is not, MCPSoftMaker still designs, scaffolds, runs, exports and imports.</summary>
    public bool ClaudeAvailable => ClaudeService.Available;
    public bool ClaudeMissing => !ClaudeAvailable;
    public bool CanGenerate => IsIdle && ClaudeAvailable;
    public bool HasCategories => Stage is Stage.Design or Stage.Functions;
    public bool HasPalette => Stage is not (Stage.Models or Stage.Agents or Stage.Tools or Stage.Claude or Stage.Run);

    public Screen? CurrentScreen { get; private set; }
    public IReadOnlyList<ScreenControl> CurrentControls { get; private set; } = [];
    public IReadOnlyList<(long, long)> CurrentWires { get; private set; } = [];
    public IReadOnlyList<GraphNode> MapNodes { get; private set; } = [];
    public IReadOnlyList<GraphEdge> MapEdges { get; private set; } = [];
    public SoftFunction? CurrentFunction { get; private set; }
    public IReadOnlyList<GraphNode> StepNodes { get; private set; } = [];
    public IReadOnlyList<GraphEdge> StepEdges { get; private set; } = [];
    public string StageTitle => Stage switch
    {
        Stage.Design => CurrentScreen is null ? "No screen: open LINKS and drag one onto the map." : $"DESIGN - {CurrentScreen.Name}",
        Stage.Links => "LINKS - map of the screens",
        Stage.Functions => CurrentFunction is null ? "No function: click NEW FUNCTION or drag a step." : $"FUNCTION - {CurrentFunction.Name}",
        Stage.Data => "DATA - databases and files",
        Stage.Models => "MODELS - create or use a language model",
        Stage.Agents => "AGENTS - AI agents that work in your program",
        Stage.Tools => "CLAUDE TOOLS - skills, sub-agents, hooks and MCP servers of the project",
        Stage.Run => "RUN - start, test and finalize the program",
        _ => "CLAUDE CODE - describe what the program must do"
    };

    public long? SelectedId<T>() where T : class, IEntity => (_selection as T)?.Id;

    partial void OnStageChanged(Stage value)
    {
        OnPropertyChanged(nameof(StageIndex));
        foreach (var name in new[] { nameof(IsDesign), nameof(IsLinks), nameof(IsFunctions), nameof(IsData), nameof(IsModels), nameof(IsAgents), nameof(IsTools), nameof(IsClaude), nameof(IsRun), nameof(HasPalette), nameof(HasCategories), nameof(StageTitle) })
        {
            OnPropertyChanged(name);
        }
        if (value == Stage.Tools) ClaudeTools.Load();
        if (value == Stage.Run) LoadRun();
        if (value == Stage.Agents) Agents.Load(_selection as AiModel);
        if (value == Stage.Claude && ClaudeMissing)
        {
            Status = "Claude Code is not installed. You can still queue a request for later, edit the code in your editor, run and export. Install Claude Code, or its editor extension, to let MCPSoftMaker write the program for you.";
        }
        LoadPalette();
        SurfacesChanged?.Invoke();
    }

    partial void OnCategoryChanged(string value)
    {
        if (!_loading) LoadPalette();
    }

    partial void OnSelectedTreeItemChanged(TreeItem? value)
    {
        if (_loading || value?.Entity is null) return;
        Select(value.Entity, value.Entity switch
        {
            Screen or ScreenControl => Stage.Design,
            ScreenLink => Stage.Links,
            SoftFunction or FunctionNode => Stage.Functions,
            DataSource => Stage.Data,
            AiModel x => AgentService.IsAgent(x) ? Stage.Agents : Stage.Models,
            _ => null
        });
    }

    partial void OnSelectedPlugChanged(PlugEntry? value)
    {
        if (!_loading && value is not null) Select(value.Control, Stage.Design);
    }

    partial void OnSelectedDataSourceChanged(DataSource? value)
    {
        if (!_loading && value is not null) Select(value, null);
    }

    partial void OnSelectedRequestChanged(ClaudeRequest? value)
    {
        if (!_loading && !IsBusy && value is not null)
        {
            Output = $"[{T($"{value.Status}")}] {value.Prompt}{Environment.NewLine}{Environment.NewLine}{value.Result}";
        }
    }

    // -------------------------------------------------------- Selection

    /// <summary>Selects an object everywhere: tree, drawing area, plug list and properties.</summary>
    public void Select(object? entity, Stage? stage)
    {
        _selection = entity;
        switch (entity)
        {
            case Screen screen: _screenId = screen.Id; break;
            case ScreenControl control: _screenId = control.ScreenId; break;
            case SoftFunction function: _functionId = function.Id; break;
            case FunctionNode node: _functionId = node.FunctionId; break;
            case NodeLink link: _functionId = link.FunctionId; break;
        }
        Reload();
        if (stage.HasValue) Stage = stage.Value;
    }

    /// <summary>Reads the whole workspace again and keeps the selection.</summary>
    public void Reload()
    {
        if (Store.Find<SoftProject>(Project.Id) is not { } project) return;
        _loading = true;
        Project = project;
        OnPropertyChanged(nameof(Summary));
        OnPropertyChanged(nameof(LockText));

        var (screens, allControls, links, functions, allNodes, allNodeLinks, sources, models, requests) = Store.Read(() => (
            Store.Screens(project.Id), Store.ProjectControls(project.Id), Store.ScreenLinks(project.Id),
            Store.Functions(project.Id), Store.ProjectNodes(project.Id), Store.ProjectNodeLinks(project.Id),
            Store.DataSources(project.Id), Store.Models(project.Id), Store.Requests(project.Id)));
        var controls = allControls.ToLookup(c => c.ScreenId);
        var nodes = allNodes.ToLookup(n => n.FunctionId);
        (_screens, _controls, _targets) = (screens, controls, DesignService.TargetNames(screens, allControls, sources, models));

        // The selected object is replaced by its current version, or forgotten when it was deleted.
        _selection = _selection switch
        {
            Screen x => (object?)screens.FirstOrDefault(s => s.Id == x.Id),
            ScreenControl x => allControls.FirstOrDefault(c => c.Id == x.Id),
            ScreenLink x => links.FirstOrDefault(l => l.Id == x.Id),
            SoftFunction x => functions.FirstOrDefault(f => f.Id == x.Id),
            FunctionNode x => allNodes.FirstOrDefault(n => n.Id == x.Id),
            NodeLink x => allNodeLinks.FirstOrDefault(l => l.Id == x.Id),
            DataSource x => sources.FirstOrDefault(d => d.Id == x.Id),
            AiModel x => models.FirstOrDefault(m => m.Id == x.Id),
            _ => null
        } ?? project;

        CurrentScreen = screens.FirstOrDefault(s => s.Id == _screenId) ?? screens.FirstOrDefault();
        CurrentControls = CurrentScreen is null ? [] : controls[CurrentScreen.Id].ToArray();
        CurrentFunction = functions.FirstOrDefault(f => f.Id == _functionId) ?? functions.FirstOrDefault();

        MapNodes = screens.Select(s => new GraphNode
        {
            Id = s.Id, Title = s.Name, Subtitle = T("{0}, {1} plugs", T(s.Kind), controls[s.Id].Count()), X = s.MapX, Y = s.MapY
        }).ToArray();
        MapEdges = links.Select(l => new GraphEdge(l.Id, l.FromScreenId, l.ToScreenId, LinkText(l))).ToArray();
        StepNodes = CurrentFunction is null ? [] : nodes[CurrentFunction.Id].Select(n => new GraphNode
        {
            Id = n.Id, Title = T(n.Kind), Subtitle = StepText(n), X = n.X, Y = n.Y,
            Color = n.Kind switch { "Event" => "#E07A1F", "Condition" or "Loop" => "#7A5195", "Instruction" => "#8C2525", _ => "#2A9D8F" }
        }).ToArray();
        StepEdges = CurrentFunction is null ? [] : allNodeLinks.Where(l => l.FunctionId == CurrentFunction.Id)
            .Select(l => new GraphEdge(l.Id, l.FromNodeId, l.ToNodeId, l.Label)).ToArray();

        // A wire between two controls exists when a function goes from the first one to the second one.
        var controlOfNode = allNodes.ToDictionary(n => n.Id, ControlOf);
        CurrentWires = allNodeLinks.Select(l => (From: controlOfNode[l.FromNodeId], To: controlOfNode[l.ToNodeId]))
            .Where(w => w is { From: not null, To: not null })
            .Select(w => (w.From!.Value, w.To!.Value)).Distinct().ToArray();

        LoadTree();
        Replace(Plugs, CurrentControls.Select(c => new PlugEntry(c, $"{Plug(c.Kind).ToUpperInvariant()}: {c.Name}")));
        SelectedPlug = Plugs.FirstOrDefault(p => p.Control == _selection);
        Replace(DataSources, sources);
        SelectedDataSource = _selection as DataSource;
        _agents = models.Where(AgentService.IsAgent).ToArray();
        Models.Load(models.Where(m => !AgentService.IsAgent(m)).ToArray(), _selection is AiModel one && !AgentService.IsAgent(one) ? one : null);
        Replace(Requests, requests.Reverse());
        LoadFields();
        _loading = false;
        LoadPalette();
        OnPropertyChanged(nameof(StageTitle));
        SurfacesChanged?.Invoke();

        void LoadTree()
        {

            var root = Item(project.Name, project, "project");
            var screenRoot = Item(T(project.Type == ProjectType.WebApi ? "Resources" : project.Type == ProjectType.WebServer ? "Pages" : "Screens"), null, "screens");
            foreach (var screen in screens)
            {
                var item = Item($"{screen.Name}  ({T(screen.Kind)})", screen, $"screen{screen.Id}");
                foreach (var control in controls[screen.Id])
                {
                    item.Children.Add(Item($"{control.Name}  ({Plug(control.Kind)})", control, $"control{control.Id}"));
                }
                screenRoot.Children.Add(item);
            }
            var linkRoot = Item(T("Links"), null, "links");
            var names = screens.ToDictionary(s => s.Id, s => s.Name);
            foreach (var link in links)
            {
                linkRoot.Children.Add(Item($"{names[link.FromScreenId]} > {names[link.ToScreenId]}", link, $"link{link.Id}"));
            }
            var functionRoot = Item(T("Functions"), null, "functions");
            foreach (var function in functions)
            {
                var item = Item(function.Name, function, $"function{function.Id}");
                foreach (var node in nodes[function.Id])
                {
                    item.Children.Add(Item($"{T(node.Kind)}  {StepText(node)}".TrimEnd(), node, $"node{node.Id}"));
                }
                functionRoot.Children.Add(item);
            }
            var dataRoot = Item(T("Data"), null, "data");
            foreach (var source in sources) dataRoot.Children.Add(Item($"{source.Name}  ({T(source.Kind)})", source, $"source{source.Id}"));
            var modelRoot = Item(T("Models and agents"), null, "models");
            foreach (var model in models) modelRoot.Children.Add(Item($"{model.Name}  ({T(model.Kind)})", model, $"model{model.Id}"));
            foreach (var item in new[] { screenRoot, linkRoot, functionRoot, dataRoot, modelRoot }) root.Children.Add(item);
            // A large project opens with its long branches closed: drawing a thousand lines takes seconds.
            if (screens.Count + allControls.Count + functions.Count + allNodes.Count > 150)
            {
                foreach (var branch in root.Children)
                {
                    branch.IsExpanded = branch.Children.Count <= 50;
                    foreach (var item in branch.Children) item.IsExpanded = false;
                }
            }
            Merge(Tree, [root]);
            SelectInTree();
        }

        static TreeItem Item(string title, object? entity, string key) => new(title, entity, key);
    }

    public void Rewrite()
    {
        Reload();
        OnPropertyChanged(nameof(Summary));
    }

    /// <summary>
    /// Updates the tree in place: only what was added or removed is drawn again, and the tree keeps its
    /// scroll position and its closed branches. Both lists are in the same order, by creation.
    /// </summary>
    private static void Merge(ObservableCollection<TreeItem> current, IReadOnlyList<TreeItem> items)
    {
        var kept = items.Select(i => i.Key).ToHashSet();
        for (var index = current.Count - 1; index >= 0; index--)
        {
            if (!kept.Contains(current[index].Key)) current.RemoveAt(index);
        }
        for (var index = 0; index < items.Count; index++)
        {
            if (index == current.Count || current[index].Key != items[index].Key)
            {
                current.Insert(index, items[index]);
                continue;
            }
            current[index].Title = items[index].Title;
            current[index].Entity = items[index].Entity;
            Merge(current[index].Children, items[index].Children);
        }
    }

    /// <summary>Shows the selection in the tree. The branches that hold it are opened when it changes only.</summary>
    private void SelectInTree()
    {
        var path = _selection is IEntity selected ? Path(Tree, selected) : [];
        var item = path.LastOrDefault();
        if (item == SelectedTreeItem) return;
        foreach (var parent in path.SkipLast(1)) parent.IsExpanded = true;
        SelectedTreeItem = item;

        static IReadOnlyList<TreeItem> Path(IEnumerable<TreeItem> items, IEntity entity)
        {
            foreach (var item in items)
            {
                if (item.Entity is IEntity found && found.GetType() == entity.GetType() && found.Id == entity.Id) return [item];
                if (Path(item.Children, entity) is { Count: > 0 } below) return [item, .. below];
            }
            return [];
        }
    }

    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        var list = items.ToArray();
        target.Clear();
        foreach (var item in list) target.Add(item);
    }

    /// <summary>The verbs of a web API are not words to translate: DELETE is also a button.</summary>
    private static string Plug(string kind) => Catalog.Control(kind).Category == "Endpoint" ? kind : T(kind);

    private static long? ControlOf(FunctionNode node) =>
        node.Target.StartsWith("control:", StringComparison.Ordinal) && long.TryParse(node.Target[8..], out var id) ? id : null;

    private string LinkText(ScreenLink link) =>
        link.Label.Length > 0 ? link.Label
        : link.ControlId is { } id ? _controls[link.FromScreenId].FirstOrDefault(c => c.Id == id)?.Name ?? "" : "";

    private string StepText(FunctionNode node) =>
        string.Join(" ", new[] { DesignService.DescribeTarget(_targets, node.Target), node.Detail }.Where(t => t.Length > 0));

    // ---------------------------------------------------------- Palette

    private void LoadPalette()
    {
        IEnumerable<PaletteItem> items = [];
        IReadOnlyList<string> categories = [AllCategories];
        switch (Stage)
        {
            case Stage.Design:
                var controls = Catalog.ControlsFor(Project.Type);
                categories = [AllCategories, .. controls.Select(c => c.Category).Distinct()];
                items = controls.Where(c => Category == AllCategories || !categories.Contains(Category) || c.Category == Category)
                    .Select(c => new PaletteItem(Plug(c.Kind), T(c.Description.Length > 0 ? c.Description : c.Category), c.Kind));
                break;
            case Stage.Links:
                items = Catalog.ScreenKinds(Project.Type).Select(k => new PaletteItem(T(k), T("New screen"), k));
                break;
            case Stage.Functions:
                var steps = Catalog.NodesFor(Project.Type);
                categories = [AllCategories, .. steps.Select(n => n.Category).Distinct(), ProjectObjects];
                var category = categories.Contains(Category) ? Category : AllCategories;
                items = steps.Where(n => category == AllCategories || n.Category == category).Select(n => new PaletteItem(T(n.Kind), T(n.Description), n.Kind));
                if (category is AllCategories or ProjectObjects) items = items.Concat(Objects().Select(o => new PaletteItem(o.Text, T("Object of the project"), o.Target.Split(':')[0] switch
                    {
                        "control" => "Event", "screen" => "Open screen", "model" => _agents.Any(a => o.Target == $"model:{a.Id}") ? "Run agent" : "Ask model", _ => "Read data"
                    }, o.Target)));
                break;
            case Stage.Data:
                items = Catalog.StorageKinds.Select(k => new PaletteItem(T(k), T(DataFiles.Extension(k) is null ? "Database server" : "File of the project"), k));
                break;
        }
        if (!categories.SequenceEqual(Categories))
        {
            var previous = Category;
            _loading = true;
            Categories = categories;
            OnPropertyChanged(nameof(Categories));
            Category = categories.Contains(previous) ? previous : AllCategories;
            _loading = false;
        }
        var list = items.ToArray();
        if (!list.SequenceEqual(Palette)) Replace(Palette, list);
    }

    private IEnumerable<(string Text, string Target)> Objects()
    {
        foreach (var screen in _screens)
        {
            yield return (screen.Name, $"screen:{screen.Id}");
            foreach (var control in _controls[screen.Id]) yield return ($"{screen.Name}.{control.Name}", $"control:{control.Id}");
        }
        foreach (var source in DataSources) yield return ($"{source.Name} ({T(source.Kind)})", $"data:{source.Id}");
        foreach (var model in Models.Items) yield return ($"{model.Name} ({T(model.Kind)})", $"model:{model.Id}");
        foreach (var agent in _agents) yield return ($"{agent.Name} ({T(agent.Kind)})", $"model:{agent.Id}");
    }

    /// <summary>Adds a palette item where it was dropped.</summary>
    public void Drop(PaletteItem item, Point point) => Change(() =>
    {
        switch (Stage)
        {
            case Stage.Design when CurrentScreen is { } screen:
                var info = Catalog.Control(item.Kind);
                Select(_design.AddControl(Project, screen, item.Kind,
                    point.X - Math.Round(info.Width / 16) * 8, point.Y - Math.Round(info.Height / 16) * 8), null);
                break;
            case Stage.Links:
                var added = _design.AddScreen(Project, item.Kind);
                (added.MapX, added.MapY) = (point.X, point.Y);
                Store.Update(added);
                Select(added, null);
                break;
            case Stage.Functions:
                var function = CurrentFunction ?? _design.AddFunction(Project);
                var target = item.Target;
                var detail = item.Kind == "Event" && target.StartsWith("control:", StringComparison.Ordinal)
                             && Store.Find<ScreenControl>(long.Parse(target[8..], CultureInfo.InvariantCulture)) is { } control
                    ? Catalog.Control(control.Kind).Event : "";
                Select(_design.AddNode(function, item.Kind, point.X, point.Y, target, detail), null);
                break;
            case Stage.Data:
                Select(_design.AddDataSource(Project, item.Kind), null);
                break;
        }
    });

    /// <summary>Adds a palette item without the mouse, at the next free place.</summary>
    public void Add(PaletteItem item)
    {
        var count = Stage switch
        {
            Stage.Design => CurrentControls.Count,
            Stage.Links => MapNodes.Count,
            _ => StepNodes.Count
        };
        Drop(item, Stage == Stage.Design
            ? new Point(160 + count % 6 * 40, 80 + count % 8 * 48)
            : new Point(40 + count % 4 * 220, 40 + count / 4 * 120));
    }

    // ---------------------------------------------------------- Changes

    /// <summary>Applies a change. A refused change is explained and the saved version is shown again.</summary>
    private void Change(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Status = Failures.Explain(exception);
            Reload();
        }
    }

    private void Save<T>(T entity) where T : IEntity
    {
        _design.EnsureUnlocked(Project.Id);
        Store.Update(entity);
        Reload();
    }

    /// <summary>Saves the place and size only: Claude Code may have changed the rest in the meantime.</summary>
    public void SaveControl(ScreenControl control) => Change(() =>
    {
        if (Store.Find<ScreenControl>(control.Id) is not { } saved)
        {
            Reload();
            return;
        }
        (saved.X, saved.Y, saved.Width, saved.Height) = (control.X, control.Y, control.Width, control.Height);
        Save(saved);
    });

    public void SavePosition(GraphNode node) => Change(() =>
    {
        if (Stage == Stage.Links && Store.Find<Screen>(node.Id) is { } screen)
        {
            (screen.MapX, screen.MapY) = (node.X, node.Y);
            Save(screen);
        }
        else if (Stage == Stage.Functions && Store.Find<FunctionNode>(node.Id) is { } step)
        {
            (step.X, step.Y) = (node.X, node.Y);
            Save(step);
        }
    });

    public void SelectNode(GraphNode? node, GraphEdge? edge)
    {
        object? entity = Stage == Stage.Links
            ? node is not null ? Store.Find<Screen>(node.Id) : edge is not null ? Store.Find<ScreenLink>(edge.Id) : null
            : node is not null ? Store.Find<FunctionNode>(node.Id) : edge is not null ? Store.Find<NodeLink>(edge.Id) : CurrentFunction;
        if (entity is IEntity now && _selection is IEntity before && now.GetType() == before.GetType() && now.Id == before.Id) return;
        SelectQuietly(entity);
    }

    /// <summary>Selects without redrawing: the drawing area may be in the middle of a drag.</summary>
    public void SelectQuietly(object? entity)
    {
        _selection = entity ?? Project;
        if (entity is Screen screen) _screenId = screen.Id;
        _loading = true;
        SelectInTree();
        SelectedPlug = Plugs.FirstOrDefault(p => p.Control.Id == (entity as ScreenControl)?.Id);
        LoadFields();
        _loading = false;
    }

    public void ConnectControls(ScreenControl from, ScreenControl to) => Change(() =>
    {
        var function = _design.ConnectControls(Project, from, to);
        Status = $"{from.Name} is linked to {to.Name} by the function {function.Name}. Complete it in FUNCTIONS.";
        Reload();
    });

    public void ConnectNodes(GraphNode from, GraphNode to) => Change(() =>
    {
        if (Stage == Stage.Links)
        {
            Select(_design.LinkScreens(Project, Store.Find<Screen>(from.Id)!, Store.Find<Screen>(to.Id)!), null);
        }
        else if (_design.LinkNodes(CurrentFunction!, Store.Find<FunctionNode>(from.Id)!, Store.Find<FunctionNode>(to.Id)!) is { } link)
        {
            Select(link, null);
        }
    });

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_selection is null or SoftProject) return;
        var selection = _selection;
        if (Project.ConfirmDelete && !await _confirm($"Delete {PropertiesTitle} from the design? The files of the project are not changed."))
        {
            return;
        }
        Change(() =>
        {
            _design.EnsureUnlocked(Project.Id);
            switch (selection)
            {
                case Screen x: Store.Delete(x); break;
                case ScreenControl x: Store.Delete(x); break;
                case ScreenLink x: Store.Delete(x); break;
                case SoftFunction x: Store.Delete(x); break;
                case FunctionNode x: Store.Delete(x); break;
                case NodeLink x: Store.Delete(x); break;
                case DataSource x: Store.Delete(x); break;
                case AiModel x when AgentService.IsAgent(x): new AgentService(_design).Remove(Project, x); break;
                case AiModel x: Store.Delete(x); break;
            }
            _selection = null;
            Reload();
        });
    }

    [RelayCommand]
    private void AddFunction() => Change(() => Select(_design.AddFunction(Project), Stage.Functions));

    public IReadOnlyList<Domain> Domains => DomainService.Domains;

    /// <summary>Adds the ready-made screens of a field of work. The financial ones bring their library.</summary>
    [RelayCommand]
    private void AddDomain(Domain domain) => Change(() =>
    {
        Select(new DomainService(_design).AddScreens(Project, domain.Name), Stage.Design);
        Status = $"{domain.Name}: the screens and functions are in the project. Change them as you like, then ask Claude Code to write the program.";
    });

    [RelayCommand]
    private void ToggleLock() => Change(() =>
    {
        Store.Refresh(Project);
        Project.Locked = !Project.Locked;
        Store.Update(Project);
        Reload();
        _projectChanged();
    });

    [RelayCommand]
    private void CreateDataFile() => Change(() =>
    {
        if (_selection is not DataSource source) throw new InvalidOperationException("Select a data source first.");
        DataFiles.Create(Project.Folder, source);
        Status = $"{source.Location} was created in the project folder.";
    });

    // ------------------------------------------------------- Properties

    private void LoadFields()
    {
        var fields = new List<PropertyField>();
        switch (_selection)
        {
            case SoftProject project:
                PropertiesTitle = T("workspace {0}", project.Name);
                Text("Group", project.GroupName, v => project.GroupName = Required(v), project, _projectChanged);
                Long("Description", project.Description, v => project.Description = v, project);
                Yes("Show grid", project.ShowGrid, v => project.ShowGrid = v, project);
                Yes("Confirm before deleting", project.ConfirmDelete, v => project.ConfirmDelete = v, project);
                Yes("Synchronize after each generation", project.AutoSync, v => project.AutoSync = v, project);
                break;
            case Screen screen:
                PropertiesTitle = T("screen {0}", screen.Name);
                Text("Name", screen.Name, v => screen.Name = Names.Item(v), screen);
                Pick("Kind", screen.Kind, Catalog.ScreenKinds(Project.Type), v => screen.Kind = v, screen);
                Size("Width", screen.Width, 160, 3000, v => screen.Width = v, screen);
                Size("Height", screen.Height, 120, 3000, v => screen.Height = v, screen);
                Long("What it is for", screen.Notes, v => screen.Notes = v, screen);
                break;
            case ScreenControl control:
                PropertiesTitle = $"{Plug(control.Kind)} {control.Name}";
                Text("Name", control.Name, v => control.Name = Names.Item(v), control);
                Text(Project.Type == ProjectType.WebApi ? "Route" : "Text", control.Text, v => control.Text = v, control);
                Size("Left", control.X, 0, 3000, v => control.X = v, control);
                Size("Top", control.Y, 0, 3000, v => control.Y = v, control);
                Size("Width", control.Width, 16, 3000, v => control.Width = v, control);
                Size("Height", control.Height, 16, 3000, v => control.Height = v, control);
                Long("What it does", control.Notes, v => control.Notes = v, control);
                break;
            case ScreenLink link:
                PropertiesTitle = T("link between screens");
                Text("Label", link.Label, v => link.Label = v, link);
                var triggers = Store.Controls(link.FromScreenId);
                Pick("Opened by", triggers.FirstOrDefault(c => c.Id == link.ControlId)?.Name ?? "(not set)",
                    ["(not set)", .. triggers.Select(c => c.Name)],
                    v => link.ControlId = triggers.FirstOrDefault(c => c.Name == v)?.Id, link, name => name);
                break;
            case SoftFunction function:
                PropertiesTitle = T("function {0}", function.Name);
                Text("Name", function.Name, v => function.Name = Names.Item(v), function);
                Long("What it does", function.Notes, v => function.Notes = v, function);
                break;
            case FunctionNode node:
                PropertiesTitle = T("step {0:t}", T(node.Kind));
                Pick("Step", node.Kind, Catalog.Nodes.Select(n => n.Kind).ToArray(), v => node.Kind = v, node);
                var objects = Objects().ToArray();
                Pick("Object", objects.FirstOrDefault(o => o.Target == node.Target).Text ?? "(none)",
                    ["(none)", .. objects.Select(o => o.Text)],
                    v => node.Target = objects.FirstOrDefault(o => o.Text == v).Target ?? "", node, name => name);
                Long("Detail", node.Detail, v => node.Detail = v, node);
                break;
            case NodeLink link:
                PropertiesTitle = T("link between steps");
                Text("Label, such as yes or no", link.Label, v => link.Label = v, link);
                break;
            case DataSource source:
                PropertiesTitle = T("data {0}", source.Name);
                Text("Name", source.Name, v => source.Name = Names.Item(v), source);
                Pick("Kind", source.Kind, Catalog.StorageKinds, v =>
                {
                    // The proposed location follows the kind; one written by the user is kept.
                    if (source.Location == DataFiles.DefaultLocation(source.Kind, source.Name))
                    {
                        source.Location = DataFiles.DefaultLocation(v, source.Name);
                    }
                    source.Kind = v;
                }, source);
                Text(DataFiles.Extension(source.Kind) is null ? "Server and database, without password" : "File in the project",
                    source.Location, v => source.Location = v, source);
                Long("Tables, one per line. Example:\nCustomers: Id integer, Name text", source.Tables, v =>
                {
                    DataFiles.Parse(v);
                    source.Tables = v;
                }, source);
                Long("Notes", source.Notes, v => source.Notes = v, source);
                break;
            case AiModel model:
                PropertiesTitle = $"{T(model.Kind)} {model.Name}";
                Long("What it is for", model.Notes, v => model.Notes = v, model);
                break;
        }
        Replace(Fields, fields);

        void Field<T>(string label, string value, Action<string> set, T entity, IReadOnlyList<string>? options, bool multiline, Action? after, Func<string, string>? show = null)
            where T : class, IEntity, new() =>
            fields.Add(new PropertyField(label, value, text => Change(() =>
            {
                if (entity is not SoftProject) _design.EnsureUnlocked(Project.Id);
                // Only this field changes: the others keep what Claude Code may have written while the user was typing.
                if (!Store.Refresh(entity)) throw new InvalidOperationException("This object was deleted.");
                set(text);
                if (entity is ScreenControl control && Store.Find<Screen>(control.ScreenId) is { } owner)
                {
                    DesignService.KeepInside(owner, control);
                }
                Store.Update(entity);
                if (entity is Screen changed)
                {
                    foreach (var inside in Store.Controls(changed.Id))
                    {
                        var before = (inside.X, inside.Y, inside.Width, inside.Height);
                        DesignService.KeepInside(changed, inside);
                        if (before != (inside.X, inside.Y, inside.Width, inside.Height)) Store.Update(inside);
                    }
                }
                // Rebuilding the list of fields inside its own event would lose the next click.
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    Reload();
                    after?.Invoke();
                });
            }), options, multiline, show ?? Languages.Translator.T));

        void Text<T>(string label, string value, Action<string> set, T entity, Action? after = null) where T : class, IEntity, new() =>
            Field(label, value, set, entity, null, false, after);
        void Long<T>(string label, string value, Action<string> set, T entity) where T : class, IEntity, new() =>
            Field(label, value, set, entity, null, true, null);
        void Pick<T>(string label, string value, IReadOnlyList<string> options, Action<string> set, T entity, Func<string, string>? show = null) where T : class, IEntity, new() =>
            // The names given by the user are never translated, except the first line, which stands for none of them.
            Field(label, value, set, entity, options, false, null, show is null ? null : name => name == options[0] ? Languages.Translator.T(name) : show(name));
        void Yes<T>(string label, bool value, Action<bool> set, T entity) where T : class, IEntity, new() =>
            Field(label, value ? "Yes" : "No", v => set(v == "Yes"), entity, ["Yes", "No"], false, null);
        void Size<T>(string label, double value, double minimum, double maximum, Action<double> set, T entity) where T : class, IEntity, new() =>
            Field(label, value.ToString("0", CultureInfo.InvariantCulture), v => set(
                double.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number >= minimum && number <= maximum
                    ? number
                    : throw new InvalidOperationException($"{label}: enter a whole number from {minimum} to {maximum}.")), entity, null, false, null);

        static string Required(string value) => value.Trim().Length > 0
            ? value.Trim() : throw new InvalidOperationException("This field cannot be empty.");
    }

    // ------------------------------------------------ Project commands

    [RelayCommand]
    private void OpenEditor()
    {
        if ((_editors.FirstOrDefault(e => e.Id == Project.Editor) ?? _editors.FirstOrDefault()) is not { } editor)
        {
            Status = "No editor was found on this computer.";
            return;
        }
        try
        {
            EditorService.Open(editor, Project.Folder);
            Status = $"{editor.Name} is opening.";
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or IOException)
        {
            Status = $"Unable to open {editor.Name}: {exception.Message}";
        }
    }

    [RelayCommand]
    private void OpenFolder()
    {
        if (!Directory.Exists(Project.Folder))
        {
            Status = $"The folder {Project.Folder} no longer exists.";
            return;
        }
        if (Computer.Open(Project.Folder) is { Length: > 0 } error) Status = $"Unable to open {Project.Folder}: {error}";
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task SynchronizeAsync() => WorkAsync(async token =>
    {
        Status = "Synchronizing...";
        Status = await _projects.SynchronizeAsync(Project, "Update from MCPSoftMaker", token);
    });

    /// <summary>Asks Claude Code for the function being drawn.</summary>
    [RelayCommand]
    private void PromptFunction()
    {
        if (CurrentFunction is null) return;
        Prompt = T("Write the function {0} described in the design and connect it to its screens.", CurrentFunction.Name);
        Stage = Stage.Claude;
    }

    [RelayCommand]
    private void PromptAll()
    {
        Prompt = T("Write the whole program described in the design: screens, links between screens, data and functions.");
        Stage = Stage.Claude;
    }

    [RelayCommand]
    private void Queue()
    {
        if (NewRequest() is null) return;
        Prompt = "";
        Status = "Request saved. In Claude Code, ask: \"process the MCPSoftMaker requests\".";
        Reload();
    }

    [RelayCommand(CanExecute = nameof(CanGenerate))]
    private Task GenerateAsync() => WorkAsync(async token =>
    {
        if (NewRequest() is not { } request) return;
        _claudeOutput.Start($"{T("Request")}: {request.Prompt}{Environment.NewLine}{Environment.NewLine}");
        Status = "Claude Code is working. You can keep reading the design.";
        ClaudeResult result;
        _running = request;
        try
        {
            result = await _projects.GenerateAsync(Project, request,
                _claudeOutput, token);
        }
        finally
        {
            _running = null;
            _claudeOutput.Flush();
            Reload();
        }
        if (!result.Success)
        {
            Output += $"{Environment.NewLine}{T(result.Text)}";
            Status = "Claude Code could not finish. Read its answer.";
            return;
        }
        Prompt = "";
        Status = "Claude Code has finished.";
        if (Project.AutoSync)
        {
            var title = request.Prompt.ReplaceLineEndings(" ");
            Status = "Claude Code has finished. " + await _projects.SynchronizeAsync(
                Project, title.Length > 60 ? title[..60] + "..." : title, token);
        }
    });

    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void Stop() => _cancellation?.Cancel();

    public void RefuseToLeave() => Status = IsRun
        ? "The program is running: STOP it before opening another page."
        : "Wait until the current work ends, or stop it, before opening another page.";

    /// <summary>The window is closing: nothing after an await will run, so the request is ended here.</summary>
    public void StopWork()
    {
        var request = _running;
        _cancellation?.Cancel();
        if (request is { Status: RequestStatus.Running }) _projects.Finish(request, false, "Stopped: MCPSoftMaker was closed.");
    }

    private ClaudeRequest? NewRequest()
    {
        if (string.IsNullOrWhiteSpace(Prompt))
        {
            Status = "Describe what Claude Code must do first.";
            return null;
        }
        return Store.Add(new ClaudeRequest { ProjectId = Project.Id, Prompt = Prompt.Trim() });
    }

    private async Task WorkAsync(Func<CancellationToken, Task> work)
    {
        IsBusy = true;
        _cancellation = new CancellationTokenSource();
        try
        {
            await work(_cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            Status = "Stopped. Files already changed were kept.";
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Status = Failures.Explain(exception);
        }
        finally
        {
            _cancellation.Dispose();
            _cancellation = null;
            IsBusy = false;
        }
    }
}
