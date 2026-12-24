using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.ViewModels;

public sealed record ProjectEntry(SoftProject Project, int Number)
{
    public string Title => Project.Name;
    public string Subtitle => $"{Project.GroupName}  |  {Catalog.Framework(Project.Framework).Name}{(Project.Locked ? "  |  LOCKED" : "")}";
}

public sealed partial class MainViewModel : ObservableObject
{
    private const string AllGroups = "ALL GROUPS";
    private readonly MetadataStore _store;
    private readonly DesignService _design;
    private readonly ProjectService _projects;
    private readonly IReadOnlyList<EditorInfo> _editors;
    private long _version;
    private bool _refreshing;

    public MainViewModel(MetadataStore store, IReadOnlyList<EditorInfo>? editors = null)
    {
        _store = store;
        _design = new DesignService(store);
        _projects = new ProjectService(_design);
        _editors = editors ?? EditorService.Detect();
        _version = store.ExternalVersion;
        Refresh(null);
        NewProject();
    }

    /// <summary>Asks the user to confirm. Set by the window.</summary>
    public Func<string, Task<bool>> Confirm { get; set; } = _ => Task.FromResult(false);

    public ObservableCollection<ProjectEntry> Projects { get; } = [];
    public ObservableCollection<string> Groups { get; } = [];
    [ObservableProperty] public partial string SelectedGroup { get; set; } = AllGroups;
    [ObservableProperty] public partial ProjectEntry? SelectedProject { get; set; }
    [ObservableProperty] public partial object? Page { get; set; }

    partial void OnSelectedProjectChanged(ProjectEntry? value)
    {
        if (_refreshing || value is null) return;
        if (Page is WorkspaceViewModel { IsBusy: true } busy)
        {
            // Claude Code is working: its output must stay visible.
            busy.Status = "Wait until the current work ends, or stop it, before changing workspace.";
            Refresh(busy.Project.Id);
            return;
        }
        if (Page is NewProjectViewModel { IsBusy: true } creation)
        {
            creation.Error = "Wait until the project is created, or cancel, before opening a workspace.";
            Refresh(null);
            return;
        }
        Page = new WorkspaceViewModel(value.Project, value.Number, _design, _projects, _editors, Confirm, () => Refresh(value.Project.Id));
    }

    partial void OnSelectedGroupChanged(string value)
    {
        if (!_refreshing && value is not null) Refresh(SelectedProject?.Project.Id);
    }

    [RelayCommand]
    private void NewProject()
    {
        if (Page is WorkspaceViewModel { IsBusy: true } or NewProjectViewModel { IsBusy: true }) return;
        SelectedProject = null;
        var last = _store.Projects().MaxBy(p => p.CreatedAt);
        var parent = last is null
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos")
            : Path.GetDirectoryName(last.Folder)!;
        Page = new NewProjectViewModel(_projects, parent, _editors, (project, warnings) =>
        {
            SelectedGroup = AllGroups;
            Refresh(null);
            Page = null;
            SelectedProject = Projects.First(p => p.Project.Id == project.Id);
            if (warnings.Count > 0 && Page is WorkspaceViewModel workspace)
            {
                workspace.Status = "Project created. " + string.Join("  ", warnings);
            }
            return Task.CompletedTask;
        });
    }

    [RelayCommand]
    private async Task RemoveProjectAsync()
    {
        if (SelectedProject is not { Project: var project } || Page is WorkspaceViewModel { IsBusy: true }) return;
        if (!await Confirm($"Remove {project.Name} from MCPSoftMaker? Its screens, links and functions are deleted from the " +
                           $"database. The files in {project.Folder} and on GitHub are kept."))
        {
            return;
        }
        _store.Delete(project);
        Refresh(null);
        NewProject();
    }

    /// <summary>Shows what a Claude Code session has changed through the MCP server.</summary>
    public void RefreshIfChanged()
    {
        var version = _store.ExternalVersion;
        if (version == _version) return;
        _version = version;
        Refresh(SelectedProject?.Project.Id);
        if (Page is WorkspaceViewModel workspace)
        {
            if (_store.Find<SoftProject>(workspace.Project.Id) is null) NewProject();
            else workspace.Reload();
        }
    }

    private void Refresh(long? selected)
    {
        _refreshing = true;
        var projects = _store.Projects();
        string[] groups = [AllGroups, .. projects.Select(p => p.GroupName).Distinct(StringComparer.OrdinalIgnoreCase)];
        if (!groups.SequenceEqual(Groups))
        {
            var group = SelectedGroup;
            Groups.Clear();
            foreach (var name in groups) Groups.Add(name);
            SelectedGroup = groups.Contains(group) ? group : AllGroups;
        }
        Projects.Clear();
        var number = 0;
        foreach (var project in projects)
        {
            number++;
            if (SelectedGroup == AllGroups || project.GroupName.Equals(SelectedGroup, StringComparison.OrdinalIgnoreCase))
            {
                Projects.Add(new ProjectEntry(project, number));
            }
        }
        SelectedProject = Projects.FirstOrDefault(p => p.Project.Id == selected);
        _refreshing = false;
    }
}
