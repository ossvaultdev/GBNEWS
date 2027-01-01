#:property PublishAot=false
// Tries the real installers of this system: each one installs in an empty folder, its program starts, then it is removed.
// dotnet run --file .github/check-installers.cs
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

bool windows = OperatingSystem.IsWindows(), mac = OperatingSystem.IsMacOS();
var root = Path.GetDirectoryName(Folder())!;
var names = new[] { "DPRM", "LMMarketPulse", "OmniAIStudio", "MCPSoftMaker" };
var end = !mac ? "" : RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "-AppleSilicon" : "-Intel";
var system = windows ? "WINDOWS" : mac ? "MACOS" : "LINUX";

// Each installer has its own folders: they are tried together.
await Task.WhenAll(names.Select(name => Task.Run(() => CheckAsync(name, Path.Combine(root, name, "Installation", system, $"{name}Setup{end}{(windows ? ".exe" : "")}")))));
Console.WriteLine("Every installer of this system works.");

async Task CheckAsync(string name, string installer)
{
    Demand(File.Exists(installer), installer);
    var work = Directory.CreateTempSubdirectory("softmaker-installer-").FullName;
    try
    {
        var setup = Path.Combine(work, Path.GetFileName(installer));
        File.Copy(installer, setup);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(setup, (UnixFileMode)0b111_101_101);
        var target = Directory.CreateDirectory(Path.Combine(work, "home")).FullName;
        Dictionary<string, string?> environment = new() { ["SOFTMAKER_INSTALL_ROOT"] = target, ["MCPSOFTMAKER_DB"] = Path.Combine(work, "maker.db") };
        await StaysOpenAsync(setup, environment);
        // The path comes from the installer itself; a program without a console on Windows still writes to a pipe.
        var program = (await RunAsync(setup, ["--try", "install"], environment)).Split('\n')[^1].Trim();
        Demand(File.Exists(program), program);
        Say(setup, "installed");
        if (name == "DPRM") await ShowsItsPageAsync(program, environment);
        else
        {
            if (name == "MCPSoftMaker") await AnswersAsServerAsync(program, environment);
            await StaysOpenAsync(program, environment);
        }
        if (mac)
        {
            var contents = Path.GetDirectoryName(Path.GetDirectoryName(program))!;
            await RunAsync("plutil", ["-lint", Path.Combine(contents, "Info.plist")], environment);
            Demand(File.Exists(Path.Combine(contents, "Resources", "softmaker.icns")), "The icon is missing.");
        }
        // Installed again above itself, as an update.
        await RunAsync(setup, ["--try", "install"], environment);
        await RunAsync(setup, ["--try", "uninstall"], environment);
        Demand(!File.Exists(program), "The program is still there.");
        var left = Directory.GetFiles(target, "*", SearchOption.AllDirectories);
        Demand(left.All(file => name == "DPRM" && file.Contains("App_Data")), string.Join(", ", left));
        Say(setup, "updated, then removed");
    }
    finally
    {
        try
        {
            Directory.Delete(work, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // An antivirus still reads a file: the temporary folder is cleaned later.
        }
    }
}

static ProcessStartInfo Start(string program, IEnumerable<string> arguments, Dictionary<string, string?> environment)
{
    var start = new ProcessStartInfo(program, arguments)
    {
        RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8, WorkingDirectory = Path.GetDirectoryName(program) ?? "", UseShellExecute = false
    };
    foreach (var (key, value) in environment) start.Environment[key] = value;
    // The installed programs bring their own .NET: they must not need the one of this computer.
    foreach (var key in start.Environment.Keys.Where(k => k.StartsWith("DOTNET_ROOT") || k == "DOTNET_HOST_PATH").ToArray()) start.Environment.Remove(key);
    return start;
}

static async Task<string> RunAsync(string program, string[] arguments, Dictionary<string, string?> environment)
{
    using var process = Process.Start(Start(program, arguments, environment))!;
    try
    {
        var (output, errors) = (process.StandardOutput.ReadToEndAsync(), process.StandardError.ReadToEndAsync());
        await process.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(2));
        Demand(process.ExitCode == 0, $"{program} {string.Join(' ', arguments)}: {process.ExitCode}\n{await output}\n{await errors}");
        return (await output).Trim();
    }
    finally
    {
        await StopAsync(process);
    }
}

static async Task StopAsync(Process process)
{
    if (process.HasExited) return;
    process.Kill(true);
    await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));
}

static async Task AnswersAsServerAsync(string program, Dictionary<string, string?> environment)
{
    using var server = Process.Start(Start(program, ["--mcp"], environment))!;
    server.ErrorDataReceived += (_, _) => { };
    server.BeginErrorReadLine();
    try
    {
        await AskAsync(1, "initialize", """{"protocolVersion": "2025-06-18", "capabilities": {}, "clientInfo": {"name": "check", "version": "1"}}""");
        await WriteAsync("""{"jsonrpc": "2.0", "method": "notifications/initialized"}""");
        var tools = (await AskAsync(2, "tools/list", "{}")).GetProperty("tools").EnumerateArray().Select(tool => tool.GetProperty("name").GetString()).ToArray();
        Demand(tools.Contains("create_project"), string.Join(", ", tools));
        server.StandardInput.Close();
        await server.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(30));
        Demand(server.ExitCode == 0, $"The MCP server stopped with the code {server.ExitCode}.");
        Say(program, $"the MCP server answers, {tools.Length} tools");
    }
    finally
    {
        await StopAsync(server);
    }

    async Task WriteAsync(string line)
    {
        await server.StandardInput.WriteAsync(line + "\n");
        await server.StandardInput.FlushAsync();
    }

    async Task<JsonElement> AskAsync(int number, string method, string parameters)
    {
        await WriteAsync($$"""{"jsonrpc": "2.0", "id": {{number}}, "method": "{{method}}", "params": {{parameters}}}""");
        var line = await server.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromMinutes(1)) ?? throw new InvalidOperationException("The MCP server gave no answer.");
        return JsonDocument.Parse(line).RootElement.GetProperty("result");
    }
}

static async Task StaysOpenAsync(string program, Dictionary<string, string?> environment)
{
    using var window = Process.Start(Start(program, [], environment))!;
    var output = new StringBuilder();
    window.OutputDataReceived += (_, line) => { lock (output) output.AppendLine(line.Data); };
    window.ErrorDataReceived += (_, line) => { lock (output) output.AppendLine(line.Data); };
    window.BeginOutputReadLine();
    window.BeginErrorReadLine();
    try
    {
        await Task.Delay(TimeSpan.FromSeconds(12));
        if (window.HasExited) throw new InvalidOperationException($"The window closed with the code {window.ExitCode}.\n{output}");
    }
    finally
    {
        await StopAsync(window);
    }
    Say(program, "its window opens and stays open");
}

async Task ShowsItsPageAsync(string program, Dictionary<string, string?> environment)
{
    const string address = "http://localhost:5988";
    using var server = Process.Start(Start(Path.Combine(Path.GetDirectoryName(program)!, "GBNews_PRJ1" + (windows ? ".exe" : "")), ["--urls", address], environment))!;
    server.BeginOutputReadLine();
    server.BeginErrorReadLine();
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
    try
    {
        for (var attempt = 0; attempt < 60; attempt++)
        {
            Demand(!server.HasExited, "The site stopped.");
            try
            {
                Demand((await http.GetStringAsync(address + "/?lang=en")).Contains("DPRM"), "The page is not the one of the site.");
                Say(program, "the site shows its page");
                return;
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
            {
                await Task.Delay(1000);
            }
        }
        throw new InvalidOperationException("The site did not answer in a minute.");
    }
    finally
    {
        await StopAsync(server);
    }
}

static void Say(string program, string text) => Console.WriteLine($"{Path.GetFileName(program)}: {text}");

static void Demand(bool condition, string problem)
{
    if (!condition) throw new InvalidOperationException(problem);
}

static string Folder([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;
