using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.ViewModels;

/// <summary>The form of the AI agents: for a project that exists, or for the one being created.</summary>
public sealed partial class AgentsViewModel : ObservableObject
{
    private const string Blank = "Empty form", SimpleExample = "Simple agent: assistant", RecursiveExample = "Recursive agent: researcher";
    private readonly SoftProject? _project;
    private readonly AgentService? _agents;
    private readonly Func<string, Task<bool>>? _confirm;
    private readonly Action<AiModel>? _added;

    public AgentsViewModel()
    {
        Provider = Providers[0];
        Fill(new());
    }

    public AgentsViewModel(SoftProject project, AgentService agents, Func<string, Task<bool>> confirm, Action<AiModel> added) : this() =>
        (_project, _agents, _confirm, _added) = (project, agents, confirm, added);

    public IReadOnlyList<string> Examples { get; } = [Blank, SimpleExample, RecursiveExample];
    public IReadOnlyList<string> Kinds { get; } = [AgentService.Simple, AgentService.Recursive];
    public IReadOnlyList<string> Providers => AgentService.Providers;
    public IReadOnlyList<string> Efforts => ClaudeTools.Efforts;
    public ObservableCollection<string> Models { get; } = [];
    public ObservableCollection<AgentDefinition> Items { get; } = [];

    [ObservableProperty] public partial string? Example { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRecursive), nameof(Hint))]
    public partial string Kind { get; set; } = AgentService.Simple;
    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsClaude), nameof(ProviderHint))]
    public partial string Provider { get; set; }
    [ObservableProperty] public partial string? Model { get; set; } = "";
    [ObservableProperty] public partial string Effort { get; set; } = "";
    [ObservableProperty] public partial string Instructions { get; set; } = "";
    [ObservableProperty] public partial string Tools { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFiles))]
    public partial bool ReadFiles { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFiles))]
    public partial bool WriteFiles { get; set; }
    [ObservableProperty] public partial string Folder { get; set; } = "";
    [ObservableProperty] public partial string MaxTurns { get; set; } = "";
    [ObservableProperty] public partial string MaxDepth { get; set; } = "";
    [ObservableProperty] public partial string MaxAgents { get; set; } = "";
    [ObservableProperty] public partial string TotalTokens { get; set; } = "";
    [ObservableProperty] public partial string AnswerTokens { get; set; } = "";
    [ObservableProperty] public partial string Minutes { get; set; } = "";
    [ObservableProperty] public partial string Parallel { get; set; } = "";
    [ObservableProperty] public partial bool Screen { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection), nameof(Code))]
    public partial AgentDefinition? Selected { get; set; }
    [ObservableProperty] public partial string Message { get; set; } = "";
    [ObservableProperty] public partial string Error { get; set; } = "";

    public bool IsRecursive => Kind == AgentService.Recursive;
    public bool IsClaude => Provider == AgentService.Claude;
    public bool HasFiles => ReadFiles || WriteFiles;
    public bool HasSelection => Selected is not null;
    public string AddText => _project is null ? "ADD TO THE NEW PROJECT" : "ADD OR CHANGE";
    public string Hint => IsRecursive
        ? "It divides a large task and gives the parts to other agents, which can do the same. All of them share the limits below. It costs more than a simple agent."
        : "A model that works in a loop: it uses its tools until the task is done or a limit is reached.";
    public string ProviderHint => IsClaude
        ? "Claude is paid for each use, with an API key in the environment variable ANTHROPIC_API_KEY. A Claude Code subscription is not used."
        : "Ollama is free and runs on this computer. Choose a model that can use tools.";
    public string Code => Selected is not { } d || _project is not { } project ? "" :
        $"In a terminal, in the folder of the project:\ndotnet run --project src/{project.Code}.AgentApp -- {d.Name} \"your task\"\n\n" +
        $"In C#:\nvar result = {ModelProject.Usage(project, new AiModel { Name = d.Name, Kind = AgentService.Simple })};" +
        (ModelProject.HasServer(project) ? $"\n\nOver HTTP:\nPOST http://127.0.0.1:5080{ModelProject.AgentRoute(new AiModel { Name = d.Name })}" : "");

    partial void OnExampleChanged(string? value)
    {
        if (value is null) return;
        Fill(value switch { SimpleExample => AgentService.Examples[0], RecursiveExample => AgentService.Examples[1], _ => new() });
    }

    partial void OnProviderChanged(string value)
    {
        Models.Clear();
        foreach (var model in value == AgentService.Ollama ? AgentService.OllamaModels : AgentService.ClaudeModels) Models.Add(model);
        Model = Models[0];
    }

    partial void OnSelectedChanged(AgentDefinition? value)
    {
        if (value is not null) Fill(value);
    }

    private void Fill(AgentDefinition d)
    {
        Kind = d.Recursive ? AgentService.Recursive : AgentService.Simple;
        Provider = d.Provider;
        (Name, Model, Effort, Instructions, Tools, ReadFiles, WriteFiles, Folder, Screen) =
            (d.Name, d.Model, d.Effort, d.Instructions, d.Tools, d.ReadFiles, d.WriteFiles, d.Folder, d.Screen);
        (MaxTurns, MaxDepth, MaxAgents, TotalTokens, AnswerTokens, Minutes, Parallel) =
            ($"{d.MaxTurns}", $"{d.MaxDepth}", $"{d.MaxAgents}", $"{d.TotalTokens}", $"{d.AnswerTokens}", $"{d.Minutes}", $"{d.Parallel}");
        Error = "";
    }

    /// <summary>Reads the agents of the project again.</summary>
    public void Load(AiModel? selected) => Try(() =>
    {
        if (_project is null) return;
        Items.Clear();
        foreach (var agent in _agents!.List(_project)) Items.Add(agent);
        Selected = Items.FirstOrDefault(i => i.Name == selected?.Name);
    });

    [RelayCommand]
    private void Add() => Try(() =>
    {
        var definition = AgentService.Check(new()
        {
            Name = Name, Recursive = IsRecursive, Provider = Provider, Model = Model ?? "", Effort = Effort, Instructions = Instructions, Tools = Tools,
            ReadFiles = ReadFiles, WriteFiles = WriteFiles, Folder = Folder, Screen = Screen,
            MaxTurns = Number(MaxTurns, "Turns"), MaxDepth = Number(MaxDepth, "Levels"), MaxAgents = Number(MaxAgents, "Agents"), Minutes = Number(Minutes, "Minutes"),
            TotalTokens = Number(TotalTokens, "Tokens for the whole task"), AnswerTokens = Number(AnswerTokens, "Tokens for one answer"), Parallel = Number(Parallel, "Questions at the same time")
        });
        if (_project is null)
        {
            var previous = Items.FirstOrDefault(i => i.Name.Equals(definition.Name, StringComparison.OrdinalIgnoreCase));
            if (previous is not null) Items.Remove(previous);
            Items.Add(definition);
            Message = $"{definition.Name} will be written when the project is created.";
            return;
        }
        var agent = _agents!.Add(_project, definition);
        _added!(agent);
        Load(agent);
        Message = $"{agent.Name} is in src/{_project.Code}.Agents." + (definition.Tools.Length > 0 ? $" Write the work of its own tools in {agent.Name}Tools.cs, or ask Claude Code to do it." : "");
    });

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Selected is not { } item) return;
        if (_project is null)
        {
            Items.Remove(item);
            return;
        }
        if (!await _confirm!($"Delete the agent {item.Name}? The code of its own tools is kept.")) return;
        Try(() =>
        {
            if (_agents!.Find(_project, item.Name) is { } agent) _agents.Remove(_project, agent);
            Load(null);
            Message = $"{item.Name} was deleted.";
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

    private static int Number(string text, string name) =>
        int.TryParse(text.Trim().Replace(",", "").Replace(" ", ""), out var value) ? value : throw new InvalidOperationException($"{name}: write a whole number.");
}
