using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace MCPSoftMaker.Core;

public sealed record ProcessResult(int ExitCode, string Output, string Error)
{
    public bool Success => ExitCode == 0;

    /// <summary>Windows cut the output of the program, although nobody stopped it.</summary>
    public bool Interrupted { get; init; }
    public string Message => string.Join(Environment.NewLine,
        new[] { Error.Trim(), Output.Trim() }.Where(x => x.Length > 0));
}

public static class ProcessRunner
{
    /// <summary>
    /// Runs a program without a shell, so an argument is never interpreted as a command.
    /// The output goes line by line to <paramref name="onOutput"/> when there is one, otherwise into the result.
    /// The errors go there too with <paramref name="showErrors"/>, for a program that is watched while it runs.
    /// </summary>
    public static async Task<ProcessResult> RunAsync(
        string program,
        IEnumerable<string> arguments,
        string? folder = null,
        TimeSpan? timeout = null,
        string? input = null,
        Action<string>? onOutput = null,
        Action<IDictionary<string, string?>>? environment = null,
        bool showErrors = false,
        CancellationToken cancellationToken = default)
    {
        var start = new ProcessStartInfo(program)
        {
            WorkingDirectory = folder ?? "",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }
        environment?.Invoke(start.Environment);

        using var process = new Process { StartInfo = start };
        try
        {
            process.Start();
        }
        catch (Win32Exception exception)
        {
            return new ProcessResult(-1, "", $"Unable to start {program}: {exception.Message}");
        }

        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (timeout.HasValue)
        {
            limit.CancelAfter(timeout.Value);
        }

        // Stopped at the moment of the cancellation: when the window closes, the code after an await may never run.
        using var stop = limit.Token.Register(Kill);
        var output = new StringBuilder();
        try
        {
            // The output is read while the input is written: a full pipe would block both sides.
            var reading = ReadOutputAsync();
            var errors = showErrors && onOutput is not null ? ShowErrorsAsync(onOutput) : process.StandardError.ReadToEndAsync(limit.Token);
            try
            {
                if (input is not null)
                {
                    await process.StandardInput.WriteAsync(input.AsMemory(), limit.Token);
                }
                process.StandardInput.Close();
            }
            catch (IOException)
            {
                // The program ended without reading its input; its exit code tells why.
            }

            await reading;
            var error = await errors;
            await process.WaitForExitAsync(limit.Token);
            return new ProcessResult(process.ExitCode, output.ToString(), error);
        }
        catch (OperationCanceledException)
        {
            // The kill was asked for; wait for the program to really end, so its port is free once this returns.
            Kill();
            try { await process.WaitForExitAsync(new CancellationTokenSource(TimeSpan.FromSeconds(10)).Token); }
            catch (Exception exception) when (exception is OperationCanceledException or InvalidOperationException) { }
            cancellationToken.ThrowIfCancellationRequested();
            if (!limit.IsCancellationRequested)
            {
                return new ProcessResult(-1, output.ToString(), $"The output of {Path.GetFileName(program)} was interrupted.") { Interrupted = true };
            }
            return new ProcessResult(-1, output.ToString(), $"{Path.GetFileName(program)} did not answer in time.");
        }

        void Kill()
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (Exception exception) when (exception is InvalidOperationException or Win32Exception or AggregateException)
            {
                // It has just ended.
            }
        }

        async Task<string> ShowErrorsAsync(Action<string> show)
        {
            while (await process.StandardError.ReadLineAsync(limit.Token) is { } line) show(line);
            return "";
        }

        async Task ReadOutputAsync()
        {
            while (await process.StandardOutput.ReadLineAsync(limit.Token) is { } line)
            {
                if (onOutput is null) output.AppendLine(line);
                else onOutput(line);
            }
        }
    }

    public static string? FindOnPath(params string[] names) =>
        (Environment.GetEnvironmentVariable("PATH") ?? "")
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(folder => names.Select(name => Path.Combine(folder.Trim('"'), name)))
            .FirstOrDefault(File.Exists);
}
