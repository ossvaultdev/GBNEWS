using System.Text.Encodings.Web;
using System.Text.Json;

namespace MCPSoftMaker.Core;

/// <summary>All the parameters of an AI agent.</summary>
public sealed record AgentDefinition
{
    public string Name { get; init; } = "";
    /// <summary>A recursive agent can give parts of its work to other agents.</summary>
    public bool Recursive { get; init; }
    public string Provider { get; init; } = AgentService.Claude;
    public string Model { get; init; } = AgentService.ClaudeModels[0];
    public string Effort { get; init; } = "";
    public string Instructions { get; init; } = "";
    public int AnswerTokens { get; init; } = 16_000;
    public int MaxTurns { get; init; } = 20;
    public int MaxDepth { get; init; } = 2;
    public int MaxAgents { get; init; } = 8;
    public int TotalTokens { get; init; } = 200_000;
    public int Minutes { get; init; } = 10;
    public int Parallel { get; init; } = 3;
    public bool ReadFiles { get; init; }
    public bool WriteFiles { get; init; }
    public string Folder { get; init; } = "agent-files";
    /// <summary>One tool per line: name(parameter:type): description. "!" before the colon asks the person first.</summary>
    public string Tools { get; init; } = "";
    /// <summary>Draws a screen, or an API resource, where the user gives the task and follows the work.</summary>
    public bool Screen { get; init; } = true;
}

/// <summary>Adds AI agents to the project of the user, as C# code that runs without MCPSoftMaker.</summary>
public sealed class AgentService(DesignService design)
{
    public const string Simple = "AI agent", Recursive = "Recursive AI agent";
    public const string Claude = "Claude", Ollama = "Ollama";
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static IReadOnlyList<string> Providers { get; } = [Claude, Ollama];
    public static IReadOnlyList<string> ClaudeModels { get; } = ["claude-opus-5-6", "claude-sonnet-5-6", "claude-haiku-5-5", "claude-fable-5-2"];
    public static IReadOnlyList<string> OllamaModels { get; } = ["qwen3", "llama3.1", "mistral-nemo"];

    public static IReadOnlyList<AgentDefinition> Examples { get; } =
    [
        new()
        {
            Name = "Assistant", ReadFiles = true, WriteFiles = true, Tools = "find_customer(name:string, limit:int?): Finds the customers by name",
            Instructions = "You help the user of this program. Use the tools to find the facts: never invent a value. Answer briefly, in the language of the question."
        },
        new()
        {
            Name = "Researcher", Recursive = true, ReadFiles = true, WriteFiles = true, TotalTokens = 500_000, Minutes = 20,
            Instructions = "You study the files of the work folder and write a clear report. Divide a large subject into independent parts, give each part to another agent, " +
                           "then compare their answers and check the important facts yourself. Name the file that proves each fact."
        }
    ];

    public static bool IsAgent(AiModel model) => model.Kind is Simple or Recursive;

    /// <summary>Refuses parameters that cannot work, and returns them cleaned.</summary>
    public static AgentDefinition Check(AgentDefinition d)
    {
        d = d with { Name = d.Name.Trim(), Model = d.Model.Trim(), Instructions = d.Instructions.Trim(), Folder = d.Folder.Trim(), Tools = d.Tools.Trim() };
        d = d with { Name = Names.Item(d.Name) };
        d = d with { Name = char.ToUpperInvariant(d.Name[0]) + d.Name[1..] };
        if (d.Name.EndsWith("Tools", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("The name of an agent cannot end with \"Tools\".");
        if (!Providers.Contains(d.Provider)) throw new InvalidOperationException($"Model runs with: {string.Join(" or ", Providers)}.");
        if (d.Model.Length is 0 or > 200 || !d.Model.All(c => char.IsAsciiLetterOrDigit(c) || "._:/-".Contains(c)))
            throw new InvalidOperationException("Enter the name of the model, such as claude-opus-5-6 or qwen3.");
        if (d.Provider == Claude && !d.Model.StartsWith("claude-", StringComparison.Ordinal)) throw new InvalidOperationException("The name of a Claude model starts with \"claude-\".");
        if (d.Provider == Ollama) d = d with { Effort = "" };
        if (!ClaudeTools.Efforts.Contains(d.Effort)) throw new InvalidOperationException($"Effort: {string.Join(", ", ClaudeTools.Efforts.Skip(1))}.");
        if (d.Instructions.Length == 0) throw new InvalidOperationException("Write the instructions: what the agent does, and how.");
        Range(d.AnswerTokens, 256, 32_000, "Tokens for one answer");
        Range(d.MaxTurns, 1, 200, "Turns for each agent");
        Range(d.TotalTokens, 1_000, 100_000_000, "Tokens for the whole task");
        Range(d.Minutes, 1, 240, "Minutes");
        Range(d.Parallel, 1, 16, "Questions at the same time");
        if (d.Recursive)
        {
            Range(d.MaxDepth, 1, 5, "Levels");
            Range(d.MaxAgents, 2, 100, "Agents");
        }
        if ((d.ReadFiles || d.WriteFiles) && (d.Folder.Length == 0 || d.Folder.IndexOfAny(Path.GetInvalidPathChars()) >= 0))
            throw new InvalidOperationException("Enter the work folder of the agent.");
        ParseTools(d);
        return d;

        static void Range(int value, int from, int to, string name)
        {
            if (value < from || value > to) throw new InvalidOperationException($"{name}: from {from:N0} to {to:N0}.");
        }
    }

    public static IReadOnlyList<McpToolInfo> ParseTools(AgentDefinition d)
    {
        if (d.Tools.Trim().Length == 0) return [];
        var tools = ClaudeTools.ParseServerTools(d.Tools, approvals: true);
        return tools.FirstOrDefault(t => t.Name is "delegate" or "current_time" or "list_files" or "read_file" or "write_file") is { } taken
            ? throw new InvalidOperationException($"The name {taken.Name} is already used by a ready-made tool.")
            : tools;
    }

    /// <summary>Adds an agent, or changes the parameters of the one with the same name.</summary>
    public AiModel Add(SoftProject project, AgentDefinition definition)
    {
        design.EnsureUnlocked(project.Id);
        var d = Check(definition);
        ModelProject.ClassName(project, d.Name);
        var kind = d.Recursive ? Recursive : Simple;
        var previous = design.Store.Models(project.Id).FirstOrDefault(m => m.Name.Equals(d.Name, StringComparison.OrdinalIgnoreCase));
        if (previous is not null && !IsAgent(previous)) throw new InvalidOperationException($"The name \"{d.Name}\" is already used by a model.");
        if (previous is not null) d = d with { Name = previous.Name };

        ModelProject.WriteAgent(project, d);
        ModelProject.Write(project, DefinitionPath(d.Name), JsonSerializer.Serialize(d, Json) + "\n");
        var agent = previous ?? new AiModel { ProjectId = project.Id, Name = d.Name };
        (agent.Kind, agent.Source, agent.Details, agent.CreatedAt) = (kind, d.Model, Describe(d), DateTime.UtcNow);
        if (previous is null) design.Store.Add(agent);
        else design.Store.Update(agent);
        WriteLists(project);
        if (d.Screen) AddScreen(project, agent);
        return agent;
    }

    /// <summary>Removes an agent. The code of its own tools is kept: the user may have written it.</summary>
    public void Remove(SoftProject project, AiModel agent)
    {
        design.EnsureUnlocked(project.Id);
        design.Store.Delete(agent);
        if (!Directory.Exists(project.Folder)) return;
        File.Delete(Path.Combine(project.Folder, DefinitionPath(agent.Name)));
        ModelProject.DeleteAgent(project, agent.Name);
        WriteLists(project);
    }

    public AiModel? Find(SoftProject project, string name) =>
        design.Store.Models(project.Id).FirstOrDefault(m => IsAgent(m) && m.Name == name);

    public IReadOnlyList<AgentDefinition> List(SoftProject project)
    {
        var found = new List<AgentDefinition>();
        foreach (var agent in design.Store.Models(project.Id).Where(IsAgent))
        {
            var path = Path.Combine(project.Folder, DefinitionPath(agent.Name));
            if (!File.Exists(path)) continue;
            try
            {
                if (JsonSerializer.Deserialize<AgentDefinition>(File.ReadAllText(path)) is { } definition) found.Add(definition);
            }
            catch (JsonException exception)
            {
                throw new InvalidOperationException($"{DefinitionPath(agent.Name)} is not valid: {exception.Message}");
            }
        }
        return found;
    }

    public static string Describe(AgentDefinition d) => string.Create(System.Globalization.CultureInfo.InvariantCulture,
        $"{d.Model} with {d.Provider}. Limits: {(d.Recursive ? $"{d.MaxDepth} levels, {d.MaxAgents} agents, " : "")}{d.MaxTurns} turns, {d.TotalTokens:N0} tokens, {d.Minutes} minutes.");

    private static string DefinitionPath(string name) => $".softmaker/agents/{name}.json";

    private void WriteLists(SoftProject project)
    {
        var models = design.Store.Models(project.Id);
        ModelProject.WriteAgentProgram(project, models.Where(IsAgent).ToArray());
        // A phone must not hold the key of the model: it asks the REST server.
        if (ModelProject.HasServer(project) || project.Type == ProjectType.Mobile) ModelProject.WriteServer(project, models);
    }

    private void AddScreen(SoftProject project, AiModel agent)
    {
        var name = agent.Name + "Screen";
        if (design.Store.Screens(project.Id).Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return;
        if (project.Type == ProjectType.WebApi)
        {
            var resource = design.AddScreen(project, "Resource", name, $"Runs the agent {agent.Name}.");
            design.AddControl(project, resource, "POST", 40, 40, $"Run{agent.Name}", ModelProject.AgentRoute(agent), 520, 40);
            return;
        }
        var screen = design.AddScreen(project, DomainService.ScreenKind(project), name, $"The user gives a task to the agent {agent.Name} and follows its work.");
        var plugs = new DomainService(design).Place(project, screen,
        [
            new("TextArea", "TaskBox", 24, 24, 616, 88, "Describe the task"), new("Button", "RunButton", 656, 24, 112, 32, "Run"), new("Button", "StopButton", 656, 72, 112, 32, "Stop"),
            new("TextViewer", "AnswerViewer", 24, 128, 440, 336, "Answer"), new("ListBox", "StepList", 480, 128, 288, 336, "One line for each step")
        ]).ToDictionary(p => p.Name);
        var (task, run, answer, steps) = (plugs["TaskBox"], plugs["RunButton"], plugs["AnswerViewer"], plugs["StepList"]);
        var function = design.AddFunction(project, design.Store.Functions(project.Id).Any(f => f.Name == $"Run{agent.Name}") ? null : $"Run{agent.Name}");
        var previous = design.AddNode(function, "Event", 40, 40, $"control:{run.Id}", "Click");
        foreach (var (stepKind, target, detail) in new[]
                 {
                     ("Read value", $"control:{task.Id}", "Task"), ("Run agent", $"model:{agent.Id}", "RunAsync, with progress and approval"),
                     ("Set value", $"control:{steps.Id}", "Each step"), ("Set value", $"control:{answer.Id}", "Answer, and the reason when it is not finished")
                 })
        {
            var next = design.AddNode(function, stepKind, previous.X + 220, 40, target, detail);
            design.LinkNodes(function, previous, next);
            previous = next;
        }
    }
}
