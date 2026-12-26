using System.Text;

namespace MCPSoftMaker.Core;

/// <summary>How well a folder of existing code fits MCPSoftMaker.</summary>
public enum ImportVerdict
{
    /// <summary>A language and a framework were recognized: the project can be imported as it is.</summary>
    Compatible,
    /// <summary>The language is known but the framework was guessed: check it before importing.</summary>
    NeedsChoice,
    /// <summary>No language that MCPSoftMaker builds was found: it cannot be imported.</summary>
    Incompatible
}

/// <summary>What the inspection of an external project found, shown in the validation window before the import.</summary>
/// <param name="Reasons">Readable findings, each a line of the report.</param>
/// <param name="Secrets">Files that can hold a secret: they are left out of the copy.</param>
/// <param name="Files">The number of source files that would be copied.</param>
public sealed record ImportInspection(
    string SourceFolder,
    ImportVerdict Verdict,
    string Language,
    string Framework,
    ProjectType Type,
    IReadOnlyList<string> Reasons,
    IReadOnlyList<string> Secrets,
    int Files,
    bool HasGit)
{
    public string LanguageName => Language.Length > 0 ? Catalog.Language(Language).Name : "Unknown";
    public string FrameworkName => Framework.Length > 0 ? Catalog.Framework(Framework).Name : "";
    public string TypeName => Catalog.Describe(Type);
    public bool CanImport => Verdict != ImportVerdict.Incompatible && Language.Length > 0 && Framework.Length > 0;

    /// <summary>A short verdict for the window header.</summary>
    public string Headline => Verdict switch
    {
        ImportVerdict.Compatible => "This program is compatible with MCPSoftMaker.",
        ImportVerdict.NeedsChoice => "This program can be imported: please check its framework.",
        _ => "This program cannot be imported."
    };
}

/// <summary>The answers the user gives in the validation window.</summary>
public sealed record ImportOptions
{
    public required string SourceFolder { get; init; }
    public required string Name { get; init; }
    public required string ParentFolder { get; init; }
    public string Description { get; init; } = "";
    public required string Language { get; init; }
    public required string Framework { get; init; }
    public ProjectType Type { get; init; }
    public string RemoteUrl { get; init; } = "";
    public bool AutoSync { get; init; } = true;
    public string Group { get; init; } = "GROUP 01";
    public string Author { get; init; } = "";
    public string License { get; init; } = "MIT";
}

/// <summary>Brings in a program written outside MCPSoftMaker, after checking that MCPSoftMaker can build it.</summary>
public sealed class ImportService(ProjectService projects)
{
    // Markers read to recognize the language and the framework of a folder.
    private const long MaxMarkerBytes = 512 * 1024;

    /// <summary>Looks at a folder and tells whether, and how, MCPSoftMaker can import it. Reads nothing it would run.</summary>
    public static ImportInspection Inspect(string folder)
    {
        if (!Path.IsPathFullyQualified(folder)) throw new InvalidOperationException("Give the full path of the folder to import.");
        if (!Directory.Exists(folder)) throw new InvalidOperationException($"The folder {folder} does not exist.");
        var hasGit = Path.Exists(Path.Combine(folder, ".git"));

        var files = new List<string>();
        var secrets = new List<string>();
        foreach (var path in Walk(folder))
        {
            var name = Path.GetFileName(path);
            (PackageService.IsSecretFile(name) ? secrets : files).Add(Path.GetRelativePath(folder, path));
        }

        var (language, framework, type, reasons) = Detect(folder, files);
        var verdict = language.Length == 0
            ? ImportVerdict.Incompatible
            : framework.Length == 0
                ? ImportVerdict.NeedsChoice
                : ImportVerdict.Compatible;

        if (verdict == ImportVerdict.Incompatible)
        {
            reasons.Insert(0, "No file of a language that MCPSoftMaker builds (C#, Python, TypeScript, Java, Rust, C++) was found.");
        }
        else if (framework.Length == 0)
        {
            // Fall back to the first framework of the detected language and type, so the user can still import.
            var fallback = Catalog.FrameworksFor(language, type).FirstOrDefault() ?? Catalog.FrameworksFor(language, ProjectType.Gui).First();
            framework = fallback.Id;
            type = fallback.Type;
            reasons.Add($"The exact framework was not recognized: {fallback.Name} is proposed. Change it in the window if it is wrong.");
        }
        if (files.Count == 0) reasons.Add("No source file was found to copy.");
        if (secrets.Count > 0) reasons.Add($"Left out, because they can hold secrets: {string.Join(", ", secrets.Take(8))}{(secrets.Count > 8 ? "..." : "")}.");
        if (hasGit) reasons.Add("The folder is a Git repository. A fresh history is started for the MCPSoftMaker copy.");

        return new ImportInspection(folder, verdict, language, framework, type, reasons, secrets, files.Count, hasGit);
    }

    /// <summary>Copies the external program into a project folder of MCPSoftMaker, then records and synchronizes it.</summary>
    public Task<CreatedProject> ImportAsync(ImportOptions options, IProgress<string>? progress = null, CancellationToken token = default)
    {
        if (!Directory.Exists(options.SourceFolder)) throw new InvalidOperationException($"The folder {options.SourceFolder} no longer exists.");
        var framework = Catalog.Framework(options.Framework);
        if (framework.Language != options.Language)
        {
            throw new InvalidOperationException($"{framework.Name} is not a {Catalog.Language(options.Language).Name} framework.");
        }
        var destination = Path.GetFullPath(Path.Combine(options.ParentFolder, Names.Project(options.Name)));
        if (Path.GetFullPath(options.SourceFolder).Equals(destination, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Choose a destination folder other than the one being imported.");
        }
        return projects.CreateAsync(new NewProjectOptions
        {
            Name = options.Name, Description = options.Description, ParentFolder = options.ParentFolder, Type = framework.Type,
            Language = options.Language, Framework = options.Framework, License = options.License, Author = options.Author,
            Group = options.Group, RemoteUrl = options.RemoteUrl, AutoSync = options.AutoSync, InstallExtensions = false,
            Tests = false, ContinuousIntegration = false, ImportFolder = options.SourceFolder
        }, progress, token);
    }

    /// <summary>Copies the files of <paramref name="source"/> into <paramref name="destination"/>, skipping build output, caches, links and secrets.</summary>
    internal static int CopyInto(string source, string destination, CancellationToken token)
    {
        var copied = 0;
        foreach (var path in Walk(source))
        {
            token.ThrowIfCancellationRequested();
            if (PackageService.IsSecretFile(Path.GetFileName(path))) continue;
            var relative = Path.GetRelativePath(source, path);
            var target = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(path, target, overwrite: true);
            copied++;
        }
        return copied;
    }

    private static IEnumerable<string> Walk(string folder)
    {
        IEnumerable<string> here;
        try
        {
            here = Directory.EnumerateFiles(folder).Where(f => new FileInfo(f).LinkTarget is null);
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            yield break;
        }
        foreach (var file in here) yield return file;
        foreach (var directory in new DirectoryInfo(folder).EnumerateDirectories())
        {
            if (PackageService.IsIgnoredDirectory(directory.Name) || directory.LinkTarget is not null) continue;
            foreach (var file in Walk(directory.FullName)) yield return file;
        }
    }

    // ------------------------------------------------- Recognition

    private static (string Language, string Framework, ProjectType Type, List<string> Reasons) Detect(string folder, IReadOnlyList<string> files)
    {
        var reasons = new List<string>();
        var names = files.Select(f => Path.GetFileName(f)).ToList();
        bool Any(Func<string, bool> predicate) => names.Any(predicate);
        bool Has(string file) => names.Any(n => n.Equals(file, StringComparison.OrdinalIgnoreCase));
        bool Ext(string ext) => names.Any(n => n.EndsWith(ext, StringComparison.OrdinalIgnoreCase));

        // ---- C#
        if (Ext(".csproj") || Ext(".sln") || Ext(".cs"))
        {
            var project = ReadAll(folder, files, ".csproj");
            reasons.Add("Found .NET project files (C#).");
            if (project.Contains("Avalonia", StringComparison.OrdinalIgnoreCase)) return ("csharp", "avalonia", ProjectType.Gui, With(reasons, "Avalonia detected."));
            if (project.Contains("UseWPF", StringComparison.OrdinalIgnoreCase)) return ("csharp", "wpf", ProjectType.Gui, With(reasons, "WPF detected."));
            if (project.Contains("UseWindowsForms", StringComparison.OrdinalIgnoreCase)) return ("csharp", "winforms", ProjectType.Gui, With(reasons, "Windows Forms detected."));
            if (project.Contains("Microsoft.NET.Sdk.Web", StringComparison.OrdinalIgnoreCase) || project.Contains("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase))
            {
                return ("csharp", "", ProjectType.WebServer, With(reasons, "An ASP.NET Core web project detected."));
            }
            if (project.Contains("Microsoft.Maui", StringComparison.OrdinalIgnoreCase)) return ("csharp", Catalog.MauiDesktop, ProjectType.Gui, With(reasons, ".NET MAUI detected."));
            return ("csharp", project.Length > 0 ? "" : "avalonia", ProjectType.Gui, reasons);
        }

        // ---- Rust
        if (Has("Cargo.toml"))
        {
            var cargo = ReadAll(folder, files, "Cargo.toml");
            reasons.Add("Found Cargo.toml (Rust).");
            if (cargo.Contains("dioxus", StringComparison.OrdinalIgnoreCase)) return ("rust", "dioxus", ProjectType.Mobile, reasons);
            if (cargo.Contains("iced", StringComparison.OrdinalIgnoreCase)) return ("rust", "iced", ProjectType.Gui, reasons);
            if (cargo.Contains("eframe", StringComparison.OrdinalIgnoreCase) || cargo.Contains("egui", StringComparison.OrdinalIgnoreCase)) return ("rust", "egui", ProjectType.Gui, reasons);
            if (cargo.Contains("askama", StringComparison.OrdinalIgnoreCase)) return ("rust", "axum-askama", ProjectType.WebServer, reasons);
            if (cargo.Contains("axum", StringComparison.OrdinalIgnoreCase)) return ("rust", "axum", ProjectType.WebApi, reasons);
            return ("rust", "", ProjectType.Gui, reasons);
        }

        // ---- C++
        if (Has("CMakeLists.txt") && (Ext(".cpp") || Ext(".cc") || Ext(".cxx") || Ext(".hpp")))
        {
            var cmake = ReadAll(folder, files, "CMakeLists.txt");
            reasons.Add("Found CMakeLists.txt with C++ sources.");
            if (cmake.Contains("Qt", StringComparison.Ordinal)) return ("cpp", "qt", ProjectType.Gui, reasons);
            if (cmake.Contains("wxWidgets", StringComparison.OrdinalIgnoreCase)) return ("cpp", "wxwidgets", ProjectType.Gui, reasons);
            if (cmake.Contains("Drogon", StringComparison.OrdinalIgnoreCase)) return ("cpp", "drogon", ProjectType.WebServer, reasons);
            if (cmake.Contains("Crow", StringComparison.OrdinalIgnoreCase)) return ("cpp", "crow", ProjectType.WebApi, reasons);
            return ("cpp", "", ProjectType.Gui, reasons);
        }

        // ---- Java
        if (Has("pom.xml") || Any(n => n.Equals("build.gradle", StringComparison.OrdinalIgnoreCase) || n.Equals("build.gradle.kts", StringComparison.OrdinalIgnoreCase)))
        {
            var build = ReadAll(folder, files, "pom.xml") + ReadAll(folder, files, "build.gradle") + ReadAll(folder, files, "build.gradle.kts");
            reasons.Add("Found a Maven or Gradle build (Java).");
            if (Has("AndroidManifest.xml") || build.Contains("com.android", StringComparison.OrdinalIgnoreCase)) return ("java", "android-java", ProjectType.Mobile, reasons);
            if (build.Contains("javafx", StringComparison.OrdinalIgnoreCase)) return ("java", "javafx", ProjectType.Gui, reasons);
            if (build.Contains("javalin", StringComparison.OrdinalIgnoreCase)) return ("java", "javalin", ProjectType.WebApi, reasons);
            if (build.Contains("spring-boot-starter-web", StringComparison.OrdinalIgnoreCase)) return ("java", "spring-api", ProjectType.WebApi, reasons);
            if (build.Contains("thymeleaf", StringComparison.OrdinalIgnoreCase)) return ("java", "spring-thymeleaf", ProjectType.WebServer, reasons);
            if (build.Contains("spring-boot", StringComparison.OrdinalIgnoreCase)) return ("java", "spring-api", ProjectType.WebApi, reasons);
            return ("java", "", ProjectType.Gui, reasons);
        }

        // ---- TypeScript / JavaScript (Node)
        if (Has("package.json"))
        {
            var package = ReadAll(folder, files, "package.json");
            reasons.Add("Found package.json (TypeScript or JavaScript).");
            var jsx = Ext(".jsx") && !Ext(".tsx");
            if (package.Contains("\"expo\"", StringComparison.OrdinalIgnoreCase) || package.Contains("react-native", StringComparison.OrdinalIgnoreCase)) return ("typescript", "expo", ProjectType.Mobile, reasons);
            if (package.Contains("\"electron\"", StringComparison.OrdinalIgnoreCase)) return ("typescript", "electron", ProjectType.Gui, reasons);
            if (package.Contains("\"vue\"", StringComparison.OrdinalIgnoreCase)) return ("typescript", "vue", ProjectType.WebServer, reasons);
            if (package.Contains("\"react\"", StringComparison.OrdinalIgnoreCase)) return ("typescript", jsx ? "react-jsx" : "react", ProjectType.WebServer, reasons);
            if (package.Contains("\"fastify\"", StringComparison.OrdinalIgnoreCase)) return ("typescript", "fastify", ProjectType.WebApi, reasons);
            if (package.Contains("ejs", StringComparison.OrdinalIgnoreCase) && package.Contains("express", StringComparison.OrdinalIgnoreCase)) return ("typescript", "express-ejs", ProjectType.WebServer, reasons);
            if (package.Contains("\"express\"", StringComparison.OrdinalIgnoreCase)) return ("typescript", "express", ProjectType.WebApi, reasons);
            return ("typescript", "", ProjectType.WebApi, reasons);
        }

        // ---- Python
        if (Has("requirements.txt") || Has("pyproject.toml") || Has("Pipfile") || Has("manage.py") || Ext(".py"))
        {
            var requirements = ReadAll(folder, files, "requirements.txt") + ReadAll(folder, files, "pyproject.toml") + ReadAll(folder, files, "Pipfile");
            reasons.Add("Found Python sources.");
            if (Has("manage.py") || requirements.Contains("django", StringComparison.OrdinalIgnoreCase)) return ("python", "django", ProjectType.WebServer, reasons);
            if (requirements.Contains("fastapi", StringComparison.OrdinalIgnoreCase)) return ("python", requirements.Contains("jinja2", StringComparison.OrdinalIgnoreCase) ? "fastapi-jinja2" : "fastapi", ProjectType.WebApi, reasons);
            if (requirements.Contains("litestar", StringComparison.OrdinalIgnoreCase)) return ("python", "litestar", ProjectType.WebApi, reasons);
            if (requirements.Contains("flask", StringComparison.OrdinalIgnoreCase)) return ("python", "flask", ProjectType.WebServer, reasons);
            if (requirements.Contains("bottle", StringComparison.OrdinalIgnoreCase)) return ("python", "bottle", ProjectType.WebServer, reasons);
            if (requirements.Contains("wxpython", StringComparison.OrdinalIgnoreCase) || requirements.Contains("wxPython", StringComparison.Ordinal)) return ("python", "wxpython", ProjectType.Gui, reasons);
            if (requirements.Contains("PySide6", StringComparison.OrdinalIgnoreCase) || requirements.Contains("pyside6", StringComparison.OrdinalIgnoreCase)) return ("python", "pyside6", ProjectType.Gui, reasons);
            if (requirements.Contains("kivy", StringComparison.OrdinalIgnoreCase)) return ("python", "kivy", ProjectType.Mobile, reasons);
            return ("python", Has("manage.py") ? "django" : "tkinter", ProjectType.Gui, reasons);
        }

        return ("", "", ProjectType.Gui, reasons);

        static List<string> With(List<string> list, string reason)
        {
            list.Add(reason);
            return list;
        }
    }

    /// <summary>Reads the first files whose name ends with <paramref name="suffix"/>, up to a safe size, to look inside them.</summary>
    private static string ReadAll(string folder, IReadOnlyList<string> files, string suffix)
    {
        var builder = new StringBuilder();
        foreach (var relative in files.Where(f => f.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)).Take(8))
        {
            try
            {
                var path = Path.Combine(folder, relative);
                if (new FileInfo(path).Length > MaxMarkerBytes) continue;
                builder.AppendLine(File.ReadAllText(path));
            }
            catch (Exception exception) when (Failures.IsExpected(exception))
            {
                // A file we cannot read just does not help recognition.
            }
        }
        return builder.ToString();
    }
}
