using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.ViewModels;

public sealed record ProjectRow(SoftProject Project, int Screens, int Functions, SoftApp? App, bool Exists)
{
    public string Framework => Catalog.Framework(Project.Framework).Name;
    public string Content => $"{Count(Screens, "screen")}, {Count(Functions, "function")}";
    public string Created => Project.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd");
    public string State => !Exists ? "FOLDER MISSING" : App is not null ? $"FINALIZED {App.Version}" : Project.Locked ? "LOCKED" : "IN PROGRESS";

    internal static string Count(long number, string name) => $"{number} {name}{(number == 1 ? "" : "s")}";
}

/// <summary>The PROJECTS page: every project of the database, to open, copy, rename, export, import or remove.</summary>
public sealed partial class ProjectsViewModel(
    DesignService design, PackageService packages, ImportService imports, AppService apps, LicenseService license, Dialogs dialogs, Func<string> parentFolder,
    Action<long?> changed, Action<SoftProject> open) : WorkPage
{
    private readonly MetadataStore _store = design.Store;
    private bool _loaded;

    public ObservableCollection<ProjectRow> Rows
    {
        get
        {
            if (!_loaded) Load();
            return field;
        }
    } = [];

    [ObservableProperty] public partial string Search { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    public partial ProjectRow? Selected { get; set; }
    public bool HasSelection => Selected is not null;

    partial void OnSearchChanged(string value) => Load();

    public void Load()
    {
        _loaded = true;
        var selected = Selected?.Project.Id;
        var finished = _store.Apps().ToDictionary(a => a.ProjectId);
        var rows = _store.Projects().Select(p => new ProjectRow(p, _store.Screens(p.Id).Count, _store.Functions(p.Id).Count, finished.GetValueOrDefault(p.Id), Directory.Exists(p.Folder)))
            .Where(r => new[] { r.Project.Name, r.Project.GroupName, r.Framework, r.Project.Description, r.State }.Any(t => t.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)))
            .ToArray();
        // The list is drawn again only when something has changed.
        if (!rows.Select(Text).SequenceEqual(Rows.Select(Text)))
        {
            Rows.Clear();
            foreach (var row in rows) Rows.Add(row);
        }
        Selected = Rows.FirstOrDefault(r => r.Project.Id == selected);

        static string Text(ProjectRow r) => $"{r.Project.Id}|{r.Project.Name}|{r.Project.GroupName}|{r.Project.Folder}|{r.Content}|{r.State}";
    }

    private void Refresh()
    {
        changed(null);
        Load();
    }

    [RelayCommand]
    private void Open()
    {
        if (Selected is { } row && IsIdle) open(row.Project);
    }

    [RelayCommand]
    private async Task RenameAsync()
    {
        if (Selected is not { } row || IsBusy) return;
        if (await dialogs.AskText($"New name of {row.Project.Name}. Its folder and the names in its source code do not change.", row.Project.Name) is not { } name) return;
        Try(() =>
        {
            packages.Rename(row.Project, name);
            Refresh();
            Status = $"The project is now named {name.Trim()}.";
        });
    }

    [RelayCommand]
    private async Task DuplicateAsync()
    {
        if (Selected is not { } row || IsBusy) return;
        if (await dialogs.AskText($"Name of the copy of {row.Project.Name}. It gets its own folder, beside the original.", packages.ProposeCopyName(row.Project)) is not { } name) return;
        await WorkAsync((progress, token) => packages.DuplicateAsync(row.Project, name, progress, token), created =>
        {
            Refresh();
            Selected = Rows.FirstOrDefault(r => r.Project.Id == created.Project.Id);
            Status = Told($"{created.Project.Name} was created in {created.Project.Folder}.", created.Warnings);
        });
    }

    [RelayCommand]
    private Task ExportAsync() => ExportAsync(true);

    [RelayCommand]
    private Task ExportDesignAsync() => ExportAsync(false);

    private async Task ExportAsync(bool withFiles)
    {
        if (Selected is not { } row || IsBusy) return;
        if (license.IsDemo)
        {
            Status = "This is the demo. Enter your license key to export your project.";
            return;
        }
        if (await dialogs.ChooseExport(row.Project.Name + (withFiles ? "" : "-design")) is not { } path) return;
        Status = "Exporting...";
        await WorkAsync((_, token) => packages.ExportAsync(row.Project, path, withFiles, token), exported =>
            Status = $"{(withFiles ? $"The design and {ProjectRow.Count(exported.Files, "file")}" : "The design")} of {row.Project.Name} are in {exported.Path}." +
                     (exported.LeftOut.Count > 0 ? $"  Left out, because they can hold secrets: {string.Join(", ", exported.LeftOut)}." : ""));
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        if (IsBusy || await dialogs.ChooseImport() is not { } path) return;
        ExampleInfo? package = null;
        Try(() => package = PackageService.Inspect(path));
        if (package is null || await dialogs.AskText($"Name of the imported project. It will be written in {parentFolder()}.", package.Name) is not { } name) return;
        await WorkAsync((progress, token) => packages.ImportAsync(path, parentFolder(), name, "", progress, token), created =>
        {
            Refresh();
            Selected = Rows.FirstOrDefault(r => r.Project.Id == created.Project.Id);
            Status = Told($"{created.Project.Name} was imported in {created.Project.Folder}. Run it only if you trust its author.", created.Warnings);
        });
    }

    [RelayCommand]
    private async Task ImportExternalAsync()
    {
        if (IsBusy || await dialogs.ChooseImportFolder() is not { } folder) return;
        ImportInspection? inspection = null;
        Try(() => inspection = ImportService.Inspect(folder));
        if (inspection is null) return;
        if (await dialogs.ConfirmImport(inspection, parentFolder()) is not { } options) return;
        await WorkAsync((progress, token) => imports.ImportAsync(options, progress, token), created =>
        {
            Refresh();
            Selected = Rows.FirstOrDefault(r => r.Project.Id == created.Project.Id);
            Status = Told($"{created.Project.Name} was imported in {created.Project.Folder}. Run it only if you trust its author.", created.Warnings);
        });
    }

    [RelayCommand]
    private async Task RemoveAsync()
    {
        if (Selected is not { Project: var project, App: var app } || IsBusy) return;
        if (!await dialogs.Confirm($"Remove {project.Name} from the database? Its screens, links, functions and requests are deleted" +
                                   (app is null ? "" : ", and so is its finalized application with the data saved in its own folder") +
                                   $". The files in {project.Folder} and on GitHub are kept. To be able to bring the design back, EXPORT it first."))
        {
            return;
        }
        Try(() =>
        {
            apps.Remove(project);
            _store.Delete(project);
            Refresh();
            Status = $"{project.Name} was removed. Its files are still in {project.Folder}.";
        });
    }

    internal static string Told(string text, IReadOnlyList<string> warnings) => string.Join("  ", warnings.Prepend(text));
}
