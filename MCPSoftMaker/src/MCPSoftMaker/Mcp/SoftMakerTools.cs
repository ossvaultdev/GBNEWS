using System.ComponentModel;
using MCPSoftMaker.Core;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace MCPSoftMaker.Mcp;

/// <summary>What Claude can do with MCPSoftMaker. The open interface shows each change within two seconds.</summary>
[McpServerToolType]
public sealed class SoftMakerTools(MetadataStore store, DesignService design, ProjectService projects, PackageService packages, ModelService models, FinanceService finance, AgentService agents)
{
    [McpServerTool(Name = "open_interface"), Description("Opens the MCPSoftMaker graphical interface on the user's computer.")]
    public static string OpenInterface()
    {
        McpHost.OpenInterface();
        return "The MCPSoftMaker window is opening.";
    }

    [McpServerTool(Name = "list_projects", ReadOnly = true), Description("Lists the projects with their folder, type and number of waiting requests.")]
    public string ListProjects()
    {
        var lines = store.Projects().Select(p =>
            $"- {p.Name}: {Catalog.Describe(p.Type)}, {Catalog.Framework(p.Framework).Name}, {p.Folder}, " +
            $"{store.Requests(p.Id).Count(r => r.Status == RequestStatus.Pending)} waiting requests").ToArray();
        return lines.Length > 0 ? string.Join('\n', lines) : "There is no project yet.";
    }

    [McpServerTool(Name = "list_applications", ReadOnly = true), Description("Lists the finalized programs that the user starts from the APPLICATIONS page.")]
    public string ListApplications()
    {
        var projects = store.Projects().ToDictionary(p => p.Id);
        var lines = store.Apps().Where(a => projects.ContainsKey(a.ProjectId)).Select(a => $"- {projects[a.ProjectId].Name} {a.Version}, finalized on {a.FinishedAt:yyyy-MM-dd}. {a.Notes}".TrimEnd()).ToArray();
        return lines.Length > 0 ? string.Join('\n', lines) : "No program is finalized yet. The user does it in the RUN tab.";
    }

    [McpServerTool(Name = "list_examples", ReadOnly = true), Description("Lists the ready examples that import_project can bring in, with their framework and what they hold.")]
    public static string ListExamples() => PackageService.Examples() is { Count: > 0 } examples
        ? string.Join('\n', examples.Select(e => $"- {e.Name} ({e.Document.Category}, {e.Document.Framework}, {(e.HasCode ? "working program" : "design to write")}): {e.Document.Description}"))
        : "The examples are not installed.";

    [McpServerTool(Name = "import_project"), Description("Creates a project from an example of list_examples, or from a .softmaker file exported by MCPSoftMaker. Never overwrites an existing folder. The code of a file can come from anybody: read it before running it.")]
    public Task<string> ImportProject(
        [Description("Name of an example, or full path of a .softmaker file")] string source,
        [Description("Full path of the folder that will contain the project folder")] string parentFolder,
        [Description("Name of the new project; empty for the original one")] string name = "", CancellationToken cancellationToken = default) =>
        RunAsync(async () =>
        {
            var example = PackageService.Examples().FirstOrDefault(e => e.Name.Equals(source.Trim(), StringComparison.OrdinalIgnoreCase));
            if (example is null && !Path.IsPathFullyQualified(source)) throw new InvalidOperationException($"No example is named \"{source}\". Use list_examples, or give the full path of a file.");
            return Created(await packages.ImportAsync(example?.Folder ?? source, parentFolder, name, token: cancellationToken));
        });

    [McpServerTool(Name = "inspect_external_project", ReadOnly = true), Description("Looks at a folder of code written outside MCPSoftMaker and reports whether MCPSoftMaker can import it, with the language, framework and type it recognized. Reads files to recognize them; never runs them.")]
    public static string InspectExternalProject([Description("Full path of the folder of existing code")] string sourceFolder) =>
        Run(() =>
        {
            var found = ImportService.Inspect(sourceFolder);
            return $"{found.Headline}\nLanguage: {found.LanguageName}\nFramework: {(found.FrameworkName.Length > 0 ? found.FrameworkName : "not recognized")} ({found.Framework})\n" +
                   $"Type: {found.TypeName}\nSource files: {found.Files}\n" + string.Join('\n', found.Reasons.Select(r => "- " + r));
        });

    [McpServerTool(Name = "import_external_project"), Description("Imports a program written outside MCPSoftMaker: it copies the folder into a new project, starts a Git repository and, with a remote address, pushes to GitHub. Call inspect_external_project first. Build output, caches and files that can hold secrets are left out. Read the code before running it.")]
    public Task<string> ImportExternalProject(
        [Description("Full path of the folder of existing code")] string sourceFolder,
        [Description("Full path of the folder that will contain the new project folder")] string parentFolder,
        [Description("Name of the new project; empty keeps the folder name")] string name = "",
        [Description("Framework id from list_options; empty uses the recognized one")] string framework = "",
        [Description("Optional address of an empty GitHub repository to save to")] string remoteUrl = "",
        CancellationToken cancellationToken = default) =>
        RunAsync(async () =>
        {
            var found = ImportService.Inspect(sourceFolder);
            var chosen = framework.Length > 0
                ? Catalog.Frameworks.FirstOrDefault(f => f.Id == framework) ?? throw new InvalidOperationException("Unknown framework: use an id from list_options.")
                : found.Framework.Length > 0 ? Catalog.Framework(found.Framework) : throw new InvalidOperationException($"{found.Headline} Give a framework id with 'framework' to import it anyway.");
            var created = await new ImportService(projects).ImportAsync(new ImportOptions
            {
                SourceFolder = sourceFolder, Name = name.Trim().Length > 0 ? name : Path.GetFileName(sourceFolder.TrimEnd('\\', '/')),
                ParentFolder = parentFolder, Language = chosen.Language, Framework = chosen.Id, Type = chosen.Type,
                License = chosen.License, RemoteUrl = remoteUrl, AutoSync = remoteUrl.Length > 0
            }, token: cancellationToken);
            return Created(created);
        });

    [McpServerTool(Name = "export_project"), Description("Writes a project to one .softmaker file, to keep it or to give it to somebody. Files ignored by Git and files that hold secrets are left out.")]
    public Task<string> ExportProject(
        string project, [Description("Full path of the .softmaker file to write. An existing file is refused")] string path,
        [Description("False to export the design without the source code")] bool withFiles = true, CancellationToken cancellationToken = default) =>
        RunAsync(async () =>
        {
            if (!path.EndsWith(PackageService.Extension, StringComparison.OrdinalIgnoreCase)) path += PackageService.Extension;
            if (File.Exists(path)) throw new InvalidOperationException($"{path} already exists. Choose another name.");
            var exported = await packages.ExportAsync(Project(project), path, withFiles, cancellationToken);
            return $"The design and {exported.Files} source files are in {exported.Path}." + (exported.LeftOut.Count > 0 ? $" Left out: {string.Join(", ", exported.LeftOut)}." : "");
        });

    [McpServerTool(Name = "duplicate_project"), Description("Copies a project, with its design and its source code, into a new folder beside the original.")]
    public Task<string> DuplicateProject(string project, [Description("Name of the copy")] string name, CancellationToken cancellationToken = default) =>
        RunAsync(async () => Created(await packages.DuplicateAsync(Project(project), name, token: cancellationToken)));

    [McpServerTool(Name = "list_options", ReadOnly = true), Description("Lists the languages, frameworks with their licenses, storage kinds, controls and function steps.")]
    public static string ListOptions() =>
        "Frameworks (id, language, type, license):\n" +
        string.Join('\n', Catalog.Frameworks.Select(f => $"- {f.Id}: {f.Language}, {f.Type}, {f.License}")) +
        "\n\nStorage: " + string.Join(", ", Catalog.StorageKinds) +
        string.Concat(Enum.GetValues<ProjectType>().Select(t =>
            $"\n\n{t} screens: {string.Join(", ", Catalog.ScreenKinds(t))}\n{t} controls: {string.Join(", ", Catalog.ControlsFor(t).Select(c => c.Kind))}")) +
        "\n\nFunction steps: " + string.Join(", ", Catalog.Nodes.Select(n => n.Kind)) +
        "\n\nReady-made screens: " + string.Join(", ", DomainService.Domains.Select(d => d.Name)) +
        "\n\nSecurity (C#): library, obfuscate, antitamper";

    [McpServerTool(Name = "get_design", ReadOnly = true), Description("Returns the complete design of a project: screens, controls, links, data and functions.")]
    public string GetDesign([Description("Project name")] string project) => Run(() => DesignDocument.Build(design, Project(project)));

    [McpServerTool(Name = "create_project"), Description("Creates a project on the local disk, with its first files and a Git repository. Never overwrites an existing folder.")]
    public Task<string> CreateProject(
        [Description("Project name: letters, digits, '-' or '_'")] string name,
        [Description("Full path of the folder that will contain the project folder")] string parentFolder,
        [Description("Framework id from list_options")] string framework,
        [Description("What the program does")] string description = "",
        [Description("Optional address of an existing GitHub repository")] string remoteUrl = "",
        [Description("For a GUI: Windows, Mdi or Workspace. For a mobile application: Stack or BottomTabs")] string navigation = "",
        [Description("Optional storage kind from list_options")] string storage = "",
        [Description("True to add a C# REST API server beside the program")] bool apiServer = false,
        [Description("True to add the financial functions and their screens")] bool financial = false,
        [Description("Optional ready-made screens: Science, Administration, Video and audio editing, Video game")] string[]? readyScreens = null,
        [Description("Optional security, comma-separated (C#): library (ciphers, TCP, post-quantum ML-KEM), obfuscate (hide strings), antitamper (no debugger, checks its own file)")] string security = "",
        CancellationToken cancellationToken = default) =>
        RunAsync(async () =>
        {
            var info = Catalog.Frameworks.FirstOrDefault(f => f.Id == framework)
                ?? throw new InvalidOperationException("Unknown framework: use an id from list_options.");
            if (storage.Length > 0 && !Catalog.StorageKinds.Contains(storage))
            {
                throw new InvalidOperationException($"Storage kinds: {string.Join(", ", Catalog.StorageKinds)}.");
            }
            NavigationMode? mode = navigation.Length == 0 ? null
                : Enum.TryParse<NavigationMode>(navigation, true, out var parsed) ? parsed
                : throw new InvalidOperationException("Navigation: Windows, Mdi, Workspace, Stack or BottomTabs.");
            var created = await projects.CreateAsync(new NewProjectOptions
            {
                Name = name, ParentFolder = parentFolder, Description = description, RemoteUrl = remoteUrl,
                Language = info.Language, Framework = info.Id, Type = info.Type, Navigation = mode, Storage = storage,
                ApiServer = apiServer, Finance = financial, Domains = readyScreens ?? [], InstallExtensions = false,
                Security = CheckSecurity(security, info.Language)
            }, token: cancellationToken);
            return Created(created);
        });

    private static readonly string[] SecurityOptions = ["library", "obfuscate", "antitamper"];

    private static string CheckSecurity(string security, string language)
    {
        var chosen = security.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToLowerInvariant()).ToArray();
        if (chosen.FirstOrDefault(s => !SecurityOptions.Contains(s)) is { } unknown)
            throw new InvalidOperationException($"Security options: {string.Join(", ", SecurityOptions)}. Unknown: {unknown}.");
        if (chosen.Length > 0 && language != "csharp" && language != "rust")
            throw new InvalidOperationException("The security library is written for C# and Rust projects.");
        if (language == "rust" && chosen.Any(s => s != "library"))
            throw new InvalidOperationException("For Rust, only the security library is available; obfuscate and antitamper are for C#.");
        return string.Join(',', chosen);
    }

    [McpServerTool(Name = "add_security"), Description("Adds the homemade security to an existing C# project: library (ciphers, TCP over IPv4 and IPv6 with optional TLS, post-quantum ML-KEM), obfuscate (hide the plain text strings when the program is finalized), antitamper (the finished program refuses a debugger and checks its own file). Pass the wanted options comma-separated.")]
    public string AddSecurity(string project, [Description("Comma-separated: library, obfuscate, antitamper")] string options) =>
        Run(() =>
        {
            var owner = Project(project);
            var wanted = CheckSecurity(options, owner.Language);
            if (wanted.Length == 0) throw new InvalidOperationException($"Choose at least one of: {string.Join(", ", SecurityOptions)}.");
            var set = owner.Security.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Concat(wanted.Split(',')).Distinct().ToArray();
            owner.Security = string.Join(',', set);
            store.Update(owner);
            SecurityService.PrepareProject(owner);
            return $"Security on {owner.Name}: {owner.Security}. The library is in src/{owner.Code}.Security. " +
                   "Call Protection.Guard() at the start of the program; obfuscation and the tamper seal are applied when you finalize.";
        });

    private static string Created(CreatedProject created) =>
        $"{created.Project.Name} was created in {created.Project.Folder}." + string.Concat(created.Warnings.Select(w => $"\nWarning: {w}"));

    [McpServerTool(Name = "add_screen"), Description("Adds a window, web page or API resource to a design.")]
    public string AddScreen(string project, [Description("Screen kind from list_options")] string kind, string name, string notes = "") =>
        Run(() => $"Screen {design.AddScreen(Project(project), kind, name, notes).Name} added.");

    [McpServerTool(Name = "add_control"), Description("Places a control on a screen, or an endpoint in an API resource (kind is the HTTP method and text the route). Positions are in pixels from the top left corner.")]
    public string AddControl(
        string project, string screen, [Description("Control kind from list_options")] string kind, string name,
        double x, double y, string text = "", [Description("0 keeps the usual size")] double width = 0,
        [Description("0 keeps the usual size")] double height = 0, [Description("What the control does")] string notes = "") =>
        Run(() =>
        {
            var owner = Project(project);
            var control = design.AddControl(
                owner, Screen(owner, screen), kind, x, y, name, text.Length > 0 ? text : null, width, height, notes);
            return $"{control.Kind} {control.Name} added to {screen}.";
        });

    [McpServerTool(Name = "link_screens"), Description("Links two screens, optionally through the control that opens the second one.")]
    public string LinkScreens(string project, string from, string to, string control = "", string label = "") =>
        Run(() =>
        {
            var owner = Project(project);
            var source = Screen(owner, from);
            design.LinkScreens(owner, source, Screen(owner, to), control.Length > 0 ? Control(source, control) : null, label);
            return $"{from} now opens {to}.";
        });

    [McpServerTool(Name = "add_data_source"), Description("Adds a database or a file to a design. It does not create the file.")]
    public string AddDataSource(
        string project, [Description("Storage kind from list_options")] string kind, string name,
        [Description("One table per line, such as: Customers: Id integer, Name text. Types: integer, real, text, boolean, date.")] string tables = "") =>
        Run(() => $"{design.AddDataSource(Project(project), kind, name, tables).Name} added.");

    [McpServerTool(Name = "add_function"), Description("Adds a function made of steps that run one after the other.")]
    public string AddFunction(
        string project, string name,
        [Description("One step per item: kind | target | detail. The target is Screen.Control, a screen, a data source, an AI model or empty.")] string[] steps,
        string notes = "") =>
        Run(() =>
        {
            var owner = Project(project);
            // Every step is checked before anything is written.
            var parsed = steps.Select(step =>
            {
                var parts = step.Split('|', 3, StringSplitOptions.TrimEntries);
                var kind = Catalog.Nodes.FirstOrDefault(n => n.Kind.Equals(parts[0], StringComparison.OrdinalIgnoreCase))?.Kind
                    ?? throw new InvalidOperationException($"Unknown step \"{parts[0]}\". Steps: {string.Join(", ", Catalog.Nodes.Select(n => n.Kind))}.");
                return (Kind: kind, Target: parts.Length > 1 ? Target(owner, parts[1]) : "", Detail: parts.Length > 2 ? parts[2] : "");
            }).ToArray();

            var function = design.AddFunction(owner, name, notes);
            FunctionNode? previous = null;
            for (var index = 0; index < parsed.Length; index++)
            {
                var node = design.AddNode(function, parsed[index].Kind, 40 + index % 4 * 220, 40 + index / 4 * 120,
                    parsed[index].Target, parsed[index].Detail);
                if (previous is not null) design.LinkNodes(function, previous, node);
                previous = node;
            }
            return $"Function {function.Name} added with {parsed.Length} steps.";
        });

    [McpServerTool(Name = "create_text_generator"), Description("Trains a small language model on the user's own texts, on this computer, and adds it to the project as portable C# code. Takes the given number of minutes. It imitates a style: it does not know facts or answer questions.")]
    public Task<string> CreateTextGenerator(
        string project, string name, [Description("Full path of a text file, or of a folder of .txt and .md files")] string dataPath,
        [Description("1 to 60")] double minutes = 2, [Description("Small, Medium or Large")] string size = "Small", CancellationToken cancellationToken = default) =>
        TrainAsync(project, name, dataPath, () =>
        {
            if (!(minutes is >= 0.05 and <= 60)) throw new InvalidOperationException("Use 1 to 60 minutes.");
            var chosen = ModelService.Sizes.FirstOrDefault(s => s.Name.Equals(size, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException("Sizes: Small, Medium or Large.");
            var trained = ModelService.TrainGenerator(ModelService.ReadText(dataPath), chosen, TimeSpan.FromMinutes(minutes), null, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return trained;
        });

    [McpServerTool(Name = "create_text_classifier"), Description("Trains a model that sorts texts into categories, from a CSV file, and adds it to the project as portable C# code.")]
    public Task<string> CreateTextClassifier(
        string project, string name, [Description("Full path of a CSV file whose first line names the columns")] string dataPath,
        string textColumn, string labelColumn, CancellationToken cancellationToken = default) =>
        TrainAsync(project, name, dataPath, () => ModelService.TrainClassifier(
            ModelService.Examples(ModelService.ReadSheet(dataPath), textColumn, labelColumn), null, cancellationToken));

    [McpServerTool(Name = "add_ollama_model"), Description("Adds the C# client of an existing large model (LLM, or multimodal) run by Ollama. It does not download the model.")]
    public string AddOllamaModel(string project, string name, [Description("Name in Ollama, such as llama3.2")] string ollamaModel) =>
        Run(() =>
        {
            var owner = Project(project);
            return $"Added. In C#: {ModelProject.Usage(owner, models.AddOllama(owner, name, ollamaModel))}";
        });

    [McpServerTool(Name = "create_api_server"), Description("Adds a C# REST API server to the project, with one route for each of its AI models, or updates these routes.")]
    public string CreateApiServer(string project) =>
        Run(() => $"The server is in {models.CreateServer(Project(project))}. Start it with dotnet run: it listens on http://127.0.0.1:5080.");

    [McpServerTool(Name = "add_financial_frame"), Description("Adds the financial functions of LM Market Pulse as a C# library (prices, 12 forecast models, technical indicators, news sentiment, economic series, dividends) and the screens that use them. For a complete ready-made program, use create_project with the framework marketpulse instead.")]
    public string AddFinancialFrame(string project) =>
        Run(() => $"Added. The design now holds {finance.AddFrame(Project(project)).Name}; get_design shows how to call the functions.");

    [McpServerTool(Name = "add_ready_screens"), Description("Draws ready-made screens with their functions, to change afterwards: Science, Administration, Finance, Video and audio editing, Video game.")]
    public string AddReadyScreens(string project, [Description("One of the five names")] string domain) =>
        Run(() => $"Added, starting with {new DomainService(design).AddScreens(Project(project), domain).Name}. get_design shows the screens, the functions and the rules to respect.");

    [McpServerTool(Name = "create_agent"), Description("Adds an AI agent to the user's program, as C# code: a simple one, or a recursive one that gives work to other agents. The same name changes its parameters.")]
    public string CreateAgent(
        string project, [Description("Name of its C# class")] string name, [Description("What the agent does, and how")] string instructions,
        [Description("True when it can give parts of its work to other agents")] bool recursive = false,
        [Description("Claude (the user needs an API key, and pays for it) or Ollama (free, on this computer)")] string provider = AgentService.Claude,
        [Description("Such as claude-opus-5-6 or qwen3; empty for the default")] string model = "", [Description("Claude only: low, medium, high, xhigh, max")] string effort = "",
        [Description("Its own tools, one per line: name(parameter:type, other:int?): description. Write ! before the colon when the person must approve each use")] string tools = "",
        bool readFiles = false, bool writeFiles = false, [Description("Work folder for the files")] string folder = "agent-files",
        int maxTurns = 20, [Description("Recursive: levels of agents, 1 to 5")] int maxDepth = 2, [Description("Recursive: agents in all")] int maxAgents = 8,
        int totalTokens = 200_000, int answerTokens = 16_000, int minutes = 10, int parallel = 3, [Description("True to draw its screen in the design")] bool screen = true) =>
        Run(() =>
        {
            var target = Project(project);
            var agent = agents.Add(target, new AgentDefinition
            {
                Name = name, Instructions = instructions, Recursive = recursive, Provider = provider, Effort = effort, Tools = tools, ReadFiles = readFiles, WriteFiles = writeFiles,
                Model = model.Length > 0 ? model : provider == AgentService.Ollama ? AgentService.OllamaModels[0] : AgentService.ClaudeModels[0],
                Folder = folder, MaxTurns = maxTurns, MaxDepth = maxDepth, MaxAgents = maxAgents, TotalTokens = totalTokens, AnswerTokens = answerTokens,
                Minutes = minutes, Parallel = parallel, Screen = screen
            });
            return $"{agent.Kind} {agent.Name} is in the project. {agent.Details} Try it: dotnet run --project src/{target.Code}.AgentApp -- {agent.Name} \"task\"";
        });

    [McpServerTool(Name = "add_skill"), Description("Adds a Claude Code skill to a project, in .claude/skills. Never replaces an existing one.")]
    public string AddSkill(
        string project, [Description("Small letters, digits and '-'")] string name, [Description("What it does and when Claude must use it")] string description,
        [Description("What Claude must do; $ARGUMENTS holds what the user writes after the name")] string instructions,
        [Description("Tools used without asking, such as Read, Bash(git log:*)")] string allowedTools = "", string argumentHint = "",
        [Description("True when only the user starts it")] bool manualOnly = false, [Description("True to run it in a sub-agent")] bool isolated = false,
        string model = "", string effort = "") =>
        AddTool(project, new()
        {
            Kind = ClaudeToolKind.Skill, Name = name, Description = description, Instructions = instructions, Tools = allowedTools, ArgumentHint = argumentHint,
            ManualOnly = manualOnly, Isolated = isolated, Model = model, Effort = effort
        });

    [McpServerTool(Name = "add_subagent"), Description("Adds a Claude Code sub-agent to a project, in .claude/agents. Never replaces an existing one.")]
    public string AddSubagent(
        string project, [Description("Small letters, digits and '-'")] string name, [Description("When Claude must give it work")] string description, string instructions,
        [Description("The only tools it may use; empty for all")] string tools = "", string model = "", string effort = "",
        [Description("default, acceptEdits, auto, dontAsk or plan")] string permissionMode = "", int? maxTurns = null) =>
        AddTool(project, new()
        {
            Kind = ClaudeToolKind.Agent, Name = name, Description = description, Instructions = instructions, Tools = tools, Model = model, Effort = effort,
            PermissionMode = permissionMode, MaxTurns = maxTurns
        });

    [McpServerTool(Name = "add_hook"), Description("Adds a hook to .claude/settings.json: an action that Claude Code runs by itself at an event. Use it only when the user asked for it.")]
    public string AddHook(
        string project, [Description("Event, such as PreToolUse, PostToolUse, SessionStart or Stop")] string eventName,
        [Description("The command, the question to the model, or the address")] string action,
        [Description("Filter, such as Edit|Write; empty for all")] string matcher = "", [Description("command, prompt, agent or http")] string type = "command",
        [Description("bash, powershell, or empty for the default")] string shell = "", [Description("Seconds")] int? timeout = null) =>
        AddTool(project, new()
        {
            Kind = ClaudeToolKind.Hook, Event = eventName, Action = action, Matcher = matcher, Handler = type, Shell = shell, Timeout = timeout
        });

    [McpServerTool(Name = "add_mcp_server"), Description("Declares an MCP server in .mcp.json: a new C# server written for the project (give serverTools), an existing program (give command) or a remote server (give url).")]
    public string AddMcpServer(
        string project, string name, string description = "",
        [Description("New server: one tool per line, such as find_customer(name:string, limit:int?): Finds the customers")] string serverTools = "",
        string command = "", [Description("One argument per line")] string arguments = "",
        [Description("One NAME=value per line; write secrets as ${NAME}")] string variables = "", string url = "", [Description("One Name: value per line")] string headers = "") =>
        AddTool(project, new()
        {
            Kind = ClaudeToolKind.McpServer, Name = name, Description = description, ServerTools = serverTools, Command = command, Arguments = arguments,
            Variables = variables, Address = url, Headers = headers,
            Source = url.Length > 0 ? McpServerSource.Remote : command.Length > 0 ? McpServerSource.Program : McpServerSource.NewServer
        });

    private string AddTool(string project, ClaudeToolOptions options) => Run(() =>
    {
        var target = Project(project);
        design.EnsureUnlocked(target.Id);
        return ClaudeTools.Add(target, options);
    });

    [McpServerTool(Name = "get_next_request"), Description("Takes the oldest request that the user left for Claude Code in the interface. Do the work in the project folder, then call complete_request.")]
    public string GetNextRequest([Description("Project name, or empty for any project")] string project = "") =>
        Run(() =>
        {
            foreach (var owner in project.Length > 0 ? [Project(project)] : store.Projects().Where(p => Directory.Exists(p.Folder)))
            {
                foreach (var request in store.Requests(owner.Id).Where(r => r.Status == RequestStatus.Pending))
                {
                    // Written first: a request taken without its design would stay "Running" forever.
                    DesignDocument.Write(design, owner);
                    if (!store.TryStart(request)) continue;
                    return $"Request {request.Id}\nProject folder: {owner.Folder}\n\n{DesignDocument.Prompt(request.Prompt)}";
                }
            }
            return "No request is waiting.";
        });

    [McpServerTool(Name = "complete_request"), Description("Records the result of a request taken with get_next_request.")]
    public string CompleteRequest(long requestId, bool success, [Description("Short summary for the user")] string summary) =>
        Run(() =>
        {
            var request = store.Find<ClaudeRequest>(requestId) ?? throw new InvalidOperationException("Unknown request.");
            if (request.Status != RequestStatus.Running)
            {
                throw new InvalidOperationException("This request is not being processed.");
            }
            projects.Finish(request, success, summary);
            return "Result recorded.";
        });

    private Task<string> TrainAsync(string project, string name, string dataPath, Func<TrainedModel> train) =>
        RunAsync(async () =>
        {
            // Checked first: a long training must not end with a refusal.
            var owner = Project(project);
            design.EnsureUnlocked(owner.Id);
            ModelProject.ClassName(owner, name);
            var trained = await Task.Run(train);
            var model = models.Add(owner, name, trained, dataPath);
            return $"{model.Name} was added. {model.Details}\nIn C#: {ModelProject.Usage(owner, model)}";
        });

    private SoftProject Project(string name) =>
        store.Projects().FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"No project is named \"{name}\". Use list_projects.");

    private Screen Screen(SoftProject project, string name) =>
        store.Screens(project.Id).FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"No screen is named \"{name}\". Use get_design.");

    private ScreenControl Control(Screen screen, string name) =>
        store.Controls(screen.Id).FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"{screen.Name} has no control named \"{name}\". Use get_design.");

    private string Target(SoftProject project, string name)
    {
        if (name.Length == 0) return "";
        var parts = name.Split('.', 2);
        if (parts.Length == 2) return $"control:{Control(Screen(project, parts[0]), parts[1]).Id}";
        if (store.DataSources(project.Id).FirstOrDefault(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) is { } data)
        {
            return $"data:{data.Id}";
        }
        if (store.Models(project.Id).FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) is { } model)
        {
            return $"model:{model.Id}";
        }
        return $"screen:{Screen(project, name).Id}";
    }

    // Only the message of an McpException reaches Claude.
    private static string Run(Func<string> action) => RunAsync(() => Task.FromResult(action())).GetAwaiter().GetResult();

    private static async Task<string> RunAsync(Func<Task<string>> action)
    {
        try
        {
            return await action();
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            throw new McpException(Failures.Explain(exception));
        }
    }
}

[McpServerPromptType]
public sealed class SoftMakerPrompts
{
    [McpServerPrompt(Name = "open"), Description("Opens the MCPSoftMaker interface.")]
    public static string Open() => "Open the MCPSoftMaker interface with the open_interface tool, then confirm in one sentence.";

    [McpServerPrompt(Name = "work"), Description("Processes the requests left in MCPSoftMaker.")]
    public static string Work() =>
        "Take the next MCPSoftMaker request with get_next_request, do the work in its project folder, build and test it, " +
        "then call complete_request. Continue until no request is waiting.";
}
