using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;
using MCPSoftMaker.Languages;

namespace MCPSoftMaker.ViewModels;

public sealed record Choice<T>(T Value, string Text)
{
    public override string ToString() => Text;
}

public sealed partial class ToolChoice(ToolInfo tool) : ObservableObject
{
    public ToolInfo Tool { get; } = tool;
    [ObservableProperty] public partial bool IsChosen { get; set; }
}

public sealed partial class DomainChoice(Domain domain) : ObservableObject
{
    public Domain Domain { get; } = domain;
    public string Text => $"{Domain.Name}: {char.ToLowerInvariant(Domain.Description[0])}{Domain.Description[1..]}";
    [ObservableProperty] public partial bool IsChosen { get; set; }
}

/// <summary>The first page: everything needed to create a professional project.</summary>
public sealed partial class NewProjectViewModel : ObservableObject, IPage
{
    private static readonly EditorInfo NoEditor = new("", "None", "", null);
    private readonly ProjectService _projects;
    private readonly Func<SoftProject, IReadOnlyList<string>, Task> _created;
    private CancellationTokenSource? _cancellation;

    public NewProjectViewModel(
        ProjectService projects, string parentFolder, IReadOnlyList<EditorInfo> editors,
        Func<SoftProject, IReadOnlyList<string>, Task> created)
    {
        _projects = projects;
        _created = created;
        Editors = [.. editors, NoEditor];
        ParentFolder = parentFolder;
        SelectedEditor = Editors[0];
        SelectedLanguage = Languages[0];
        SelectedType = Types[0];
    }

    public IReadOnlyList<LanguageInfo> Languages => Catalog.Languages;
    public IReadOnlyList<Choice<ProjectType>> Types { get; } =
        Enum.GetValues<ProjectType>().Select(t => new Choice<ProjectType>(t, Catalog.Describe(t))).ToArray();
    public IReadOnlyList<string> Licenses => Catalog.Licenses;
    public IReadOnlyList<string> Storages { get; } = ["None", .. Catalog.StorageKinds];
    public IReadOnlyList<EditorInfo> Editors { get; }
    public ObservableCollection<FrameworkInfo> Frameworks { get; } = [];
    public ObservableCollection<Choice<NavigationMode>> Navigations { get; } = [];
    public ObservableCollection<ToolChoice> Tools { get; } = [];
    /// <summary>Ready-made screens. The financial ones have their own option, because they bring a library.</summary>
    public IReadOnlyList<DomainChoice> Domains { get; } = DomainService.Domains.Where(d => d.Name != DomainService.Finance).Select(d => new DomainChoice(d)).ToArray();
    public ClaudeToolsViewModel ClaudeTools { get; } = new();
    public AgentsViewModel Agents { get; } = new();

    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string Description { get; set; } = "";
    [ObservableProperty] public partial string Group { get; set; } = "GROUP 01";
    [ObservableProperty] public partial string ParentFolder { get; set; }
    [ObservableProperty] public partial string RemoteUrl { get; set; } = "";
    [ObservableProperty] public partial bool AutoSync { get; set; } = true;
    [ObservableProperty] public partial string Author { get; set; } = "";
    [ObservableProperty] public partial string License { get; set; } = "MIT";
    [ObservableProperty] public partial string Storage { get; set; } = "None";
    [ObservableProperty] public partial bool Tests { get; set; } = true;
    [ObservableProperty] public partial bool ContinuousIntegration { get; set; } = true;
    [ObservableProperty] public partial bool Docker { get; set; }
    [ObservableProperty] public partial bool ApiServer { get; set; }
    [ObservableProperty] public partial bool Finance { get; set; }
    [ObservableProperty] public partial bool SecurityLibrary { get; set; }
    [ObservableProperty] public partial bool Obfuscate { get; set; }
    [ObservableProperty] public partial bool AntiTamper { get; set; }
    [ObservableProperty] public partial bool InstallExtensions { get; set; } = true;
    [ObservableProperty] public partial bool FreeOnly { get; set; } = true;
    [ObservableProperty] public partial LanguageInfo? SelectedLanguage { get; set; }
    [ObservableProperty] public partial Choice<ProjectType>? SelectedType { get; set; }
    [ObservableProperty] public partial FrameworkInfo? SelectedFramework { get; set; }
    [ObservableProperty] public partial Choice<NavigationMode>? SelectedNavigation { get; set; }
    [ObservableProperty] public partial EditorInfo SelectedEditor { get; set; }
    [ObservableProperty] public partial string Log { get; set; } = "";
    [ObservableProperty] public partial string Error { get; set; } = "";
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    public partial bool IsBusy { get; set; }

    public bool IsServer => SelectedType is { } type && Catalog.IsServer(type.Value);
    /// <summary>The security library and obfuscation are written for C# programs.</summary>
    public bool IsCSharp => SelectedLanguage?.Id == "csharp";
    private string SecurityValue => string.Join(',', new[]
    {
        SecurityLibrary || Obfuscate || AntiTamper ? "library" : "", Obfuscate ? "obfuscate" : "", AntiTamper ? "antitamper" : ""
    }.Where(option => option.Length > 0));
    public string ExtensionList => SelectedEditor.CommandLine is null
        ? SelectedEditor.Id == "visualstudio"
            ? "Visual Studio proposes the missing components when it opens the project."
            : "This editor has no automatic extensions."
        : SelectedLanguage is null || SelectedFramework is null ? ""
        : "Extensions: " + string.Join(", ", EditorService.ExtensionsFor(
            new SoftProject { Language = SelectedLanguage.Id, Framework = SelectedFramework.Id }, Docker && IsServer, [Storage]));

    partial void OnSelectedLanguageChanged(LanguageInfo? value)
    {
        OnPropertyChanged(nameof(IsCSharp));
        RefreshChoices();
    }
    partial void OnSelectedTypeChanged(Choice<ProjectType>? value)
    {
        OnPropertyChanged(nameof(IsServer));
        RefreshChoices();
    }
    partial void OnFreeOnlyChanged(bool value) => RefreshTools();
    partial void OnSelectedFrameworkChanged(FrameworkInfo? value) => OnPropertyChanged(nameof(ExtensionList));
    partial void OnSelectedEditorChanged(EditorInfo value) => OnPropertyChanged(nameof(ExtensionList));
    partial void OnDockerChanged(bool value) => OnPropertyChanged(nameof(ExtensionList));
    partial void OnStorageChanged(string value) => OnPropertyChanged(nameof(ExtensionList));

    private void RefreshChoices()
    {
        if (SelectedLanguage is null || SelectedType is null) return;
        Frameworks.Clear();
        foreach (var framework in Catalog.FrameworksFor(SelectedLanguage.Id, SelectedType.Value)) Frameworks.Add(framework);
        SelectedFramework = Frameworks.FirstOrDefault();

        var previous = SelectedNavigation?.Value;
        Navigations.Clear();
        foreach (var mode in Catalog.NavigationFor(SelectedType.Value)) Navigations.Add(new(mode, Catalog.Describe(mode)));
        SelectedNavigation = Navigations.FirstOrDefault(n => n.Value == previous) ?? Navigations[0];
        RefreshTools();
    }

    private void RefreshTools()
    {
        if (SelectedLanguage is null || SelectedType is null) return;
        var chosen = Tools.Where(t => t.IsChosen).Select(t => t.Tool.Name).ToHashSet();
        Tools.Clear();
        foreach (var tool in Catalog.ToolsFor(SelectedLanguage.Id, SelectedType.Value).Where(t => !FreeOnly || !t.Paid))
        {
            Tools.Add(new ToolChoice(tool) { IsChosen = chosen.Contains(tool.Name) });
        }
    }

    [RelayCommand(CanExecute = nameof(CanCreate))]
    private async Task CreateAsync()
    {
        if (SelectedLanguage is null || SelectedType is null || SelectedFramework is null || SelectedNavigation is null) return;
        Error = "";
        Log = "";
        IsBusy = true;
        _cancellation = new CancellationTokenSource();
        try
        {
            var options = new NewProjectOptions
            {
                Name = Name, Description = Description, Group = Group, ParentFolder = ParentFolder, RemoteUrl = RemoteUrl,
                AutoSync = AutoSync, Type = SelectedType.Value, Navigation = SelectedNavigation.Value,
                Language = SelectedLanguage.Id, Framework = SelectedFramework.Id,
                Tools = Tools.Where(t => t.IsChosen).Select(t => $"{t.Tool.Name} ({t.Tool.License})").ToArray(),
                Storage = Storage == "None" ? "" : Storage, License = License, Author = Author, Tests = Tests,
                ContinuousIntegration = ContinuousIntegration, Docker = Docker && IsServer, ApiServer = ApiServer, Finance = Finance,
                Security = IsCSharp ? SecurityValue : "",
                Domains = Domains.Where(d => d.IsChosen).Select(d => d.Domain.Name).ToArray(),
                ClaudeTools = ClaudeTools.Chosen, Agents = Agents.Items.ToArray(),
                Editor = SelectedEditor == NoEditor ? null : SelectedEditor, InstallExtensions = InstallExtensions
            };
            var created = await _projects.CreateAsync(
                options, new Progress<string>(line => Log += Translator.T(line) + Environment.NewLine), _cancellation.Token);
            await _created(created.Project, created.Warnings);
        }
        catch (OperationCanceledException)
        {
            Error = "Creation stopped. Files already written were kept.";
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Error = Failures.Explain(exception);
        }
        finally
        {
            _cancellation.Dispose();
            _cancellation = null;
            IsBusy = false;
        }
    }

    private bool CanCreate() => !IsBusy;

    public void RefuseToLeave() => Error = "Wait until the project is created, or cancel, before opening another page.";

    public void StopWork() => _cancellation?.Cancel();

    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void Cancel() => _cancellation?.Cancel();
}
