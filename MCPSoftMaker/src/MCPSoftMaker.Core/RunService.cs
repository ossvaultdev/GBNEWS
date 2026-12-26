using System.Text.RegularExpressions;

namespace MCPSoftMaker.Core;

public sealed record RunCommand(string Program, params string[] Arguments)
{
    public override string ToString() => string.Join(' ', [Path.GetFileNameWithoutExtension(Program), .. Arguments]);
}

/// <param name="Prepare">Commands to run before each start.</param>
/// <param name="Test">Nothing when the project has no test.</param>
/// <param name="Address">Where a web program answers, unless its output says otherwise.</param>
/// <param name="Hint">What this framework needs beyond this computer.</param>
public sealed record RunPlan(IReadOnlyList<RunCommand> Prepare, RunCommand Start, RunCommand? Test, string? Address, string Hint);

/// <summary>Starts and tests the program of a project, with the commands of its README.</summary>
public static partial class RunService
{
    public const string Program = "The program", Server = "The REST API server";

    /// <summary>What the project can start.</summary>
    public static IReadOnlyList<string> Targets(SoftProject project) => ModelProject.HasServer(project) ? [Program, Server] : [Program];

    public static RunPlan Plan(SoftProject project, string target = Program)
    {
        var (install, start, test) = Scaffolder.Commands(project.ForCode());
        var hasTests = new[] { "tests", "src/test", "app/src/test" }.Any(f => Directory.Exists(Path.Combine(project.Folder, f)));
        var testing = hasTests ? Command(project, test) : null;
        // On a Mac, "dotnet run" does not start such a program.
        if (project.Framework == Catalog.MauiDesktop && OperatingSystem.IsMacOS()) start = $"dotnet build src/{project.Code} -t:Run";
        if (target == Server)
        {
            return new RunPlan([], new RunCommand("dotnet", "run", "--project", $"src/{project.Code}.Api"), testing, "http://127.0.0.1:5080/api/status", "");
        }
        // The packages are installed once by PrepareAsync. A change of the Django models is applied at each start.
        // C++ configures CMake before each build, so a new source file is picked up.
        RunCommand[] prepare = project.Framework == "django" ? install.Split('\n').Skip(1).Select(c => Command(project, c)).ToArray()
            : project.Language == "cpp" ? [Command(project, install)] : [];
        return new RunPlan(prepare, Command(project, start), testing, Address(project), project.Framework switch
        {
            "maui" or "android-java" => "Connect an Android phone or start an emulator first.",
            "expo" => "Read the code shown below with the application Expo Go on the phone.",
            "dioxus" when OperatingSystem.IsLinux() => "The first time, install the packages listed in the README of the project.",
            Catalog.MauiDesktop when OperatingSystem.IsWindows() => "The first time, run this command as an administrator: dotnet workload install maui-windows",
            _ => ""
        });
    }

    private static string? Address(SoftProject project) => project.Framework switch
    {
        "razor" or "mvc" or "blazor" => "http://localhost:5000",
        "minimalapi" or "controllers" or "fastendpoints" => "http://localhost:5000/api/status",
        "flask" => "http://127.0.0.1:5000",
        "bottle" => "http://127.0.0.1:8080",
        "django" or "fastapi-jinja2" => "http://127.0.0.1:8000",
        "fastapi" => "http://127.0.0.1:8000/docs",
        "litestar" => "http://127.0.0.1:8000/schema",
        "react" or "react-jsx" or "vue" => "http://localhost:5173",
        "express-ejs" or "axum-askama" => "http://localhost:3000",
        "express" or "axum" or "fastify" => "http://localhost:3000/api/status",
        "spring-thymeleaf" => "http://localhost:8080",
        "spring-api" or "javalin" => "http://localhost:8080/api/status",
        "drogon" => "http://localhost:8080",
        "crow" => "http://localhost:8080/api/status",
        "pwa" => "http://localhost:5000",
        _ => null
    };

    /// <summary>
    /// The address in a line written by a server when it is ready, with the page of <paramref name="expected"/>.
    /// Only this computer is accepted: a program may write any other address.
    /// </summary>
    public static string? FindAddress(string line, string? expected)
    {
        if (expected is null) return null;
        var match = AddressPattern().Match(line);
        if (!match.Success) return null;
        var page = new Uri(expected).PathAndQuery;
        if (match.Groups["port"].Success) return $"http://localhost:{match.Groups["port"].Value}{page}";
        var host = match.Groups["host"].Value is "0.0.0.0" or "[::]" ? "localhost" : match.Groups["host"].Value;
        return $"{match.Groups["scheme"].Value}://{host}:{match.Groups["number"].Value}{page}";
    }

    /// <summary>Installs the packages of a Python or Node.js project, inside its folder, when they are missing or have changed.</summary>
    public static async Task PrepareAsync(SoftProject project, Action<string> output, CancellationToken token)
    {
        if (!Directory.Exists(project.Folder)) throw new InvalidOperationException($"The folder {project.Folder} no longer exists.");
        Computer.Check(project);
        var (list, folder) = project.Language switch
        {
            "python" => ("requirements.txt", ".venv"),
            "typescript" => ("package.json", "node_modules"),
            _ => ("", "")
        };
        if (list.Length == 0 || !File.Exists(Path.Combine(project.Folder, list))) return;
        var packages = Path.Combine(project.Folder, folder);
        var stamp = Path.Combine(packages, ".softmaker");
        var wanted = await File.ReadAllTextAsync(Path.Combine(project.Folder, list), token);
        if (File.Exists(stamp) && await File.ReadAllTextAsync(stamp, token) == wanted) return;

        if (project.Language == "python")
        {
            if (!File.Exists(Python(project)))
            {
                await CheckedAsync(project, new RunCommand(OperatingSystem.IsWindows() ? "python" : "python3", "-m", "venv", folder), output, token);
            }
            await CheckedAsync(project, new RunCommand(Python(project), "-m", "pip", "install", "--disable-pip-version-check", "-r", list), output, token);
        }
        else
        {
            await CheckedAsync(project, Command(project, "npm install"), output, token);
        }
        Directory.CreateDirectory(packages);
        // An existing repository may not ignore this folder.
        await File.WriteAllTextAsync(Path.Combine(packages, ".gitignore"), "*\n", token);
        await File.WriteAllTextAsync(stamp, wanted, token);
    }

    /// <summary>Prepares and starts the program, then waits for its end or for a cancellation.</summary>
    public static async Task<ProcessResult> StartAsync(SoftProject project, RunPlan plan, Action<string> output, CancellationToken token)
    {
        await PrepareAsync(project, output, token);
        foreach (var command in plan.Prepare) await CheckedAsync(project, command, output, token);
        return await RunAsync(project, plan.Start, output, token);
    }

    public static async Task<ProcessResult> TestAsync(SoftProject project, Action<string> output, CancellationToken token)
    {
        var test = Plan(project).Test ?? throw new InvalidOperationException("This project has no test. Ask Claude Code to write some.");
        await PrepareAsync(project, output, token);
        return await RunAsync(project, test, output, token);
    }

    internal static async Task CheckedAsync(SoftProject project, RunCommand command, Action<string> output, CancellationToken token)
    {
        var result = await RunAsync(project, command, output, token);
        if (!result.Success) throw new InvalidOperationException($"\"{command}\" failed. Read its output.");
    }

    internal static async Task<ProcessResult> RunAsync(SoftProject project, RunCommand command, Action<string> output, CancellationToken token)
    {
        output($"> {command}");
        var result = await ProcessRunner.RunAsync(command.Program, command.Arguments, project.Folder, onOutput: output,
            environment: Prepare, showErrors: true, cancellationToken: token);
        if (result.ExitCode == -1 && result.Error.StartsWith("Unable to start", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(Missing(command.Program));
        }
        return result;
    }

    internal static void Prepare(IDictionary<string, string?> variables)
    {
        // Each line appears when it is written, as plain text.
        variables["PYTHONUNBUFFERED"] = "1";
        variables["PYTHONIOENCODING"] = "utf-8";
        variables["NO_COLOR"] = "1";
        variables["CARGO_TERM_COLOR"] = "never";
        // The build servers of .NET would keep the output open after the end of the command.
        variables["MSBUILDDISABLENODEREUSE"] = "1";
        variables["UseSharedCompilation"] = "false";
        variables["DOTNET_CLI_USE_MSBUILD_SERVER"] = "0";
        // Set when an editor has started MCPSoftMaker: Electron would not open its window.
        variables.Remove("ELECTRON_RUN_AS_NODE");
    }

    private static string Missing(string program) => Path.GetFileNameWithoutExtension(program) switch
    {
        "npm" => "npm was not found. Install Node.js from https://nodejs.org, then restart MCPSoftMaker.",
        "python" or "python3" => "Python was not found. Install it from https://www.python.org, then restart MCPSoftMaker.",
        "mvn" => "Maven was not found. Install Java and Maven (https://maven.apache.org), then restart MCPSoftMaker.",
        "gradle" => "Gradle was not found. Open the project in Android Studio, which brings Java, Gradle and the Android SDK.",
        "cargo" => "Rust was not found. Install it from https://rustup.rs, then restart MCPSoftMaker.",
        "cmake" => "CMake was not found. Install it from https://cmake.org and a C++ compiler, then restart MCPSoftMaker.",
        "ctest" => "CMake was not found. Install it from https://cmake.org and a C++ compiler, then restart MCPSoftMaker.",
        "dotnet" => "The .NET SDK was not found. Install it from https://dotnet.microsoft.com, then restart MCPSoftMaker.",
        var other => $"{other} was not found."
    };

    private static string Python(SoftProject project) => OperatingSystem.IsWindows()
        ? Path.Combine(project.Folder, ".venv", "Scripts", "python.exe") : Path.Combine(project.Folder, ".venv", "bin", "python");

    // The names of the projects hold no space: these commands can be cut at each one.
    private static RunCommand Command(SoftProject project, string line)
    {
        var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var program = words[0] switch
        {
            "python" => Python(project),
            // On Windows, these are command files, which must be named completely.
            "npm" or "mvn" or "gradle" when OperatingSystem.IsWindows() =>
                ProcessRunner.FindOnPath(words[0] + ".cmd", words[0] + ".bat", words[0] + ".exe") ?? words[0],
            var other => other
        };
        return new RunCommand(program, words[1..]);
    }

    [GeneratedRegex(@"(?<scheme>https?)://(?<host>localhost|127\.0\.0\.1|0\.0\.0\.0|\[::\]):(?<number>\d{2,5})|started on port\(?s?\)?:? (?<port>\d{2,5})")]
    private static partial Regex AddressPattern();
}
