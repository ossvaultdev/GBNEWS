using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.ViewModels;

/// <param name="Chosen">The parameters of a tool that waits for the creation of the project.</param>
/// <param name="Written">A tool that exists in the project.</param>
public sealed record ClaudeToolItem(ClaudeToolOptions? Chosen, ClaudeTool? Written)
{
    public string Title => $"{ClaudeToolsViewModel.Describe(Written?.Kind ?? Chosen!.Kind)}: {Written?.Name ?? (Chosen!.Kind == ClaudeToolKind.Hook ? Chosen.Event : Chosen.Name)}";
    public string Summary => Written?.Summary ?? (Chosen!.Kind == ClaudeToolKind.Hook ? Chosen.Action : Chosen.Description);
}

/// <summary>The form of the skills, sub-agents, hooks and MCP servers: for a project that exists, or for the one being created.</summary>
public sealed partial class ClaudeToolsViewModel : ObservableObject
{
    private const string Blank = "Empty form";
    private readonly SoftProject? _project;
    private readonly System.Action _ensureUnlocked = () => { };
    private readonly Func<string, Task<bool>>? _confirm;

    public ClaudeToolsViewModel()
    {
        Kind = Kinds[0];
        Source = Sources[0];
        Event = Events[0];
        LoadExamples();
    }

    public ClaudeToolsViewModel(SoftProject project, System.Action ensureUnlocked, Func<string, Task<bool>> confirm) : this() =>
        (_project, _ensureUnlocked, _confirm) = (project, ensureUnlocked, confirm);

    public IReadOnlyList<Choice<ClaudeToolKind>> Kinds { get; } = Enum.GetValues<ClaudeToolKind>().Select(k => new Choice<ClaudeToolKind>(k, Describe(k))).ToArray();
    public IReadOnlyList<Choice<McpServerSource>> Sources { get; } =
    [
        new(McpServerSource.NewServer, "New server, written in C# in this project"), new(McpServerSource.Program, "Existing server, started by a command"),
        new(McpServerSource.Remote, "Existing server, reached by its address")
    ];
    public IReadOnlyList<HookEvent> Events => ClaudeTools.Events;
    public IReadOnlyList<string> Models => ClaudeTools.Models;
    public IReadOnlyList<string> Efforts => ClaudeTools.Efforts;
    public IReadOnlyList<string> PermissionModes => ClaudeTools.PermissionModes;
    public IReadOnlyList<string> Handlers => ClaudeTools.Handlers;
    public IReadOnlyList<string> Shells => ClaudeTools.Shells;
    public ObservableCollection<string> Examples { get; } = [];
    public ObservableCollection<ClaudeToolItem> Items { get; } = [];
    public IReadOnlyList<ClaudeToolOptions> Chosen => Items.Where(i => i.Chosen is not null).Select(i => i.Chosen!).ToArray();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsText), nameof(IsSkill), nameof(IsAgent), nameof(IsHook), nameof(IsServer), nameof(IsNewServer), nameof(IsProgram), nameof(IsRemote),
        nameof(HasName), nameof(HasDescription), nameof(HasModel), nameof(HasVariables), nameof(Hint), nameof(ToolsLabel))]
    public partial Choice<ClaudeToolKind> Kind { get; set; }
    [ObservableProperty] public partial string? Example { get; set; }
    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string Description { get; set; } = "";
    [ObservableProperty] public partial string Instructions { get; set; } = "";
    [ObservableProperty] public partial string Tools { get; set; } = "";
    [ObservableProperty] public partial string Model { get; set; } = "";
    [ObservableProperty] public partial string Effort { get; set; } = "";
    [ObservableProperty] public partial string ArgumentHint { get; set; } = "";
    [ObservableProperty] public partial bool ManualOnly { get; set; }
    [ObservableProperty] public partial bool Isolated { get; set; }
    [ObservableProperty] public partial string PermissionMode { get; set; } = "";
    [ObservableProperty] public partial string MaxTurns { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MatcherHint), nameof(HasMatcher))]
    public partial HookEvent Event { get; set; }
    [ObservableProperty] public partial string Matcher { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ActionLabel), nameof(HasShell), nameof(HasModel))]
    public partial string Handler { get; set; } = "command";
    [ObservableProperty] public partial string Action { get; set; } = "";
    [ObservableProperty] public partial string Shell { get; set; } = "";
    [ObservableProperty] public partial string Timeout { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNewServer), nameof(IsProgram), nameof(IsRemote), nameof(HasVariables), nameof(HasDescription))]
    public partial Choice<McpServerSource> Source { get; set; }
    [ObservableProperty] public partial string Command { get; set; } = "";
    [ObservableProperty] public partial string Arguments { get; set; } = "";
    [ObservableProperty] public partial string Variables { get; set; } = "";
    [ObservableProperty] public partial string Address { get; set; } = "";
    [ObservableProperty] public partial string Headers { get; set; } = "";
    [ObservableProperty] public partial string ServerTools { get; set; } = "";
    [ObservableProperty] public partial bool AllowTools { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEdit), nameof(HasSelection))]
    public partial ClaudeToolItem? Selected { get; set; }
    [ObservableProperty] public partial string Content { get; set; } = "";
    [ObservableProperty] public partial string Message { get; set; } = "";
    [ObservableProperty] public partial string Error { get; set; } = "";

    public bool IsSkill => Kind.Value == ClaudeToolKind.Skill;
    public bool IsAgent => Kind.Value == ClaudeToolKind.Agent;
    public bool IsText => IsSkill || IsAgent;
    public bool IsHook => Kind.Value == ClaudeToolKind.Hook;
    public bool IsServer => Kind.Value == ClaudeToolKind.McpServer;
    public bool IsNewServer => IsServer && Source.Value == McpServerSource.NewServer;
    public bool IsProgram => IsServer && Source.Value == McpServerSource.Program;
    public bool IsRemote => IsServer && Source.Value == McpServerSource.Remote;
    public bool HasName => !IsHook;
    public bool HasDescription => IsText || IsNewServer;
    public bool HasVariables => IsNewServer || IsProgram;
    public bool HasModel => IsText || IsHook && Handler is "prompt" or "agent";
    public bool HasShell => Handler == "command";
    public bool HasMatcher => Event.HasMatcher;
    public bool HasSelection => Selected is not null;
    public bool CanEdit => Selected?.Written is not null;
    public string AddText => _project is null ? "ADD TO THE NEW PROJECT" : "ADD TO THE PROJECT";
    public string ToolsLabel => IsSkill ? "Tools used without asking (empty: ask as usual)" : "The only tools it may use (empty: all)";
    public string MatcherHint => Event.HasMatcher ? $"{Event.Matcher}. Empty: always." : "This event has no filter.";
    public string ActionLabel => Handler switch
    {
        "command" => "Command. It receives the event as JSON; exit code 2 stops the action and sends the error text to Claude.",
        "http" => "Address that receives the event",
        _ => "Question to the model; $ARGUMENTS holds the event"
    };
    public string Hint => Kind.Value switch
    {
        ClaudeToolKind.Skill => "A skill is a method that Claude follows when the description fits, or when you type /name.",
        ClaudeToolKind.Agent => "A sub-agent works on its own, with its own instructions and tools, then returns its result.",
        ClaudeToolKind.Hook => "A hook always runs at a chosen moment, without asking. Add only commands that you trust.",
        _ => "An MCP server gives new tools to Claude. Claude Code asks for your approval the first time."
    };

    internal static string Describe(ClaudeToolKind kind) => kind switch
    {
        ClaudeToolKind.Agent => "Sub-agent", ClaudeToolKind.McpServer => "MCP server", _ => kind.ToString()
    };

    partial void OnKindChanged(Choice<ClaudeToolKind> value)
    {
        Message = "";
        LoadExamples();
    }

    partial void OnEventChanged(HookEvent value)
    {
        if (!value.HasMatcher) Matcher = "";
    }

    partial void OnExampleChanged(string? value)
    {
        if (value is null) return;
        Fill(ClaudeTools.Examples.FirstOrDefault(e => e.Kind == Kind.Value && e.Name == value) ?? new() { Kind = Kind.Value });
    }

    partial void OnSelectedChanged(ClaudeToolItem? value) => Content = value?.Written?.Content ?? value?.Summary ?? "";

    private void LoadExamples()
    {
        Example = null;
        Examples.Clear();
        Examples.Add(Blank);
        foreach (var example in ClaudeTools.Examples.Where(e => e.Kind == Kind.Value)) Examples.Add(example.Name);
        Example = Blank;
    }

    private void Fill(ClaudeToolOptions o)
    {
        (Name, Description, Instructions, Tools, Model, Effort) = (o.Kind == ClaudeToolKind.Hook ? "" : o.Name, o.Description, o.Instructions, o.Tools, o.Model, o.Effort);
        (ArgumentHint, ManualOnly, Isolated, PermissionMode, MaxTurns) = (o.ArgumentHint, o.ManualOnly, o.Isolated, o.PermissionMode, o.MaxTurns?.ToString() ?? "");
        Event = Events.FirstOrDefault(e => e.Name == o.Event) ?? Events[0];
        (Matcher, Handler, Action, Shell, Timeout) = (o.Matcher, o.Handler, o.Action, o.Shell, o.Timeout?.ToString() ?? "");
        Source = Sources.First(s => s.Value == o.Source);
        (Command, Arguments, Variables, Address, Headers, ServerTools, AllowTools) = (o.Command, o.Arguments, o.Variables, o.Address, o.Headers, o.ServerTools, o.AllowTools);
        Error = "";
    }

    /// <summary>Reads the files of the project again.</summary>
    public void Load() => Try(() =>
    {
        if (_project is null) return;
        Selected = null;
        Items.Clear();
        foreach (var tool in ClaudeTools.List(_project)) Items.Add(new(null, tool));
    });

    [RelayCommand]
    private void Add() => Try(() =>
    {
        var options = ClaudeTools.Check(new()
        {
            Kind = Kind.Value, Name = Name, Description = HasDescription ? Description : "", Instructions = Instructions, Tools = Tools, Model = Model, Effort = Effort,
            ArgumentHint = ArgumentHint, ManualOnly = ManualOnly, Isolated = Isolated, PermissionMode = PermissionMode, MaxTurns = Number(MaxTurns, "Maximum number of turns"),
            Event = Event.Name, Matcher = Matcher, Handler = Handler, Action = Action, Shell = Shell, Timeout = Number(Timeout, "Time limit"),
            Source = Source.Value, Command = Command, Arguments = Arguments, Variables = HasVariables ? Variables : "", Address = Address, Headers = Headers,
            ServerTools = ServerTools, AllowTools = AllowTools
        });
        if (_project is null)
        {
            if (Items.Any(i => i.Chosen is { } c && c.Kind == options.Kind && (c.Kind == ClaudeToolKind.Hook ? c == options : c.Name.Equals(options.Name, StringComparison.OrdinalIgnoreCase))))
                throw new InvalidOperationException("It is already in the list.");
            Items.Add(new(options, null));
            Message = "It will be written when the project is created.";
        }
        else
        {
            _ensureUnlocked();
            var message = ClaudeTools.Add(_project, options);
            Load();
            Message = message;
        }
        Example = null;
        Example = Blank;
    });

    [RelayCommand]
    private void Save() => Try(() =>
    {
        if (_project is null || Selected?.Written is not { } tool) return;
        _ensureUnlocked();
        ClaudeTools.Save(_project, tool, Content);
        Load();
        Message = $"{tool.Name} was saved in {tool.Location}.";
    });

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Selected is not { } item) return;
        if (item.Written is not { } tool)
        {
            Items.Remove(item);
            return;
        }
        if (_confirm is not null && !await _confirm($"Delete {item.Title} from {tool.Location}?" + (tool.Kind == ClaudeToolKind.McpServer ? " Its source code is kept." : ""))) return;
        Try(() =>
        {
            _ensureUnlocked();
            ClaudeTools.Delete(_project!, tool);
            Load();
            Message = $"{tool.Name} was deleted.";
        });
    }

    private void Try(System.Action action)
    {
        (Error, Message) = ("", "");
        try
        {
            action();
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Error = Failures.Explain(exception);
        }
    }

    private static int? Number(string text, string name) =>
        text.Trim().Length == 0 ? null : int.TryParse(text.Trim(), out var value) ? value : throw new InvalidOperationException($"{name}: write a whole number.");
}
