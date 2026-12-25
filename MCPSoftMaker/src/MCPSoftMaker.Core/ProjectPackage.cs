using System.IO.Compression;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MCPSoftMaker.Core;

public sealed record PackageControl
{
    public string Kind { get; init; } = "";
    public string Name { get; init; } = "";
    public string? Text { get; init; }
    public string Notes { get; init; } = "";
    public double X { get; init; }
    public double Y { get; init; }
    /// <summary>0 keeps the usual size of this kind of control.</summary>
    public double Width { get; init; }
    public double Height { get; init; }
}

public sealed record PackageScreen
{
    public string Name { get; init; } = "";
    public string Kind { get; init; } = "";
    public string Notes { get; init; } = "";
    public double Width { get; init; } = 800;
    public double Height { get; init; } = 500;
    public double MapX { get; init; }
    public double MapY { get; init; }
    public IReadOnlyList<PackageControl> Controls { get; init; } = [];
}

public sealed record PackageLink
{
    public string From { get; init; } = "";
    public string To { get; init; } = "";
    /// <summary>The control of the first screen that opens the second one.</summary>
    public string Control { get; init; } = "";
    public string Label { get; init; } = "";
}

public sealed record PackageStep
{
    public string Kind { get; init; } = "";
    /// <summary>Empty, or "control:Screen.Control", "screen:Name", "data:Name" or "model:Name".</summary>
    public string Target { get; init; } = "";
    public string Detail { get; init; } = "";
    public double X { get; init; }
    public double Y { get; init; }
}

/// <summary>Goes from one step to another, by their places in the list, from 0.</summary>
public sealed record PackageStepLink
{
    public int From { get; init; }
    public int To { get; init; }
    public string Label { get; init; } = "";
}

public sealed record PackageFunction
{
    public string Name { get; init; } = "";
    public string Notes { get; init; } = "";
    public IReadOnlyList<PackageStep> Steps { get; init; } = [];
    public IReadOnlyList<PackageStepLink> Links { get; init; } = [];
}

public sealed record PackageData
{
    public string Name { get; init; } = "";
    public string Kind { get; init; } = "";
    public string Location { get; init; } = "";
    public string Tables { get; init; } = "";
    public string Notes { get; init; } = "";
}

public sealed record PackageModel
{
    public string Name { get; init; } = "";
    public string Kind { get; init; } = "";
    public string Source { get; init; } = "";
    public string Details { get; init; } = "";
    public string Notes { get; init; } = "";
}

/// <summary>The whole design of a project, without anything that belongs to one computer. Objects refer to each other by name.</summary>
public sealed record PackageDocument
{
    public const int CurrentFormat = 1;
    public int Format { get; init; } = CurrentFormat;
    public string Name { get; init; } = "";
    /// <summary>The name used in the source code of the package, when it is not the one of the project.</summary>
    public string CodeName { get; init; } = "";
    public string Description { get; init; } = "";
    /// <summary>For an example: its field, and what it teaches.</summary>
    public string Category { get; init; } = "";
    public string Guide { get; init; } = "";
    public ProjectType Type { get; init; }
    public NavigationMode Navigation { get; init; }
    public string Language { get; init; } = "";
    public string Framework { get; init; } = "";
    public string Tools { get; init; } = "";
    public string License { get; init; } = "MIT";
    public string Author { get; init; } = "";
    /// <summary>True when the package holds every file of the project. Otherwise its files are added to the starting code.</summary>
    public bool Complete { get; init; }
    public bool Tests { get; init; } = true;
    public bool ContinuousIntegration { get; init; } = true;
    public bool Docker { get; init; }
    public bool ApiServer { get; init; }
    public bool Finance { get; init; }
    /// <summary>Empty, or the security options: "library" with, for C#, "obfuscate" and "antitamper", separated by commas.</summary>
    public string Security { get; init; } = "";
    public IReadOnlyList<PackageScreen> Screens { get; init; } = [];
    public IReadOnlyList<PackageLink> Links { get; init; } = [];
    public IReadOnlyList<PackageFunction> Functions { get; init; } = [];
    public IReadOnlyList<PackageData> Data { get; init; } = [];
    public IReadOnlyList<PackageModel> Models { get; init; } = [];
    public IReadOnlyList<AgentDefinition> Agents { get; init; } = [];
}

/// <summary>
/// An exported project (a .softmaker file, which is a ZIP archive) or an example (a folder). Both hold project.json,
/// and the source files in "files". A package can come from anybody: everything is checked before it is written.
/// </summary>
internal sealed class ProjectPackage : IDisposable
{
    public const string Extension = ".softmaker", DesignFile = "project.json", FilesFolder = "files/";
    private const int MaximumFiles = 50_000;
    private const long MaximumBytes = 2_000_000_000, MaximumDesign = 20_000_000;

    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, RespectNullableAnnotations = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, Converters = { new JsonStringEnumConverter() },
        ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
    };

    private readonly ZipArchive? _archive;
    private readonly (string Path, Func<Stream> Open)[] _files;

    private ProjectPackage(PackageDocument document, (string, Func<Stream>)[] files, ZipArchive? archive) =>
        (Document, _files, _archive) = (document, files, archive);

    public PackageDocument Document { get; }
    public bool HasFiles => _files.Length > 0;

    /// <summary>The files keep the names of the original: a project that receives another name must know them.</summary>
    public string CodeNameFor(string name)
    {
        var code = Document.CodeName.Length > 0 ? Document.CodeName : Document.Name;
        return HasFiles && code != name ? code : "";
    }

    public static ProjectPackage Open(string path)
    {
        if (Directory.Exists(path))
        {
            var design = Path.Combine(path, DesignFile);
            if (!File.Exists(design)) throw new InvalidOperationException($"{path} holds no {DesignFile}.");
            var root = Path.Combine(path, FilesFolder);
            var files = Directory.Exists(root)
                ? Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                    .Select(f => (Path.GetRelativePath(root, f), (Func<Stream>)(() => File.OpenRead(f)))).ToArray()
                : [];
            using var stream = File.OpenRead(design);
            return new ProjectPackage(Read(stream), files, null);
        }

        if (!File.Exists(path)) throw new InvalidOperationException($"{path} was not found.");
        ZipArchive? archive = null;
        try
        {
            archive = ZipFile.OpenRead(path);
            var design = archive.GetEntry(DesignFile) ?? throw new InvalidOperationException($"{Path.GetFileName(path)} was not exported by MCPSoftMaker.");
            var entries = archive.Entries.Where(e => e.FullName.StartsWith(FilesFolder, StringComparison.Ordinal) && !e.FullName.EndsWith('/')).ToArray();
            if (entries.Length > MaximumFiles) throw new InvalidOperationException($"The package holds more than {MaximumFiles:N0} files.");
            using var stream = design.Open();
            return new ProjectPackage(Read(stream), entries.Select(e => (e.FullName[FilesFolder.Length..], (Func<Stream>)e.Open)).ToArray(), archive);
        }
        catch (InvalidDataException)
        {
            archive?.Dispose();
            throw new InvalidOperationException($"{Path.GetFileName(path)} is damaged, or was not exported by MCPSoftMaker.");
        }
        catch
        {
            archive?.Dispose();
            throw;
        }
    }

    private static PackageDocument Read(Stream stream)
    {
        using var content = new MemoryStream();
        Copy(stream, content, MaximumDesign);
        try
        {
            var document = JsonSerializer.Deserialize<PackageDocument>(content.ToArray(), Json) ?? throw new JsonException("it is empty");
            return Check(document);
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException)
        {
            throw new InvalidOperationException($"{DesignFile} is not valid: {exception.Message}");
        }
    }

    /// <summary>Copies at most this number of bytes: the size announced by an archive cannot be trusted.</summary>
    private static long Copy(Stream from, Stream to, long maximum)
    {
        var buffer = new byte[81920];
        long total = 0;
        for (int read; (read = from.Read(buffer)) > 0;)
        {
            total += read;
            if (total > maximum) throw new InvalidOperationException("The package is too large.");
            to.Write(buffer, 0, read);
        }
        return total;
    }

    // ----------------------------------------------------------- Checks

    private static PackageDocument Check(PackageDocument d)
    {
        if (d.Format is < 1 or > PackageDocument.CurrentFormat)
        {
            throw new InvalidOperationException("This package was made by a newer version of MCPSoftMaker. Update the program, then try again.");
        }
        Names.Project(d.Name);
        if (d.CodeName.Length > 0) Names.Project(d.CodeName);
        var framework = Catalog.Frameworks.FirstOrDefault(f => f.Id == d.Framework && f.Language == d.Language && f.Type == d.Type)
            ?? throw new InvalidOperationException($"Unknown framework: {d.Framework} for {d.Language}.");
        if (!Catalog.NavigationFor(framework.Type).Contains(d.Navigation)) throw new InvalidOperationException("This navigation does not fit the type of project.");

        var (screenKinds, controlKinds) = (Catalog.ScreenKinds(d.Type), Catalog.ControlsFor(d.Type).Select(c => c.Kind).ToHashSet());
        Unique(d.Screens.Select(s => s.Name), "screens");
        foreach (var screen in d.Screens)
        {
            if (!screenKinds.Contains(screen.Kind)) throw new InvalidOperationException($"{screen.Name}: unknown kind of screen \"{screen.Kind}\".");
            Unique(screen.Controls.Select(c => c.Name), $"controls of {screen.Name}");
            if (screen.Controls.FirstOrDefault(c => !controlKinds.Contains(c.Kind)) is { } unknown)
            {
                throw new InvalidOperationException($"{screen.Name}.{unknown.Name}: unknown kind of control \"{unknown.Kind}\".");
            }
        }
        var screens = d.Screens.Select(s => s.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (d.Links.FirstOrDefault(l => !screens.Contains(l.From) || !screens.Contains(l.To) || l.From.Equals(l.To, StringComparison.OrdinalIgnoreCase)) is { } link)
        {
            throw new InvalidOperationException($"The link from \"{link.From}\" to \"{link.To}\" is not valid.");
        }
        Unique(d.Functions.Select(f => f.Name), "functions");
        foreach (var function in d.Functions)
        {
            if (function.Steps.FirstOrDefault(s => Catalog.Nodes.All(n => n.Kind != s.Kind)) is { } step)
            {
                throw new InvalidOperationException($"{function.Name}: unknown step \"{step.Kind}\".");
            }
            if (function.Links.Any(l => l.From == l.To || l.From < 0 || l.To < 0 || l.From >= function.Steps.Count || l.To >= function.Steps.Count)
                || function.Links.DistinctBy(l => (l.From, l.To)).Count() != function.Links.Count)
            {
                throw new InvalidOperationException($"{function.Name}: the links between its steps are not valid.");
            }
        }
        Unique(d.Data.Select(s => s.Name), "data sources");
        foreach (var source in d.Data)
        {
            if (!Catalog.StorageKinds.Contains(source.Kind)) throw new InvalidOperationException($"{source.Name}: unknown kind of storage \"{source.Kind}\".");
            DataFiles.Parse(source.Tables);
        }
        Unique(d.Models.Select(m => m.Name).Concat(d.Agents.Select(a => a.Name)), "models and agents");
        if (d.Models.FirstOrDefault(m => ModelService.Kinds.All(k => k.Name != m.Kind)) is { } model)
        {
            throw new InvalidOperationException($"{model.Name}: unknown kind of model \"{model.Kind}\".");
        }
        return d with { Agents = d.Agents.Select(AgentService.Check).ToArray() };

        static void Unique(IEnumerable<string> names, string what)
        {
            if (names.Select(Names.Item).GroupBy(n => n, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1) is { } twice)
            {
                throw new InvalidOperationException($"Two {what} are named {twice.Key}.");
            }
        }
    }

    // ----------------------------------------------------------- Import

    public void CopyFiles(string folder, CancellationToken token)
    {
        long total = 0;
        foreach (var (path, open) in _files)
        {
            token.ThrowIfCancellationRequested();
            var target = Folders.Inside(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var source = open();
            using var file = File.Create(target);
            total += Copy(source, file, MaximumBytes - total);
        }
    }

    /// <summary>Writes the design into the database, all of it or nothing. Returns what could not be brought in.</summary>
    public IReadOnlyList<string> Restore(DesignService design, SoftProject project)
    {
        var (store, d, warnings) = (design.Store, Document, new List<string>());
        var targets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (d.Complete)
        {
            // Their code is among the files.
            foreach (var m in d.Models) AddModel(m.Name, m.Kind, m.Source, m.Details, m.Notes);
            foreach (var a in d.Agents) AddModel(a.Name, a.Recursive ? AgentService.Recursive : AgentService.Simple, a.Model, AgentService.Describe(a), "");
        }
        else
        {
            foreach (var m in d.Models)
            {
                if (m.Kind == ModelService.Ollama) targets[$"model:{m.Name}"] = $"model:{new ModelService(design).AddOllama(project, m.Name, m.Source).Id}";
                else warnings.Add($"The model {m.Name} was trained on another computer and is not in this package: create it again in MODELS.");
            }
            // The design already holds the screens of the agents.
            foreach (var a in d.Agents) targets[$"model:{a.Name}"] = $"model:{new AgentService(design).Add(project, a with { Screen = false }).Id}";
        }

        store.Write(() =>
        {
            foreach (var source in d.Data)
            {
                var added = store.Add(new DataSource
                {
                    ProjectId = project.Id, Name = source.Name, Kind = source.Kind, Location = source.Location, Tables = source.Tables, Notes = source.Notes
                });
                targets[$"data:{source.Name}"] = $"data:{added.Id}";
            }
            foreach (var definition in d.Screens)
            {
                var screen = store.Add(new Screen
                {
                    ProjectId = project.Id, Name = definition.Name, Kind = definition.Kind, Notes = definition.Notes,
                    Width = Within(definition.Width, 160), Height = Within(definition.Height, 120), MapX = Within(definition.MapX, 0), MapY = Within(definition.MapY, 0)
                });
                targets[$"screen:{screen.Name}"] = $"screen:{screen.Id}";
                foreach (var c in definition.Controls)
                {
                    var info = Catalog.Control(c.Kind);
                    var control = new ScreenControl
                    {
                        ScreenId = screen.Id, Kind = c.Kind, Name = c.Name, Text = c.Text ?? info.DefaultText, Notes = c.Notes, X = Within(c.X, 0), Y = Within(c.Y, 0),
                        Width = c.Width > 0 ? Within(c.Width, 16) : info.Width, Height = c.Height > 0 ? Within(c.Height, 16) : info.Height
                    };
                    DesignService.KeepInside(screen, control);
                    targets[$"control:{screen.Name}.{c.Name}"] = $"control:{store.Add(control).Id}";
                }
            }
            foreach (var link in d.Links)
            {
                store.Add(new ScreenLink
                {
                    ProjectId = project.Id, Label = link.Label, FromScreenId = Number($"screen:{link.From}")!.Value, ToScreenId = Number($"screen:{link.To}")!.Value,
                    ControlId = link.Control.Length > 0 ? Number($"control:{link.From}.{link.Control}") : null
                });
            }
            foreach (var definition in d.Functions)
            {
                var function = store.Add(new SoftFunction { ProjectId = project.Id, Name = definition.Name, Notes = definition.Notes });
                var steps = definition.Steps.Select(s => store.Add(new FunctionNode
                {
                    FunctionId = function.Id, Kind = s.Kind, Detail = s.Detail, X = Within(s.X, 0), Y = Within(s.Y, 0),
                    // An object that no longer exists keeps its kind, as in the database.
                    Target = s.Target.Length == 0 ? "" : targets.GetValueOrDefault(s.Target, s.Target.Split(':')[0] + ":0")
                }).Id).ToArray();
                foreach (var link in definition.Links)
                {
                    store.Add(new NodeLink { FunctionId = function.Id, FromNodeId = steps[link.From], ToNodeId = steps[link.To], Label = link.Label });
                }
            }
            return true;
        });
        return warnings;

        void AddModel(string name, string kind, string source, string details, string notes) => targets[$"model:{name}"] =
            $"model:{store.Add(new AiModel { ProjectId = project.Id, Name = name, Kind = kind, Source = source, Details = details, Notes = notes }).Id}";
        long? Number(string target) => targets.TryGetValue(target, out var found) ? long.Parse(found.Split(':')[1]) : null;
        static double Within(double value, double minimum) => double.IsFinite(value) ? Math.Clamp(value, minimum, 20_000) : minimum;
    }

    // ----------------------------------------------------------- Export

    /// <summary>Describes a project of the database.</summary>
    public static PackageDocument Describe(DesignService design, SoftProject project, bool complete)
    {
        var store = design.Store;
        var agents = complete || Directory.Exists(project.Folder) ? new AgentService(design).List(project) : [];
        return store.Read(() =>
        {
            var (screens, controls, sources, models) = (store.Screens(project.Id), store.ProjectControls(project.Id), store.DataSources(project.Id), store.Models(project.Id));
            var names = screens.ToDictionary(s => s.Id, s => s.Name);
            var byId = controls.ToDictionary(c => c.Id);
            var byScreen = controls.ToLookup(c => c.ScreenId);
            var targets = DesignService.TargetNames(screens, controls, sources, models);
            var steps = store.ProjectNodes(project.Id).ToLookup(n => n.FunctionId);
            var links = store.ProjectNodeLinks(project.Id).ToLookup(l => l.FunctionId);
            return new PackageDocument
            {
                Name = project.Name, CodeName = project.CodeName, Description = project.Description, Type = project.Type, Navigation = project.Navigation,
                Language = project.Language, Framework = project.Framework, Tools = project.Tools, License = project.License, Author = project.Author, Complete = complete,
                Tests = Directory.Exists(Path.Combine(project.Folder, "tests")) || Directory.Exists(Path.Combine(project.Folder, "src/test")),
                ContinuousIntegration = File.Exists(Path.Combine(project.Folder, ".github/workflows/build.yml")),
                Docker = File.Exists(Path.Combine(project.Folder, "Dockerfile")), ApiServer = ModelProject.HasServer(project), Finance = ModelProject.HasFinance(project),
                Security = project.Security,
                Screens = screens.Select(s => new PackageScreen
                {
                    Name = s.Name, Kind = s.Kind, Notes = s.Notes, Width = s.Width, Height = s.Height, MapX = s.MapX, MapY = s.MapY,
                    Controls = byScreen[s.Id].Select(c => new PackageControl
                    {
                        Kind = c.Kind, Name = c.Name, Text = c.Text, Notes = c.Notes, X = c.X, Y = c.Y, Width = c.Width, Height = c.Height
                    }).ToArray()
                }).ToArray(),
                Links = store.ScreenLinks(project.Id).Select(l => new PackageLink
                {
                    From = names[l.FromScreenId], To = names[l.ToScreenId], Label = l.Label,
                    Control = l.ControlId is { } id && byId.TryGetValue(id, out var control) && control.ScreenId == l.FromScreenId ? control.Name : ""
                }).ToArray(),
                Functions = store.Functions(project.Id).Select(f =>
                {
                    var list = steps[f.Id].ToArray();
                    var places = list.Index().ToDictionary(x => x.Item.Id, x => x.Index);
                    return new PackageFunction
                    {
                        Name = f.Name, Notes = f.Notes,
                        Steps = list.Select(n => new PackageStep
                        {
                            Kind = n.Kind, Detail = n.Detail, X = n.X, Y = n.Y,
                            Target = n.Target.Length == 0 ? "" : $"{n.Target.Split(':')[0]}:{targets.GetValueOrDefault(n.Target, "")}"
                        }).ToArray(),
                        Links = links[f.Id].Select(l => new PackageStepLink { From = places[l.FromNodeId], To = places[l.ToNodeId], Label = l.Label }).ToArray()
                    };
                }).ToArray(),
                Data = sources.Select(s => new PackageData { Name = s.Name, Kind = s.Kind, Location = s.Location, Tables = s.Tables, Notes = s.Notes }).ToArray(),
                Models = models.Where(m => !AgentService.IsAgent(m))
                    .Select(m => new PackageModel { Name = m.Name, Kind = m.Kind, Source = m.Kind == ModelService.Ollama ? m.Source : "", Details = m.Details, Notes = m.Notes }).ToArray(),
                // The design already holds their screens.
                Agents = agents.Select(a => a with { Screen = false }).ToArray()
            };
        });
    }

    public void Dispose() => _archive?.Dispose();
}
