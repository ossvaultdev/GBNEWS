using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;

namespace MCPSoftMaker.ViewModels;

public sealed record ProjectEntry(SoftProject Project, int Number)
{
    public string Title => Project.Name;
    public string Subtitle => $"{Project.GroupName}  |  {Catalog.Framework(Project.Framework).Name}{(Project.Locked ? "  |  LOCKED" : "")}";
}

/// <summary>A page that can be in the middle of a work that must not be lost.</summary>
public interface IPage
{
    bool IsBusy { get; }
    /// <summary>Tells the user why another page cannot be opened now.</summary>
    void RefuseToLeave();
    void StopWork();
    /// <summary>The language has changed: writes again the texts that the page puts together itself.</summary>
    void Rewrite() { }
}

/// <summary>The questions that a page asks to the user. Without a window, each one is cancelled.</summary>
public sealed class Dialogs
{
    public Func<string, Task<bool>> Confirm { get; set; } = _ => Task.FromResult(false);
    /// <summary>Asks for a text, from a proposed one. Returns nothing when the user cancels.</summary>
    public Func<string, string, Task<string?>> AskText { get; set; } = (_, _) => Task.FromResult<string?>(null);
    /// <summary>The file to write, from the name of the project.</summary>
    public Func<string, Task<string?>> ChooseExport { get; set; } = _ => Task.FromResult<string?>(null);
    public Func<Task<string?>> ChooseImport { get; set; } = () => Task.FromResult<string?>(null);
    public Func<Task<string?>> ChooseFolder { get; set; } = () => Task.FromResult<string?>(null);
    /// <summary>Picks a folder of code written outside MCPSoftMaker, to import it.</summary>
    public Func<Task<string?>> ChooseImportFolder { get; set; } = () => Task.FromResult<string?>(null);
    /// <summary>Shows the compatibility report of an external project and asks how to import it.</summary>
    public Func<ImportInspection, string, Task<ImportOptions?>> ConfirmImport { get; set; } = (_, _) => Task.FromResult<ImportOptions?>(null);
}

public sealed partial class MainViewModel : ObservableObject
{
    private const string AllGroups = "ALL GROUPS";
    private readonly MetadataStore _store;
    private readonly DesignService _design;
    private readonly ProjectService _projects;
    private readonly PackageService _packages;
    private readonly ImportService _imports;
    private readonly AppService _apps;
    private readonly LicenseService _license;
    private readonly IReadOnlyList<EditorInfo> _editors;
    private long _version;
    private bool _refreshing;

    public MainViewModel(MetadataStore store, IReadOnlyList<EditorInfo>? editors = null, LicenseService? license = null)
    {
        _store = store;
        _design = new DesignService(store);
        _projects = new ProjectService(_design);
        _packages = new PackageService(_design, _projects);
        _imports = new ImportService(_projects);
        _apps = new AppService(_design);
        _license = license ?? new LicenseService();
        _editors = editors ?? EditorService.Detect();
        _version = store.ExternalVersion;
        Translator.Current.Load(store);
        Refresh(null);
        NewProject();
    }

    /// <summary>The questions asked to the user. Set by the window.</summary>
    public Dialogs Dialogs { get; } = new();

    /// <summary>True while this copy is the free demo, so the badge and the ACTIVATE button show.</summary>
    public bool IsDemo => _license.IsDemo;

    /// <summary>Turns the demo into the full version with a license key bought on the store.</summary>
    [RelayCommand]
    private async Task ActivateLicense()
    {
        var key = await Dialogs.AskText("Enter your license key. You can buy one on the MCPSoftMaker store.", "");
        if (key is null) return;
        if (_license.Activate(key))
        {
            OnPropertyChanged(nameof(IsDemo));
            await Dialogs.Confirm("Thank you. MCPSoftMaker is now the full version.");
        }
        else
        {
            await Dialogs.Confirm("That license key is not valid. You can buy one on the MCPSoftMaker store.");
        }
    }

    public IReadOnlyList<InterfaceLanguage> Languages => Translator.Languages;

    /// <summary>The language of the interface, kept for the next time.</summary>
    public InterfaceLanguage Language
    {
        get => Translator.Current.Language;
        set
        {
            if (value is null || value == Language) return;
            Translator.Current.Use(value.Code);
            Translator.Current.Save(_store);
            (Page as IPage)?.Rewrite();
            OnPropertyChanged();
        }
    }

    public ObservableCollection<ProjectEntry> Projects { get; } = [];
    public ObservableCollection<string> Groups { get; } = [];
    [ObservableProperty] public partial string SelectedGroup { get; set; } = AllGroups;
    [ObservableProperty] public partial ProjectEntry? SelectedProject { get; set; }
    [ObservableProperty] public partial object? Page { get; set; }

    partial void OnSelectedProjectChanged(ProjectEntry? value)
    {
        if (_refreshing || value is null) return;
        if (!CanLeave())
        {
            Refresh((Page as WorkspaceViewModel)?.Project.Id);
            return;
        }
        Page = new WorkspaceViewModel(value.Project, value.Number, _design, _projects, _editors, question => Dialogs.Confirm(question), () => Refresh(value.Project.Id), _apps, _license);
    }

    partial void OnSelectedGroupChanged(string value)
    {
        if (!_refreshing && value is not null) Refresh(SelectedProject?.Project.Id);
    }

    /// <summary>The work in progress keeps its page: its output must stay visible.</summary>
    private bool CanLeave()
    {
        if (Page is not IPage { IsBusy: true } busy) return true;
        busy.RefuseToLeave();
        return false;
    }

    /// <summary>Where the last project was created.</summary>
    private string ParentFolder() => _store.Projects().MaxBy(p => p.CreatedAt) is { } last
        ? Path.GetDirectoryName(last.Folder)!
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos");

    [RelayCommand]
    private void NewProject()
    {
        if (!CanLeave()) return;
        SelectedProject = null;
        Page = new NewProjectViewModel(_projects, ParentFolder(), _editors, (project, warnings) =>
        {
            Open(project, warnings.Count > 0 ? "Project created. " + string.Join("  ", warnings) : null);
            return Task.CompletedTask;
        });
    }

    [RelayCommand]
    private void ShowProjects() => Show(() => new ProjectsViewModel(_design, _packages, _imports, _apps, _license, Dialogs, ParentFolder, id => Refresh(id), p => Open(p)));

    [RelayCommand]
    private void ShowExamples() => Show(() => new ExamplesViewModel(_packages, ParentFolder(), Dialogs, (project, status) => Open(project, status)));

    [RelayCommand]
    private void ShowApplications() => Show(() => new ApplicationsViewModel(_store, _apps, Dialogs, (project, stage) => Open(project, null, stage)));

    private void Show(Func<object> page)
    {
        if (!CanLeave()) return;
        SelectedProject = null;
        Page = page();
    }

    private void Open(SoftProject project, string? status = null, Stage? stage = null)
    {
        SelectedGroup = AllGroups;
        Refresh(null);
        Page = null;
        SelectedProject = Projects.FirstOrDefault(p => p.Project.Id == project.Id);
        if (Page is not WorkspaceViewModel workspace)
        {
            NewProject();
            return;
        }
        if (status is not null) workspace.Status = status;
        if (stage.HasValue) workspace.Stage = stage.Value;
    }

    /// <summary>The window is closing. The applications that have their own window stay open.</summary>
    public void Close()
    {
        (Page as IPage)?.StopWork();
        _apps.StopServers();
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
        else
        {
            (Page as ProjectsViewModel)?.Load();
            (Page as ApplicationsViewModel)?.Load();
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
