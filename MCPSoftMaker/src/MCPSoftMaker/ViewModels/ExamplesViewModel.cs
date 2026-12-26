using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;

namespace MCPSoftMaker.ViewModels;

/// <summary>The EXAMPLES page: ready projects to import, then to change.</summary>
public sealed partial class ExamplesViewModel : WorkPage
{
    private const string All = "All examples", Working = "Working programs";
    private readonly PackageService _packages;
    private readonly Dialogs _dialogs;
    private readonly Action<SoftProject, string?> _open;
    private readonly IReadOnlyList<ExampleInfo> _examples;

    public ExamplesViewModel(PackageService packages, string parentFolder, Dialogs dialogs, Action<SoftProject, string?> open, string? folder = null)
    {
        (_packages, _dialogs, _open) = (packages, dialogs, open);
        ParentFolder = parentFolder;
        _examples = PackageService.Examples(folder);
        Categories = [All, Working, .. _examples.Select(e => e.Document.Category).Distinct()];
        Category = All;
        if (_examples.Count == 0) Status = $"No example was found in {folder ?? PackageService.ExamplesFolder}.";
        Load();
    }

    public IReadOnlyList<string> Categories { get; }
    public ObservableCollection<ExampleInfo> Items { get; } = [];
    [ObservableProperty] public partial string Category { get; set; }
    [ObservableProperty] public partial string Search { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    [NotifyPropertyChangedFor(nameof(Content))]
    [NotifyPropertyChangedFor(nameof(SelectedDescription))]
    [NotifyPropertyChangedFor(nameof(SelectedGuide))]
    public partial ExampleInfo? Selected { get; set; }
    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string ParentFolder { get; set; }

    public bool HasSelection => Selected is not null;
    /// <summary>The description of the chosen example, in the language of the interface.</summary>
    public string SelectedDescription => Selected?.Document.Description is { Length: > 0 } d ? Translator.T(d) : "";
    /// <summary>What to do with the chosen example, in the language of the interface.</summary>
    public string SelectedGuide => Selected?.Document.Guide is { Length: > 0 } g ? Translator.T(g) : "";
    /// <summary>What the project will hold.</summary>
    public string Content => Selected?.Document is not { } d ? "" : string.Join(Environment.NewLine, new[]
    {
        Translator.T("{0} in {1}", Translator.T(Catalog.Describe(d.Type)), Catalog.Language(d.Language).Name),
        List(d.Type == ProjectType.WebApi ? "Resources" : d.Type == ProjectType.WebServer ? "Pages" : "Screens", d.Screens.Select(s => $"{s.Name} ({s.Controls.Count})")),
        List("Functions", d.Functions.Select(f => f.Name)), List("Data", d.Data.Select(s => $"{s.Name} ({Translator.T(s.Kind)})")),
        List("Agents", d.Agents.Select(a => a.Name)), List("Models", d.Models.Select(m => m.Name)), d.Tools.Length > 0 ? $"{Translator.T("Components")}: {d.Tools}" : ""
    }.Where(t => t.Length > 0));

    private static string List(string title, IEnumerable<string> names) => string.Join(", ", names) is { Length: > 0 } text ? $"{Translator.T(title)}: {text}" : "";

    public override void Rewrite()
    {
        OnPropertyChanged(nameof(Content));
        OnPropertyChanged(nameof(SelectedDescription));
        OnPropertyChanged(nameof(SelectedGuide));
    }

    partial void OnCategoryChanged(string value) => Load();
    partial void OnSearchChanged(string value) => Load();
    partial void OnSelectedChanged(ExampleInfo? value) => Name = value?.Name ?? "";

    private void Load()
    {
        var selected = Selected;
        Items.Clear();
        foreach (var example in _examples.Where(e => (Category is null or All || Category == Working && e.HasCode || e.Document.Category == Category)
                     && $"{e.Name} {e.Document.Description} {e.Framework} {e.Document.Category} {Catalog.Language(e.Document.Language).Name}".Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            Items.Add(example);
        }
        Selected = selected is not null && Items.Contains(selected) ? selected : Items.FirstOrDefault();
    }

    [RelayCommand]
    private async Task BrowseAsync()
    {
        if (await _dialogs.ChooseFolder() is { } folder) ParentFolder = folder;
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        if (Selected is not { } example) return;
        await WorkAsync((progress, token) => _packages.ImportAsync(example.Folder, ParentFolder, Name, "EXAMPLES", progress, token), created =>
            _open(created.Project, ProjectsViewModel.Told(example.HasCode
                ? "The example is ready: open RUN to start it."
                : "The design is ready. Change it, then open CLAUDE CODE and click WHOLE DESIGN to have the program written.", created.Warnings)));
    }
}
