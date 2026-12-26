using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;

namespace MCPSoftMaker.ViewModels;

/// <summary>The RUN stage: starts, tests and finalizes the program of the workspace.</summary>
public sealed partial class WorkspaceViewModel
{
    [ObservableProperty] public partial IReadOnlyList<string> RunTargets { get; private set; }
    [ObservableProperty] public partial string? RunTarget { get; set; }
    [ObservableProperty] public partial string RunOutput { get; set; } = "";
    [ObservableProperty] public partial string RunHint { get; set; } = "";
    [ObservableProperty] public partial string FinishHint { get; set; } = "";
    [ObservableProperty] public partial string Version { get; set; } = "1.0";
    [ObservableProperty] public partial string ReleaseNotes { get; set; } = "";
    [ObservableProperty] public partial bool HasFailed { get; set; }
    /// <summary>The page of a web program that answers now.</summary>
    [ObservableProperty] public partial string? Address { get; set; }

    partial void OnRunTargetChanged(string? value) => ShowPlan();

    private void LoadRun()
    {
        var targets = RunService.Targets(Project);
        if (!targets.SequenceEqual(RunTargets))
        {
            RunTargets = targets;
            RunTarget = targets[0];
        }
        ShowPlan();
        var app = Store.App(Project.Id);
        if (app is not null && !IsBusy) Version = app.Version;
        FinishHint = app is null
            ? "When the program is ready: runs the tests, builds the final version and adds it to APPLICATIONS, where you start it with one click."
            : $"Version {app.Version} is in APPLICATIONS since {app.FinishedAt.ToLocalTime():yyyy-MM-dd HH:mm}. Finalize again to replace it.";
    }

    private void ShowPlan()
    {
        var plan = RunService.Plan(Project, RunTarget ?? RunService.Program);
        RunHint = $"Command: {plan.Start}.  {plan.Hint}".TrimEnd();
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task RunAsync() => ExecuteAsync("The program is running. STOP ends it, and so does closing its window.", async (output, token) =>
    {
        var plan = RunService.Plan(Project, RunTarget ?? RunService.Program);
        var result = await RunService.StartAsync(Project, plan, line =>
        {
            output(line);
            if (Address is null && RunService.FindAddress(line, plan.Address) is { } address)
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    if (IsBusy) Address = address;
                });
            }
        }, token);
        HasFailed = !result.Success;
        Status = result.Success ? "The program has ended." : $"The program ended with an error (code {result.ExitCode}). Read the output.";
    });

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task TestAsync() => ExecuteAsync("The tests are running...", async (output, token) =>
    {
        var result = await RunService.TestAsync(Project, output, token);
        HasFailed = !result.Success;
        Status = result.Success ? "All the tests pass." : "A test fails, or the program does not build. Read the output.";
    });

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task FinishAsync()
    {
        if (_license.IsDemo)
        {
            Status = "This is the demo. Enter your license key to finalize and ship your program.";
            return Task.CompletedTask;
        }
        return ExecuteAsync("Testing and building the final version...", async (output, token) =>
        {
            var app = await _apps.FinishAsync(Project, Version, ReleaseNotes, output, token);
            ReleaseNotes = "";
            LoadRun();
            Status = $"{Project.Name} {app.Version} is in APPLICATIONS.";
        });
    }

    private Task ExecuteAsync(string status, Func<Action<string>, CancellationToken, Task> work) => WorkAsync(async token =>
    {
        _runOutput.Start("");
        (HasFailed, Status) = (false, status);
        try
        {
            await work(_runOutput.Report, token);
        }
        catch (OperationCanceledException)
        {
            Status = "Stopped.";
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            HasFailed = true;
            _runOutput.Report(Failures.Explain(exception));
            throw;
        }
        finally
        {
            Address = null;
            _runOutput.Flush();
        }
    });

    [RelayCommand]
    private void OpenAddress()
    {
        if (Address is { } address) Computer.Open(address);
    }

    /// <summary>Prepares a request for Claude Code with the end of the output, where the error is.</summary>
    [RelayCommand]
    private void PromptFix()
    {
        var end = RunOutput.Length > 4000 ? RunOutput[^4000..] : RunOutput;
        Prompt = Translator.T("The program or its tests fail. Find the cause, correct it, then build and test again. End of the output:") + $"{Environment.NewLine}{Environment.NewLine}{end.Trim()}";
        Stage = Stage.Claude;
    }
}
