using System.IO.Compression;
using System.Text.Json;

namespace MCPSoftMaker.Core;

/// <param name="Files">The number of source files, 0 for a design alone.</param>
public sealed record ExportedProject(string Path, int Files, IReadOnlyList<string> LeftOut);

/// <summary>An example of the Examples folder.</summary>
/// <param name="HasCode">True when it already works, without asking Claude Code to write it.</param>
public sealed record ExampleInfo(string Folder, PackageDocument Document, bool HasCode)
{
    public string Name => Document.Name;
    public string Framework => Catalog.Framework(Document.Framework).Name;
    public string Kind => HasCode ? "WORKING PROGRAM" : "DESIGN";
}

/// <summary>Exports, imports, copies, renames and removes the projects.</summary>
public sealed class PackageService(DesignService design, ProjectService projects)
{
    // Checked even when .gitignore forgets them: a package is made to be given to somebody.
    private static readonly string[] SecretExtensions = [".pfx", ".p12", ".key", ".pem", ".jks", ".keystore"];
    private static readonly HashSet<string> Ignored = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".vs", ".idea", "bin", "obj", "node_modules", ".venv", "__pycache__", ".pytest_cache", "target", "dist", ".gradle", ".expo", ".buildozer"
    };
    private readonly MetadataStore _store = design.Store;

    public static string Extension => ProjectPackage.Extension;

    /// <summary>Where the examples are installed, beside the program.</summary>
    public static string ExamplesFolder => Path.Combine(AppContext.BaseDirectory, "Examples");

    // ----------------------------------------------------------- Export

    /// <summary>Writes a project to one file. The files that Git ignores and the ones that hold secrets stay out of it.</summary>
    public async Task<ExportedProject> ExportAsync(SoftProject project, string path, bool withFiles, CancellationToken token = default)
    {
        if (!Path.IsPathFullyQualified(path)) throw new InvalidOperationException("Give the full path of the file to write.");
        if (withFiles && !Directory.Exists(project.Folder))
        {
            throw new InvalidOperationException($"The folder {project.Folder} no longer exists. Export the design alone.");
        }
        project = _store.Find<SoftProject>(project.Id) ?? throw new InvalidOperationException("This project was removed.");
        var (files, leftOut) = withFiles ? await FilesAsync(project, token) : ([], []);
        var document = ProjectPackage.Describe(design, project, withFiles);

        // The previous export is replaced only when the new one is complete.
        var temporary = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await Task.Run(() =>
            {
                using var archive = new ZipArchive(File.Create(temporary), ZipArchiveMode.Create);
                using (var stream = archive.CreateEntry(ProjectPackage.DesignFile).Open()) JsonSerializer.Serialize(stream, document, ProjectPackage.Json);
                foreach (var file in files)
                {
                    token.ThrowIfCancellationRequested();
                    archive.CreateEntryFromFile(Path.Combine(project.Folder, file), ProjectPackage.FilesFolder + file.Replace('\\', '/'));
                }
            }, token);
            File.Move(temporary, path, true);
        }
        finally
        {
            File.Delete(temporary);
        }
        return new ExportedProject(path, files.Count, leftOut);
    }

    /// <summary>The files of the project that Git follows or would follow.</summary>
    private static async Task<(IReadOnlyList<string> Files, IReadOnlyList<string> LeftOut)> FilesAsync(SoftProject project, CancellationToken token)
    {
        IEnumerable<string> found;
        if (Path.Exists(Path.Combine(project.Folder, ".git")))
        {
            var list = await ProcessRunner.RunAsync("git", ["ls-files", "--cached", "--others", "--exclude-standard", "-z"], project.Folder,
                TimeSpan.FromMinutes(2), cancellationToken: token);
            if (!list.Success) throw new InvalidOperationException($"git ls-files: {list.Message}");
            found = list.Output.Split('\0', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim('\r', '\n')).Where(f => f.Length > 0).Distinct();
        }
        else
        {
            found = Walk(project.Folder).Select(f => Path.GetRelativePath(project.Folder, f));
        }
        var files = new List<string>();
        var leftOut = new List<string>();
        foreach (var file in found)
        {
            var info = new FileInfo(Path.Combine(project.Folder, file));
            // A link could bring in a file from anywhere on the computer.
            if (!info.Exists || info.LinkTarget is not null) continue;
            (IsSecret(info.Name) ? leftOut : files).Add(file);
        }
        return (files, leftOut);

        static IEnumerable<string> Walk(string folder) => Directory.EnumerateFiles(folder).Concat(
            new DirectoryInfo(folder).EnumerateDirectories().Where(d => !Ignored.Contains(d.Name) && d.LinkTarget is null).SelectMany(d => Walk(d.FullName)));
    }

    /// <summary>Folders not worth copying or packaging: build output, caches, the Git history.</summary>
    internal static bool IsIgnoredDirectory(string name) => Ignored.Contains(name);

    /// <summary>A file that can hold a secret and must never be copied into a shared project.</summary>
    internal static bool IsSecretFile(string name) => IsSecret(name);

    private static bool IsSecret(string name) =>
        (name.Equals(".env", StringComparison.OrdinalIgnoreCase) || name.StartsWith(".env.", StringComparison.OrdinalIgnoreCase))
        && !name.EndsWith(".example", StringComparison.OrdinalIgnoreCase)
        || name.Equals("secrets.json", StringComparison.OrdinalIgnoreCase)
        || SecretExtensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase);

    // ----------------------------------------------------------- Import

    /// <summary>What a package holds, before it is imported.</summary>
    public static ExampleInfo Inspect(string path)
    {
        using var package = ProjectPackage.Open(path);
        return new ExampleInfo(path, package.Document, package.HasFiles);
    }

    /// <summary>Creates a project from an exported file or from an example.</summary>
    public async Task<CreatedProject> ImportAsync(
        string path, string parentFolder, string name = "", string group = "", IProgress<string>? progress = null, CancellationToken token = default)
    {
        progress?.Report("Reading the package...");
        using var package = ProjectPackage.Open(path);
        var d = package.Document;
        name = EnsureFree(name.Trim().Length > 0 ? name : d.Name);
        var created = await projects.CreateAsync(new NewProjectOptions
        {
            Name = name, Description = d.Description, ParentFolder = parentFolder, AutoSync = false, Type = d.Type, Navigation = d.Navigation,
            Language = d.Language, Framework = d.Framework, Tools = d.Tools.Length > 0 ? [d.Tools] : [], License = d.License, Author = d.Author,
            Group = group.Trim().Length > 0 ? group : "GROUP 01", Tests = d.Tests, ContinuousIntegration = d.ContinuousIntegration, Docker = d.Docker,
            ApiServer = d.ApiServer && !d.Complete, Finance = d.Finance && !d.Complete, Security = d.Complete ? "" : d.Security, InstallExtensions = false, Package = package
        }, progress, token);
        if (!d.Complete || !File.Exists(Path.Combine(created.Project.Folder, ".claude/settings.json")) && !File.Exists(Path.Combine(created.Project.Folder, ".mcp.json")))
        {
            return created;
        }
        return created with { Warnings = [.. created.Warnings, "It holds hooks or MCP servers that Claude Code starts by itself: read them in CLAUDE TOOLS first."] };
    }

    /// <summary>The examples that can be read. A damaged one does not hide the others.</summary>
    public static IReadOnlyList<ExampleInfo> Examples(string? folder = null)
    {
        folder ??= ExamplesFolder;
        if (!Directory.Exists(folder)) return [];
        var examples = new List<ExampleInfo>();
        foreach (var path in Directory.EnumerateDirectories(folder).Order(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(Path.Combine(path, ProjectPackage.DesignFile))) continue;
            try
            {
                examples.Add(Inspect(path));
            }
            catch (Exception exception) when (Failures.IsExpected(exception))
            {
                System.Diagnostics.Trace.TraceWarning($"Example {path}: {exception.Message}");
            }
        }
        return examples.OrderBy(e => e.Document.Category != "Getting started").ThenBy(e => e.Document.Category, StringComparer.OrdinalIgnoreCase).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    // ------------------------------------------------------- Management

    /// <summary>Copies a project, with its files, beside the original. The GitHub repository stays with the original.</summary>
    public async Task<CreatedProject> DuplicateAsync(SoftProject project, string name, IProgress<string>? progress = null, CancellationToken token = default)
    {
        EnsureFree(name);
        var temporary = Path.Combine(Path.GetTempPath(), $"softmaker-{Guid.NewGuid():N}{Extension}");
        try
        {
            progress?.Report("Copying the project...");
            await ExportAsync(project, temporary, Directory.Exists(project.Folder), token);
            return await ImportAsync(temporary, Path.GetDirectoryName(project.Folder)!, name, project.GroupName, progress, token);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    public string ProposeCopyName(SoftProject project)
    {
        var prefix = project.Name.Length > 42 ? project.Name[..42] : project.Name;
        prefix += "-copy";
        var taken = _store.Projects().Select(p => p.Name).Concat(Directory.Exists(Path.GetDirectoryName(project.Folder))
            ? Directory.EnumerateDirectories(Path.GetDirectoryName(project.Folder)!).Select(d => Path.GetFileName(d)!) : []).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return taken.Contains(prefix) ? Names.Unique(prefix, taken.Append(prefix + "1")) : prefix;
    }

    /// <summary>Changes the name shown in MCPSoftMaker. The folder and the names in the source code stay the same.</summary>
    public void Rename(SoftProject project, string name)
    {
        design.EnsureUnlocked(project.Id);
        var current = _store.Find<SoftProject>(project.Id) ?? throw new InvalidOperationException("This project was removed.");
        name = Names.Project(name);
        if (name == current.Name) return;
        if (!name.Equals(current.Name, StringComparison.OrdinalIgnoreCase)) EnsureFree(name);
        var code = current.Code;
        (current.Name, current.CodeName) = (name, code == name ? "" : code);
        _store.Update(current);
        if (Directory.Exists(current.Folder)) DesignDocument.Write(design, current);
    }

    private string EnsureFree(string name)
    {
        name = Names.Project(name);
        return _store.Projects().Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ? throw new InvalidOperationException($"A project is already named {name}. Choose another name.")
            : name;
    }
}
