using System.Globalization;
using System.Text.Json;

namespace MCPSoftMaker.Core.Portable;

/// <param name="Type">string, int, number or bool.</param>
public sealed record AgentParameter(string Name, string Type, bool Optional = false);

/// <summary>Something that the agent can do. The description tells the model when to use it.</summary>
/// <param name="NeedsApproval">The person is asked before each use. Without anybody to ask, the use is refused.</param>
public sealed record AgentTool(
    string Name, string Description, IReadOnlyList<AgentParameter> Parameters,
    Func<AgentArguments, CancellationToken, Task<string>> Run, bool NeedsApproval = false);

public sealed record AgentCall(string Id, string Tool, IReadOnlyDictionary<string, JsonElement> Arguments);
public sealed record AgentCallResult(AgentCall Call, string Text, bool Failed);

/// <param name="Problem">Why the answer is not complete, or an empty text.</param>
public sealed record AgentTurn(string Text, IReadOnlyList<AgentCall> Calls, long Tokens, string Problem = "");

/// <summary>A language model that can use tools.</summary>
public interface IAgentModel
{
    IAgentConversation Start(string instructions, IReadOnlyList<AgentTool> tools);
}

public interface IAgentConversation
{
    Task<AgentTurn> AskAsync(string task, CancellationToken cancellationToken);
    Task<AgentTurn> AnswerAsync(IReadOnlyList<AgentCallResult> results, CancellationToken cancellationToken);
}

public sealed record AgentOptions
{
    public string Instructions { get; init; } = "";
    /// <summary>Number of answers of the model, for each agent.</summary>
    public int MaxTurns { get; init; } = 20;
    /// <summary>0: a simple agent. 1 or more: it can give work to other agents, on this number of levels.</summary>
    public int MaxDepth { get; init; }
    /// <summary>Number of agents for the whole task, the first one included.</summary>
    public int MaxAgents { get; init; } = 10;
    /// <summary>Tokens read and written for the whole task. The answer that passes the limit is the last one.</summary>
    public long MaxTokens { get; init; } = 200_000;
    public TimeSpan TimeLimit { get; init; } = TimeSpan.FromMinutes(10);
    /// <summary>Number of questions sent to the model at the same time.</summary>
    public int MaxParallel { get; init; } = 3;
}

/// <param name="Depth">0 for the first agent.</param>
public sealed record AgentStep(int Agent, int Depth, string Kind, string Text);

/// <param name="Finished">False when a limit has stopped the work: the answer can then be incomplete.</param>
public sealed record AgentResult(string Answer, bool Finished, string Reason, int Agents, int Turns, long Tokens);

/// <summary>
/// An AI agent: a model that works in a loop, uses tools, and stops when the task is done or a limit is reached.
/// A recursive agent can also give parts of its work to other agents of the same kind. All of them share the limits.
/// </summary>
public sealed class Agent(IAgentModel model, AgentOptions options, IReadOnlyList<AgentTool> tools)
{
    private const string Delegate = "delegate";
    private const int MaximumResult = 50_000;

    /// <summary>Receives each step, possibly from several threads.</summary>
    public Action<AgentStep>? Progress { get; init; }

    /// <summary>Asks the person whether a tool may run. Without it, the tools that need an approval are refused.</summary>
    public Func<AgentCall, CancellationToken, Task<bool>>? Approve { get; init; }

    public async Task<AgentResult> RunAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(options.TimeLimit);
        using var work = new Work(options.MaxParallel);
        try
        {
            var (answer, reason) = await RunAsync(task, 1, 0, work, limit.Token);
            return new AgentResult(answer, reason.Length == 0, reason, work.Agents, work.Turns, work.Tokens);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && limit.IsCancellationRequested)
        {
            return new AgentResult("", false, "The time limit is reached.", work.Agents, work.Turns, work.Tokens);
        }
    }

    private async Task<(string Answer, string Reason)> RunAsync(string task, int number, int depth, Work work, CancellationToken token)
    {
        Report("task", task);
        var available = tools.ToList();
        var instructions = options.Instructions;
        if (depth < options.MaxDepth)
        {
            available.Add(new AgentTool(Delegate,
                "Gives one independent part of the work to another agent, which has the same tools, and returns its answer. " +
                "Use it for large parts that can be done separately, several at once when possible, and do small work yourself. " +
                "The other agent sees nothing of this conversation: write in the task everything that it needs.",
                [new AgentParameter("task", "string")],
                async (arguments, stop) =>
                {
                    var other = work.NewAgent(options.MaxAgents) ?? throw new InvalidOperationException("The maximum number of agents is reached. Do this work yourself.");
                    var (answer, reason) = await RunAsync(arguments.Text("task"), other, depth + 1, work, stop);
                    return reason.Length == 0 ? answer : $"{answer}\n\n[This work is not complete: {reason}]";
                }));
        }

        var conversation = model.Start(instructions, available);
        AgentTurn? turn = null;
        IReadOnlyList<AgentCallResult> results = [];
        for (var count = 0; count < options.MaxTurns; count++)
        {
            if (Interlocked.Read(ref work.Tokens) >= options.MaxTokens) return Stop("The token limit is reached.");
            await work.Slots.WaitAsync(token);
            try
            {
                turn = turn is null ? await conversation.AskAsync(task, token) : await conversation.AnswerAsync(results, token);
            }
            finally
            {
                work.Slots.Release();
            }
            Interlocked.Add(ref work.Tokens, turn.Tokens);
            Interlocked.Increment(ref work.Turns);
            if (turn.Problem.Length > 0) return Stop(turn.Problem);
            if (turn.Calls.Count == 0)
            {
                Report("answer", turn.Text);
                return (turn.Text, "");
            }
            if (turn.Text.Length > 0) Report("note", turn.Text);
            results = await Task.WhenAll(turn.Calls.Select(UseAsync));
        }
        return Stop("The maximum number of turns is reached.");

        (string, string) Stop(string reason)
        {
            Report("stop", reason);
            return (turn?.Text ?? "", reason);
        }

        void Report(string kind, string text) => Progress?.Invoke(new AgentStep(number, depth, kind, text));

        async Task<AgentCallResult> UseAsync(AgentCall call)
        {
            Report("tool", $"{call.Tool} {JsonSerializer.Serialize(call.Arguments)}");
            try
            {
                var tool = available.FirstOrDefault(t => t.Name == call.Tool) ?? throw new InvalidOperationException($"There is no tool named {call.Tool}.");
                new AgentArguments(call.Arguments).Check(tool.Parameters);
                if (tool.NeedsApproval && (Approve is null || !await work.AskAsync(() => Approve(call, token), token)))
                {
                    return Failed("The person has not approved this action. Do not try it again: continue without it, or explain what is missing.");
                }
                var text = await tool.Run(new AgentArguments(call.Arguments), token);
                return new AgentCallResult(call, text.Length <= MaximumResult ? text : text[..MaximumResult] + $"\n[Cut: {text.Length} characters in all]", false);
            }
            // The model reads the error and can try something else.
            catch (Exception exception) when (exception is not OperationCanceledException || !token.IsCancellationRequested)
            {
                return Failed(exception.Message);
            }

            AgentCallResult Failed(string message)
            {
                Report("error", $"{call.Tool}: {message}");
                return new AgentCallResult(call, message, true);
            }
        }
    }

    /// <summary>What all the agents of one task share.</summary>
    private sealed class Work(int parallel) : IDisposable
    {
        public int Agents = 1, Turns;
        public long Tokens;
        public readonly SemaphoreSlim Slots = new(parallel);
        private readonly SemaphoreSlim _question = new(1);

        /// <summary>Gives the number of a new agent, or nothing when there are enough of them. Several can be asked for at the same time.</summary>
        public int? NewAgent(int maximum)
        {
            for (var count = Volatile.Read(ref Agents); count < maximum; count = Volatile.Read(ref Agents))
            {
                if (Interlocked.CompareExchange(ref Agents, count + 1, count) == count) return count + 1;
            }
            return null;
        }

        /// <summary>The person receives one question at a time.</summary>
        public async Task<bool> AskAsync(Func<Task<bool>> question, CancellationToken token)
        {
            await _question.WaitAsync(token);
            try
            {
                return await question();
            }
            finally
            {
                _question.Release();
            }
        }

        public void Dispose()
        {
            Slots.Dispose();
            _question.Dispose();
        }
    }
}

/// <summary>The values that the model gives to a tool.</summary>
public sealed class AgentArguments(IReadOnlyDictionary<string, JsonElement> values)
{
    public string Text(string name) => TextOrNull(name) ?? throw Missing(name);
    public string? TextOrNull(string name) => Find(name)?.GetString();
    public int Integer(string name) => IntegerOrNull(name) ?? throw Missing(name);
    public int? IntegerOrNull(string name) => Find(name)?.GetInt32();
    public double Number(string name) => NumberOrNull(name) ?? throw Missing(name);
    public double? NumberOrNull(string name) => Find(name)?.GetDouble();
    public bool Flag(string name) => FlagOrNull(name) ?? throw Missing(name);
    public bool? FlagOrNull(string name) => Find(name)?.GetBoolean();

    /// <summary>A model can give wrong values: they are refused before the tool runs.</summary>
    public void Check(IReadOnlyList<AgentParameter> parameters)
    {
        foreach (var parameter in parameters)
        {
            if (Find(parameter.Name) is not { } value)
            {
                if (!parameter.Optional) throw Missing(parameter.Name);
                continue;
            }
            var valid = parameter.Type switch
            {
                "int" => value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out _),
                "number" => value.ValueKind == JsonValueKind.Number,
                "bool" => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
                _ => value.ValueKind == JsonValueKind.String
            };
            if (!valid) throw new ArgumentException($"The value \"{parameter.Name}\" must be of type {parameter.Type}.");
        }
        if (values.Keys.FirstOrDefault(k => parameters.All(p => p.Name != k)) is { } unknown) throw new ArgumentException($"The value \"{unknown}\" is unknown.");
    }

    private JsonElement? Find(string name) => values.TryGetValue(name, out var value) && value.ValueKind != JsonValueKind.Null ? value : null;
    private static ArgumentException Missing(string name) => new($"The value \"{name}\" is missing.");

    /// <summary>The JSON description of a tool, as the models read it.</summary>
    public static JsonElement Schema(AgentTool tool) => JsonSerializer.SerializeToElement(new Dictionary<string, object>
    {
        ["type"] = "object", ["properties"] = Properties(tool), ["required"] = Required(tool)
    });

    public static Dictionary<string, JsonElement> Properties(AgentTool tool) => tool.Parameters.ToDictionary(p => p.Name,
        p => JsonSerializer.SerializeToElement(new { type = p.Type switch { "int" => "integer", "bool" => "boolean", var other => other } }));

    public static string[] Required(AgentTool tool) => tool.Parameters.Where(p => !p.Optional).Select(p => p.Name).ToArray();
}

/// <summary>Ready-made tools. The files stay inside one folder.</summary>
public static class AgentTools
{
    private const int MaximumFile = 1_000_000;

    public static AgentTool CurrentTime { get; } = new("current_time", "Gives the date and time of this computer.", [],
        (_, _) => Task.FromResult(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz, dddd", CultureInfo.InvariantCulture)));

    public static IReadOnlyList<AgentTool> ReadFiles(string folder) =>
    [
        new("list_files", "Lists the files of the work folder, with their size in bytes. Give a folder to list only that one.", [new("folder", "string", true)],
            (arguments, _) =>
            {
                var root = Root(folder);
                var start = Inside(root, arguments.TextOrNull("folder") ?? ".");
                if (!Directory.Exists(start)) throw new InvalidOperationException("This folder does not exist.");
                var files = new DirectoryInfo(start).EnumerateFiles("*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint })
                    .Take(1000).Select(f => $"{Path.GetRelativePath(root, f.FullName).Replace('\\', '/')} ({f.Length})").ToArray();
                return Task.FromResult(files.Length == 0 ? "The folder is empty." : string.Join('\n', files));
            }),
        new("read_file", "Reads a text file of the work folder.", [new("path", "string")],
            async (arguments, token) =>
            {
                var path = Inside(Root(folder), arguments.Text("path"));
                if (!File.Exists(path)) throw new InvalidOperationException("This file does not exist.");
                if (new FileInfo(path).Length > MaximumFile) throw new InvalidOperationException($"This file is larger than {MaximumFile} bytes.");
                return await File.ReadAllTextAsync(path, token);
            })
    ];

    /// <summary>Each writing needs an approval.</summary>
    public static AgentTool WriteFile(string folder) => new("write_file", "Writes a text file in the work folder. An existing file is replaced.",
        [new("path", "string"), new("content", "string")],
        async (arguments, token) =>
        {
            var path = Inside(Root(folder), arguments.Text("path"));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, arguments.Text("content"), token);
            return "The file is written.";
        }, NeedsApproval: true);

    private static string Root(string folder) => Directory.CreateDirectory(folder).FullName;

    /// <summary>Refuses a path that leaves the folder, directly or through a link.</summary>
    private static string Inside(string root, string path)
    {
        // A model can write a path of Windows on any system, where it would become a strange name.
        path = path.Replace('\\', '/');
        var full = Path.GetFullPath(Path.Combine(root, path));
        var relative = Path.GetRelativePath(root, full);
        if (path is [_, ':', ..] || Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("This path is outside the work folder.");
        for (var current = full; current.Length > root.Length; current = Path.GetDirectoryName(current)!)
        {
            if (Path.Exists(current) && File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint)) throw new InvalidOperationException("Links are not followed.");
        }
        return full;
    }
}
