using System.ComponentModel;
using MCPSoftMaker.Core;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace MCPSoftMaker.Mcp;

/// <summary>What Claude can do with MCPSoftMaker. The open interface shows each change within two seconds.</summary>
[McpServerToolType]
public sealed class SoftMakerTools(MetadataStore store, DesignService design, ProjectService projects)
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

    [McpServerTool(Name = "list_options", ReadOnly = true), Description("Lists the languages, frameworks with their licenses, storage kinds, controls and function steps.")]
    public static string ListOptions() =>
        "Frameworks (id, language, type, license):\n" +
        string.Join('\n', Catalog.Frameworks.Select(f => $"- {f.Id}: {f.Language}, {f.Type}, {f.License}")) +
        "\n\nStorage: " + string.Join(", ", Catalog.StorageKinds) +
        string.Concat(Enum.GetValues<ProjectType>().Select(t =>
            $"\n\n{t} screens: {string.Join(", ", Catalog.ScreenKinds(t))}\n{t} controls: {string.Join(", ", Catalog.ControlsFor(t).Select(c => c.Kind))}")) +
        "\n\nFunction steps: " + string.Join(", ", Catalog.Nodes.Select(n => n.Kind));

    [McpServerTool(Name = "get_design", ReadOnly = true), Description("Returns the complete design of a project: screens, controls, links, data and functions.")]
    public string GetDesign([Description("Project name")] string project) => Run(() => DesignDocument.Build(design, Project(project)));

    [McpServerTool(Name = "create_project"), Description("Creates a project on the local disk, with its first files and a Git repository. Never overwrites an existing folder.")]
    public async Task<string> CreateProject(
        [Description("Project name: letters, digits, '-' or '_'")] string name,
        [Description("Full path of the folder that will contain the project folder")] string parentFolder,
        [Description("Framework id from list_options")] string framework,
        [Description("What the program does")] string description = "",
        [Description("Optional address of an existing GitHub repository")] string remoteUrl = "",
        [Description("For a GUI: Windows, Mdi or Workspace")] string navigation = "",
        [Description("Optional storage kind from list_options")] string storage = "",
        CancellationToken cancellationToken = default)
    {
        try
        {
            var info = Catalog.Frameworks.FirstOrDefault(f => f.Id == framework)
                ?? throw new InvalidOperationException("Unknown framework: use an id from list_options.");
            if (storage.Length > 0 && !Catalog.StorageKinds.Contains(storage))
            {
                throw new InvalidOperationException($"Storage kinds: {string.Join(", ", Catalog.StorageKinds)}.");
            }
            NavigationMode? mode = navigation.Length == 0 ? null
                : Enum.TryParse<NavigationMode>(navigation, true, out var parsed) ? parsed
                : throw new InvalidOperationException("Navigation: Windows, Mdi or Workspace.");
            var created = await projects.CreateAsync(new NewProjectOptions
            {
                Name = name, ParentFolder = parentFolder, Description = description, RemoteUrl = remoteUrl,
                Language = info.Language, Framework = info.Id, Type = info.Type, Navigation = mode, Storage = storage,
                InstallExtensions = false
            }, token: cancellationToken);
            return $"{name} was created in {created.Project.Folder}." +
                   string.Concat(created.Warnings.Select(w => $"\nWarning: {w}"));
        }
        catch (InvalidOperationException exception)
        {
            throw new McpException(exception.Message);
        }
    }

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
            var page = Screen(owner, screen);
            var control = design.AddControl(owner, page, kind, x, y, name, text.Length > 0 ? text : null);
            if (width > 0) control.Width = width;
            if (height > 0) control.Height = height;
            control.Notes = notes;
            DesignService.KeepInside(page, control);
            store.Update(control);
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
        [Description("One step per item: kind | target | detail. The target is Screen.Control, a screen, a data source or empty.")] string[] steps,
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

    [McpServerTool(Name = "get_next_request"), Description("Takes the oldest request that the user left for Claude Code in the interface. Do the work in the project folder, then call complete_request.")]
    public string GetNextRequest([Description("Project name, or empty for any project")] string project = "") =>
        Run(() =>
        {
            foreach (var owner in project.Length > 0 ? [Project(project)] : store.Projects())
            {
                foreach (var request in store.Requests(owner.Id).Where(r => r.Status == RequestStatus.Pending))
                {
                    if (!store.TryStart(request)) continue;
                    DesignDocument.Write(design, owner);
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
        return $"screen:{Screen(project, name).Id}";
    }

    // Only the message of an McpException reaches Claude.
    private static string Run(Func<string> action)
    {
        try
        {
            return action();
        }
        catch (InvalidOperationException exception)
        {
            throw new McpException(exception.Message);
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
