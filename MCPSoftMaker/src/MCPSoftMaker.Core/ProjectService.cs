namespace MCPSoftMaker.Core;

public sealed record NewProjectOptions
{
    public required string Name { get; init; }
    public string Description { get; init; } = "";
    public required string ParentFolder { get; init; }
    public string RemoteUrl { get; init; } = "";
    public bool AutoSync { get; init; } = true;
    public ProjectType Type { get; init; }
    public NavigationMode? Navigation { get; init; }
    public string Language { get; init; } = "csharp";
    public required string Framework { get; init; }
    public IReadOnlyList<string> Tools { get; init; } = [];
    public string Storage { get; init; } = "";
    public string License { get; init; } = "MIT";
    public string Author { get; init; } = "";
    public string Group { get; init; } = "GROUP 01";
    public bool Tests { get; init; } = true;
    public bool ContinuousIntegration { get; init; } = true;
    public bool Docker { get; init; }
    /// <summary>Adds a C# REST server beside the program, ready to serve the AI models of the project.</summary>
    public bool ApiServer { get; init; }
    /// <summary>Adds the financial functions of LM Market Pulse, with their screens.</summary>
    public bool Finance { get; init; }
    /// <summary>The security options, comma-separated: "library", "obfuscate", "antitamper".</summary>
    public string Security { get; init; } = "";
    /// <summary>Ready-made screens to draw: names from <see cref="DomainService.Domains"/>.</summary>
    public IReadOnlyList<string> Domains { get; init; } = [];
    /// <summary>The skills, sub-agents, hooks and MCP servers that Claude Code will find in the project.</summary>
    public IReadOnlyList<ClaudeToolOptions> ClaudeTools { get; init; } = [];
    public IReadOnlyList<AgentDefinition> Agents { get; init; } = [];
    public EditorInfo? Editor { get; init; }
    public bool InstallExtensions { get; init; } = true;
    /// <summary>The exported project or the example to bring in, instead of the first screens.</summary>
    internal ProjectPackage? Package { get; init; }
    /// <summary>A folder of code written outside MCPSoftMaker, copied into the project instead of scaffolding.</summary>
    internal string? ImportFolder { get; init; }
}

/// <param name="Warnings">Steps that failed without preventing the creation of the project.</param>
public sealed record CreatedProject(SoftProject Project, IReadOnlyList<string> Warnings);

public sealed class ProjectService(DesignService design)
{
    private readonly MetadataStore _store = design.Store;

    public async Task<CreatedProject> CreateAsync(
        NewProjectOptions options, IProgress<string>? progress = null, CancellationToken token = default)
    {
        var name = Names.Project(options.Name);
        var framework = Catalog.Framework(options.Framework);
        if (framework.Language != options.Language || framework.Type != options.Type)
        {
            throw new InvalidOperationException($"{framework.Name} cannot create this type of project in this language.");
        }
        foreach (var tool in options.ClaudeTools) ClaudeTools.Check(tool);
        foreach (var agent in options.Agents) AgentService.Check(agent);
        foreach (var domain in options.Domains) DomainService.Find(domain);
        var navigation = options.Navigation ?? Catalog.NavigationFor(options.Type)[0];
        if (!Catalog.NavigationFor(options.Type).Contains(navigation))
        {
            throw new InvalidOperationException("This navigation does not fit the type of project.");
        }
        if (!Path.IsPathFullyQualified(options.ParentFolder))
        {
            throw new InvalidOperationException("Choose the full path of the folder that will contain the project.");
        }
        var remote = options.RemoteUrl.Trim();
        if (remote.Length > 0)
        {
            GitService.ValidateRemote(remote);
        }

        var folder = Path.GetFullPath(Path.Combine(options.ParentFolder, name));
        if (Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any())
        {
            throw new InvalidOperationException($"{folder} already exists and is not empty. Choose another name or folder.");
        }
        if (_store.Projects().Any(x => x.Folder.Equals(folder, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"A project already uses {folder}. Remove it from the list first.");
        }

        var project = new SoftProject
        {
            Name = name, Description = options.Description.Trim(), Type = options.Type, Navigation = navigation,
            Language = options.Language, Framework = options.Framework, Tools = string.Join(", ", options.Tools),
            Folder = folder, RemoteUrl = remote, AutoSync = options.AutoSync && remote.Length > 0,
            Editor = options.Editor?.Id ?? "", License = options.License, Author = options.Author.Trim(),
            GroupName = options.Group.Trim().Length > 0 ? options.Group.Trim() : "GROUP 01",
            Security = string.Join(',', options.Security.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        };
        if (options.Package is { } package)
        {
            project.CodeName = package.CodeNameFor(name);
            try
            {
                return await WriteAsync(options, project, progress, token);
            }
            catch
            {
                // Nothing is left of a failed import: this folder was empty or absent before it.
                if (project.Id > 0) _store.Delete(project);
                Folders.Delete(folder);
                throw;
            }
        }
        return await WriteAsync(options, project, progress, token);
    }

    private async Task<CreatedProject> WriteAsync(NewProjectOptions options, SoftProject project, IProgress<string>? progress, CancellationToken token)
    {
        var (name, folder, remote) = (project.Name, project.Folder, project.RemoteUrl);
        var warnings = new List<string>();
        var importing = options.ImportFolder is { Length: > 0 };
        Directory.CreateDirectory(options.ParentFolder);
        if (remote.Length > 0 && !importing)
        {
            progress?.Report("Cloning the repository...");
            await GitService.CloneAsync(remote, folder, token);
        }
        else
        {
            Directory.CreateDirectory(folder);
            await Try("Git", async () =>
            {
                await GitService.InitializeAsync(folder, token);
                // An import keeps its own remote: the folder is new, so the remote is added here, not cloned from.
                if (remote.Length > 0) await GitService.AddRemoteAsync(folder, remote, token);
            });
        }

        if (importing)
        {
            progress?.Report("Copying the program...");
            var copied = ImportService.CopyInto(options.ImportFolder!, folder, token);
            warnings.Add($"{copied} file{(copied == 1 ? "" : "s")} were imported into {folder}.");
        }

        progress?.Report("Writing the project files...");
        var written = importing
            || options.Package is { Document.Complete: true }
            || Scaffolder.Write(project.ForCode(), options.Tests, options.ContinuousIntegration, options.Docker, options.Storage);
        options.Package?.CopyFiles(folder, token);
        if (!written)
        {
            warnings.Add("The repository already contains a program: its files were kept and no starting code was added.");
        }

        _store.Add(project);
        if (options.Package is not null) warnings.AddRange(options.Package.Restore(design, project));
        else AddFirstScreens(project);
        if (options.Storage.Length > 0)
        {
            design.AddDataSource(project, options.Storage, "MainData");
        }
        foreach (var domain in options.Domains) new DomainService(design).AddScreens(project, domain);
        if (options.Package is not null)
        {
            if (options.Finance && project.Framework != FinanceService.Application) FinanceService.AddLibrary(project);
        }
        else if (options.Finance || project.Framework == FinanceService.Application) new FinanceService(design).AddFrame(project);
        foreach (var agent in options.Agents) new AgentService(design).Add(project, agent);
        if (options.ApiServer) new ModelService(design).CreateServer(project);
        foreach (var tool in options.ClaudeTools)
        {
            // A cloned repository can already contain one with the same name.
            await Try(tool.Name, () =>
            {
                var result = ClaudeTools.Add(project, tool);
                progress?.Report(result);
                return Task.CompletedTask;
            });
        }
        if (project.SecurityLibrary) await Try("Security", () => { SecurityService.PrepareProject(project); return Task.CompletedTask; });
        DesignDocument.Write(design, project);

        await Try("Synchronization", async () =>
        {
            var result = await GitService.SynchronizeAsync(folder, $"Create {name} with MCPSoftMaker", token);
            progress?.Report(result);
        });

        if (options is { InstallExtensions: true, Editor: { } editor })
        {
            await Try("Extensions", async () =>
            {
                var extensions = EditorService.ExtensionsFor(project, options.Docker, [options.Storage]);
                var failures = await EditorService.InstallExtensionsAsync(editor, extensions, progress, token);
                if (failures.Count > 0)
                {
                    warnings.Add($"Extensions not installed: {string.Join(", ", failures)}.");
                }
            });
        }
        progress?.Report($"{name} is ready in {folder}.");
        return new CreatedProject(project, warnings);

        async Task Try(string step, Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (InvalidOperationException exception)
            {
                warnings.Add($"{step}: {exception.Message}");
            }
        }
    }

    public Task<string> SynchronizeAsync(SoftProject project, string message, CancellationToken token)
    {
        DesignDocument.Write(design, project);
        return GitService.SynchronizeAsync(project.Folder, message, token);
    }

    /// <summary>Sends a request to Claude Code and records its answer.</summary>
    public async Task<ClaudeResult> GenerateAsync(
        SoftProject project, ClaudeRequest request, IProgress<string>? progress, CancellationToken token)
    {
        if (!_store.TryStart(request))
        {
            throw new InvalidOperationException("This request is already being processed.");
        }
        try
        {
            DesignDocument.Write(design, project);
            var result = await ClaudeService.RunAsync(project, DesignDocument.Prompt(request.Prompt), progress, token);
            // A session that cannot be resumed would block every later request.
            // The user may have changed the workspace settings in the meantime: only this value is replaced.
            if (_store.Find<SoftProject>(project.Id) is { } current)
            {
                current.ClaudeSession = result.Success ? result.Session : "";
                _store.Update(current);
            }
            Finish(request, result.Success, result.Text);
            return result;
        }
        catch (Exception exception)
        {
            Finish(request, false, exception is OperationCanceledException ? "Stopped by the user." : exception.Message);
            throw;
        }
    }

    public void Finish(ClaudeRequest request, bool success, string result)
    {
        request.Status = success ? RequestStatus.Done : RequestStatus.Failed;
        request.Result = result;
        _store.Update(request);
    }

    private void AddFirstScreens(SoftProject project)
    {
        (string Kind, string Name)[] screens = project.Navigation switch
        {
            NavigationMode.Windows => [("Window", "MainWindow")],
            NavigationMode.Mdi => [("MDI container", "MainWindow"), ("MDI child", "Document")],
            NavigationMode.Workspace => [("Window", "MainWindow"), ("Workspace", "HomeWorkspace")],
            NavigationMode.Pages => [("Page", "Home")],
            NavigationMode.Stack => [("Screen", "HomeScreen")],
            NavigationMode.BottomTabs => [("Tab", "HomeTab"), ("Tab", "SettingsTab")],
            _ => [("Resource", "Status")]
        };
        var added = screens.Select(x => design.AddScreen(project, x.Kind, x.Name)).ToArray();
        if (added.Length > 1)
        {
            design.LinkScreens(project, added[0], added[1]);
        }
        if (project.Type == ProjectType.WebApi)
        {
            design.AddControl(project, added[0], "GET", 40, 40, "GetStatus", "/api/status");
        }
    }
}
