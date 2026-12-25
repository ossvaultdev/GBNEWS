using System.ComponentModel;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Text;

namespace MCPSoftMaker.Core;

/// <summary>An application started from the APPLICATIONS page.</summary>
public sealed class RunningApp
{
    private const int MaximumOutput = 200_000;
    private readonly StringBuilder _output = new();
    private readonly CancellationTokenSource _stop = new();
    private Process? _window;

    internal RunningApp(long projectId) => ProjectId = projectId;

    public long ProjectId { get; }
    /// <summary>Ends with the application. Holds the reason when it could not start or has failed.</summary>
    public Task<string> Completion { get; private set; } = Task.FromResult("");
    /// <summary>The page of a web program, once it answers.</summary>
    public string? Address { get; private set; }
    /// <summary>A window belongs to its user: it stays open when MCPSoftMaker closes.</summary>
    public bool IsWindow => _window is not null;
    /// <summary>Raised on any thread when the output or the address has changed.</summary>
    public event Action? Changed;
    /// <summary>The port given to a site, which does not listen to it at once.</summary>
    internal int Port { get; set; }

    public string Output
    {
        get { lock (_output) return _output.ToString(); }
    }

    /// <summary>Asks a window to close, as its user would, or stops a server.</summary>
    public void Stop()
    {
        if (_window is null)
        {
            _stop.Cancel();
            return;
        }
        try
        {
            if (!_window.CloseMainWindow()) _window.Kill(entireProcessTree: true);
        }
        catch (Exception exception) when (exception is InvalidOperationException or Win32Exception or AggregateException)
        {
            // It has just ended.
        }
    }

    internal void StartWindow(ProcessStartInfo start)
    {
        var process = Process.Start(start) ?? throw new InvalidOperationException("The application did not start.");
        _window = process;
        Completion = WaitAsync();

        async Task<string> WaitAsync()
        {
            await process.WaitForExitAsync();
            return process.ExitCode == 0 ? "" : $"It ended with the code {process.ExitCode}. Open its workspace and use RUN to read its errors.";
        }
    }

    internal void StartServer(Func<Action<string>, CancellationToken, Task<ProcessResult>> run, string? address) => Completion = Task.Run(async () =>
    {
        try
        {
            var result = await run(line => Write(line, address), _stop.Token);
            return result.Success ? "" : $"It ended with the code {result.ExitCode}. {result.Error}".TrimEnd();
        }
        catch (OperationCanceledException)
        {
            return "";
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            return Failures.Explain(exception);
        }
    });

    private void Write(string line, string? address)
    {
        lock (_output)
        {
            _output.AppendLine(line);
            if (_output.Length > MaximumOutput) _output.Remove(0, _output.Length - MaximumOutput / 2);
        }
        Address ??= RunService.FindAddress(line, address);
        Changed?.Invoke();
    }
}

/// <summary>The finished programs: builds them, keeps their list and starts them.</summary>
public sealed class AppService(DesignService design)
{
    private const string FileList = ".softmaker-files";
    private readonly MetadataStore _store = design.Store;
    private readonly Dictionary<long, RunningApp> _running = [];

    /// <summary>The program built for a project. It is outside its folder, so that a new build does not disturb it.</summary>
    public string Folder(SoftProject project) => Path.Combine(Path.GetDirectoryName(_store.DatabasePath)!, "apps", project.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>The C# and Rust programs become an executable. The others start with their own tools, from the folder of the project.</summary>
    private static bool IsPublished(SoftProject project) =>
        project.Language == "rust" || project.Language == "csharp" && project.Type != ProjectType.Mobile && project.Framework != Catalog.MauiDesktop;

    public RunningApp? Running(long projectId) => _running.TryGetValue(projectId, out var app) && !app.Completion.IsCompleted ? app : null;

    /// <summary>Tests and builds a program, then puts it in the list of the applications, or replaces its previous version.</summary>
    public async Task<SoftApp> FinishAsync(SoftProject project, string version, string notes, Action<string> output, CancellationToken token)
    {
        version = version.Trim();
        if (version.Length is 0 or > 30) throw new InvalidOperationException("Enter a version of 1 to 30 characters, such as 1.0.");
        if (project.Framework is "maui" or "android-java" or "expo")
        {
            throw new InvalidOperationException("This application runs on a phone: it cannot be started from this list.");
        }
        if (Running(project.Id) is not null) throw new InvalidOperationException("Stop the application first: it is running.");
        if (RunService.Plan(project).Test is not null)
        {
            var tested = await RunService.TestAsync(project, output, token);
            if (!tested.Success) throw new InvalidOperationException("A test fails: the application was not finalized. Read the output.");
        }
        else
        {
            await RunService.PrepareAsync(project, output, token);
        }

        var program = "";
        if (IsPublished(project)) program = await PublishAsync(project, output, token);
        var app = _store.App(project.Id);
        if (app is null) return _store.Add(new SoftApp { ProjectId = project.Id, Version = version, Notes = notes.Trim(), Program = program });
        (app.Version, app.Notes, app.Program, app.FinishedAt) = (version, notes.Trim(), program, DateTime.UtcNow);
        _store.Update(app);
        return app;
    }

    private async Task<string> PublishAsync(SoftProject project, Action<string> output, CancellationToken token)
    {
        var (folder, next, previous) = (Folder(project), Folder(project) + ".new", Folder(project) + ".old");
        Folders.Delete(next);
        try
        {
            var rust = project.Language == "rust";
            var program = (rust ? RustScaffolder.Package(project.ForCode()) : project.Code) + (OperatingSystem.IsWindows() ? ".exe" : "");
            if (rust) await BuildRustAsync(project, program, next, output, token);
            else await PublishDotnetAsync(project, next, output, token);
            if (!File.Exists(Path.Combine(next, program))) throw new InvalidOperationException($"The build did not write {program}.");
            var files = Files(next);

            // The files that the program has written in its folder follow it into the new version.
            var list = Path.Combine(folder, FileList);
            if (File.Exists(list))
            {
                var old = (await File.ReadAllLinesAsync(list, token)).Append(FileList).ToHashSet(StringComparer.OrdinalIgnoreCase);
                foreach (var file in Files(folder).Where(f => !old.Contains(f) && !File.Exists(Path.Combine(next, f))))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(next, file))!);
                    File.Copy(Path.Combine(folder, file), Path.Combine(next, file));
                }
            }
            await File.WriteAllLinesAsync(Path.Combine(next, FileList), files, token);

            // Windows refuses to move the folder of a program that runs: the previous version then stays whole.
            Folders.Delete(previous);
            if (Directory.Exists(folder))
            {
                try
                {
                    Directory.Move(folder, previous);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    throw new InvalidOperationException("The previous version is still running. Close it, then finalize again.");
                }
            }
            Directory.Move(next, folder);
            Folders.Delete(previous);
            return program;
        }
        finally
        {
            Folders.Delete(next);
        }

        static string[] Files(string root) => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(root, f)).ToArray();
    }

    /// <summary>
    /// Publishes a C# program in Release. When the project asks for obfuscation or anti-tamper, the work is done on
    /// a copy, so the source of the user is never changed: its strings are hidden in the copy, the program is built,
    /// and (for anti-tamper) sealed with its own hash and built again so the hash takes hold.
    /// </summary>
    private static async Task PublishDotnetAsync(SoftProject project, string next, Action<string> output, CancellationToken token)
    {
        if (project.Language != "csharp" || !(project.Obfuscate || project.AntiTamper))
        {
            await RunService.CheckedAsync(project, new RunCommand("dotnet", "publish", $"src/{project.Code}", "-c", "Release", "-o", next), output, token);
            return;
        }

        var copyRoot = next + ".src";
        Folders.Delete(copyRoot);
        try
        {
            output("> preparing a hardened copy of the project");
            CopyProject(project.Folder, copyRoot);
            var build = project.ForCode();
            build.Folder = copyRoot;
            SecurityService.PrepareProject(build);
            if (project.Obfuscate)
            {
                var hidden = SecurityService.ObfuscateSources(build);
                output($"> hid {hidden} string(s) in the copy");
            }

            await RunService.CheckedAsync(build, new RunCommand("dotnet", "publish", $"src/{build.Code}", "-c", "Release", "-o", next), output, token);
            if (project.AntiTamper && SecurityService.Seal(build, Path.Combine(next, project.Code + ".dll")))
            {
                output("> sealing the program against tampering");
                Folders.Delete(next);
                await RunService.CheckedAsync(build, new RunCommand("dotnet", "publish", $"src/{build.Code}", "-c", "Release", "-o", next), output, token);
            }
        }
        finally
        {
            Folders.Delete(copyRoot);
        }
    }

    private static readonly string[] SkippedFolders = ["bin", "obj", ".git", ".vs", "target", ".venv", "node_modules"];

    /// <summary>Copies a project folder for a hardened build, leaving out the build outputs and the version control.</summary>
    private static void CopyProject(string from, string to)
    {
        foreach (var directory in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(from, directory);
            if (IsSkipped(relative)) continue;
            Directory.CreateDirectory(Path.Combine(to, relative));
        }
        Directory.CreateDirectory(to);
        foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(from, file);
            if (IsSkipped(relative)) continue;
            var target = Path.Combine(to, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
        }

        static bool IsSkipped(string relative) =>
            relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Any(part => SkippedFolders.Contains(part));
    }

    private static async Task BuildRustAsync(SoftProject project, string program, string folder, Action<string> output, CancellationToken token)
    {
        // Named, because the user can have chosen another folder for all the programs in Rust.
        await RunService.CheckedAsync(project, new RunCommand("cargo", "build", "--release", "--target-dir", "target"), output, token);
        var built = Path.Combine(project.Folder, "target", "release");
        Directory.CreateDirectory(folder);
        if (!File.Exists(Path.Combine(built, program))) return;
        File.Copy(Path.Combine(built, program), Path.Combine(folder, program));
        if (!OperatingSystem.IsWindows() || project.Framework != "dioxus") return;
        // With the GNU tools of Rust, the program looks for this library beside it. With the ones of Microsoft, it already holds it.
        var processor = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString();
        var library = new DirectoryInfo(Path.Combine(built, "build")).EnumerateFiles("WebView2Loader.dll", SearchOption.AllDirectories)
            .Where(f => string.Equals(f.Directory!.Name, processor, StringComparison.OrdinalIgnoreCase)).MaxBy(f => f.LastWriteTimeUtc);
        library?.CopyTo(Path.Combine(folder, library.Name));
    }

    /// <summary>Starts an application. A second start of a running one gives the first.</summary>
    public RunningApp Launch(SoftProject project)
    {
        if (Running(project.Id) is { } already) return already;
        Computer.Check(project);
        var app = _store.App(project.Id) ?? throw new InvalidOperationException($"{project.Name} is not in the list of the applications.");
        var plan = RunService.Plan(project);
        var home = Directory.Exists(project.Folder);
        var program = app.Program.Length > 0 ? Path.Combine(Folder(project), app.Program) : "";
        if (program.Length > 0 && !File.Exists(program)) throw new InvalidOperationException("The built program is missing. Finalize the project again.");
        if (program.Length == 0 && !home) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");

        var running = new RunningApp(project.Id);
        if (project.Type == ProjectType.Gui || project.Framework is "avalonia-mobile" or "kivy" or "dioxus")
        {
            var command = program.Length > 0 ? new RunCommand(program) : plan.Start;
            // Like RUN: the files that the program names without a folder are in the project.
            var start = new ProcessStartInfo(command.Program, command.Arguments)
            {
                WorkingDirectory = home ? project.Folder : Folder(project), UseShellExecute = false, CreateNoWindow = true
            };
            RunService.Prepare(start.Environment);
            running.StartWindow(start);
        }
        else if (program.Length > 0)
        {
            var usual = new Uri(plan.Address!);
            running.Port = FreePort(usual.Port);
            running.StartServer((output, token) => ProcessRunner.RunAsync(program, [], home ? project.Folder : Folder(project), onOutput: output, environment: variables =>
            {
                RunService.Prepare(variables);
                variables["ASPNETCORE_CONTENTROOT"] = Folder(project);
                variables["ASPNETCORE_URLS"] = $"{usual.Scheme}://{usual.Host}:{running.Port}";
                variables[RustScaffolder.AddressVariable] = $"127.0.0.1:{running.Port}";
            }, showErrors: true, cancellationToken: token), plan.Address);
        }
        else
        {
            running.StartServer((output, token) => RunService.StartAsync(project, plan, output, token), plan.Address);
        }
        _running[project.Id] = running;
        app.Launches++;
        app.LastLaunchedAt = DateTime.UtcNow;
        _store.Update(app);
        return running;
    }

    /// <summary>The sites of a language all expect the same port: the second one that runs receives another.</summary>
    private int FreePort(int usual)
    {
        var used = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Select(l => l.Port)
            .Concat(_running.Values.Where(a => !a.Completion.IsCompleted).Select(a => a.Port)).ToHashSet();
        return Enumerable.Range(usual, 200).FirstOrDefault(p => !used.Contains(p), usual);
    }

    /// <summary>Takes an application off the list and deletes its built program. The project is kept.</summary>
    public void Remove(SoftProject project)
    {
        if (Running(project.Id) is not null) throw new InvalidOperationException("Stop the application first: it is running.");
        try
        {
            Folders.Delete(Folder(project));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"{project.Name} is still running, or one of its files is open. Close it first.");
        }
        if (_store.App(project.Id) is { } app) _store.Delete(app);
    }

    /// <summary>The servers have no window to stop them once MCPSoftMaker is closed.</summary>
    public void StopServers()
    {
        foreach (var app in _running.Values.Where(a => !a.IsWindow)) app.Stop();
    }
}
