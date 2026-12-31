using System.Diagnostics;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Engines.Services;

/// <summary>Finds the Ollama installed on this computer and starts its server without a window.</summary>
public sealed class OllamaLauncher(IOllamaClient client, StudioSettings settings) : IOllamaLauncher, IDisposable
{
    private static readonly TimeSpan StartTimeout = TimeSpan.FromSeconds(30);

    private Process? _process;

    public bool CanStop => _process is { HasExited: false };

    public string? FindProgram()
    {
        if (!string.IsNullOrWhiteSpace(settings.OllamaPath))
        {
            var chosen = settings.OllamaPath.Trim().Trim('"');
            return File.Exists(chosen) ? chosen : null;
        }

        var name = OperatingSystem.IsWindows() ? "ollama.exe" : "ollama";
        var folders = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Append(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Ollama"))
            .Append(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Ollama"));
        if (!OperatingSystem.IsWindows())
        {
            folders = folders
                .Append("/usr/local/bin")
                .Append("/opt/homebrew/bin")
                .Append("/Applications/Ollama.app/Contents/Resources");
        }

        return folders.Select(folder => Path.Combine(folder.Trim('"'), name)).FirstOrDefault(File.Exists);
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (await client.IsRunningAsync(cancellationToken))
        {
            return;
        }

        var address = StudioSettings.ServerUri(settings.OllamaAddress);
        if (!address.IsLoopback)
        {
            throw new InvalidOperationException(
                UiText.T("This Ollama is on another computer: start it there, or restore the local address."));
        }

        var program = FindProgram() ?? throw new FileNotFoundException(
            UiText.T("Ollama is not installed on this computer, or its program was not found."));

        Stop();
        var start = new ProcessStartInfo(program, "serve")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true,
            RedirectStandardOutput = true
        };
        start.Environment["OLLAMA_HOST"] = address.Authority;
        var process = Process.Start(start)
            ?? throw new InvalidOperationException(UiText.T("Ollama could not be started."));
        _process = process;

        // Without a reader, the program would stop once the pipe is full.
        string? lastLine = null;
        process.ErrorDataReceived += (_, line) => lastLine = line.Data ?? lastLine;
        process.OutputDataReceived += (_, _) => { };
        process.BeginErrorReadLine();
        process.BeginOutputReadLine();

        var clock = Stopwatch.StartNew();
        try
        {
            while (!await client.IsRunningAsync(cancellationToken))
            {
                if (process.HasExited)
                {
                    throw new InvalidOperationException(UiText.F("Ollama stopped at once: {0}", lastLine ?? "?"));
                }

                if (clock.Elapsed > StartTimeout)
                {
                    throw new TimeoutException(UiText.T("Ollama was started but does not answer."));
                }

                await Task.Delay(300, cancellationToken);
            }
        }
        catch
        {
            Stop();
            throw;
        }
    }

    public void Stop()
    {
        if (_process is null)
        {
            return;
        }

        try
        {
            // The models run in child programs.
            _process.Kill(entireProcessTree: true);
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // Already stopped.
        }

        _process.Dispose();
        _process = null;
    }

    public void Dispose() => Stop();
}
