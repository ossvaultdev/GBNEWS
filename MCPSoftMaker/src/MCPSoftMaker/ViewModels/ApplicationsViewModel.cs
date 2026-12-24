using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.ViewModels;

public sealed partial class AppRow(SoftProject project, SoftApp app) : ObservableObject
{
    public SoftProject Project { get; } = project;
    public SoftApp App { get; } = app;
    public string Title => $"{Project.Name}  {App.Version}";
    public string Subtitle => $"{Project.GroupName}  |  {Catalog.Framework(Project.Framework).Name}";
    public string Description => App.Notes.Length > 0 ? App.Notes : Project.Description;
    public string Use => $"Finalized {App.FinishedAt.ToLocalTime():yyyy-MM-dd}  |  " + (App.LastLaunchedAt is { } last
        ? $"Started {ProjectRow.Count(App.Launches, "time")}, last on {last.ToLocalTime():yyyy-MM-dd HH:mm}" : "Never started");
    [ObservableProperty] public partial bool IsRunning { get; set; }
}

/// <summary>The APPLICATIONS page: the finished programs, to use and to manage.</summary>
public sealed partial class ApplicationsViewModel : WorkPage
{
    private readonly MetadataStore _store;
    private readonly AppService _apps;
    private readonly Dialogs _dialogs;
    private readonly Action<SoftProject, Stage?> _open;

    public ApplicationsViewModel(MetadataStore store, AppService apps, Dialogs dialogs, Action<SoftProject, Stage?> open)
    {
        (_store, _apps, _dialogs, _open) = (store, apps, dialogs, open);
        Load();
    }

    public ObservableCollection<AppRow> Items { get; } = [];
    [ObservableProperty] public partial string Search { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    public partial AppRow? Selected { get; set; }
    [ObservableProperty] public partial string Output { get; set; } = "";
    [ObservableProperty] public partial string? Address { get; set; }
    [ObservableProperty] public partial bool IsEmpty { get; set; }
    public bool HasSelection => Selected is not null;

    partial void OnSearchChanged(string value) => Load();
    partial void OnSelectedChanged(AppRow? value) => ShowOutput();

    public void Load()
    {
        var selected = Selected?.Project.Id;
        var projects = _store.Projects().ToDictionary(p => p.Id);
        var apps = _store.Apps().Where(a => projects.ContainsKey(a.ProjectId)).ToArray();
        IsEmpty = apps.Length == 0;
        Items.Clear();
        foreach (var row in apps.Select(a => new AppRow(projects[a.ProjectId], a))
                     .Where(r => $"{r.Title} {r.Subtitle} {r.Description}".Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase))
                     .OrderBy(r => r.Project.Name, StringComparer.OrdinalIgnoreCase))
        {
            if (_apps.Running(row.Project.Id) is { } running) Follow(row, running);
            Items.Add(row);
        }
        Selected = Items.FirstOrDefault(r => r.Project.Id == selected) ?? Items.FirstOrDefault();
    }

    private void ShowOutput()
    {
        var running = Selected is { } row ? _apps.Running(row.Project.Id) : null;
        Output = running?.Output ?? "";
        Address = running?.Address;
    }

    [RelayCommand]
    private void Launch() => Try(() =>
    {
        if (Selected is not { } row) return;
        if (row.IsRunning)
        {
            Status = $"{row.Project.Name} is already running.";
            return;
        }
        var running = _apps.Launch(row.Project);
        Load();
        ShowOutput();
        Status = running.IsWindow ? $"{row.Project.Name} is opening in its own window." : $"{row.Project.Name} is starting. It stops with STOP, or when MCPSoftMaker closes.";
    });

    /// <summary>Keeps the row up to date until the application ends.</summary>
    private async void Follow(AppRow row, RunningApp running)
    {
        row.IsRunning = true;
        var waiting = false;
        running.Changed += Show;
        var reason = await running.Completion;
        running.Changed -= Show;
        row.IsRunning = false;
        if (!Items.Contains(row)) return;
        if (Selected == row)
        {
            Output = running.Output;
            Address = null;
        }
        Status = reason.Length > 0 ? $"{row.Project.Name}: {reason}" : $"{row.Project.Name} has ended.";

        // Many lines are drawn together.
        void Show()
        {
            if (waiting) return;
            waiting = true;
            Dispatcher.UIThread.Post(() => DispatcherTimer.RunOnce(() =>
            {
                waiting = false;
                if (Selected == row && row.IsRunning) ShowOutput();
            }, TimeSpan.FromMilliseconds(150)));
        }
    }

    [RelayCommand]
    private void Stop()
    {
        if (Selected is { } row) _apps.Running(row.Project.Id)?.Stop();
    }

    [RelayCommand]
    private void OpenAddress()
    {
        if (Address is { } address) Process.Start(new ProcessStartInfo(address) { UseShellExecute = true })?.Dispose();
    }

    [RelayCommand]
    private void OpenWorkspace()
    {
        if (Selected is { } row) _open(row.Project, Stage.Design);
    }

    [RelayCommand]
    private void Update()
    {
        if (Selected is { } row) _open(row.Project, Stage.Run);
    }

    [RelayCommand]
    private async Task RemoveAsync()
    {
        if (Selected is not { } row) return;
        if (!await _dialogs.Confirm($"Remove {row.Title} from the applications? Its built program is deleted, with the data that it saved in its own folder. " +
                                    "The project, its files and its design are kept: you can finalize it again."))
        {
            return;
        }
        Try(() =>
        {
            _apps.Remove(row.Project);
            Load();
            Status = $"{row.Project.Name} was removed from the applications.";
        });
    }
}
