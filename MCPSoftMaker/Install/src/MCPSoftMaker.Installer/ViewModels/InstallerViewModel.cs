using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Installer.Core;

namespace MCPSoftMaker.Installer.ViewModels;

public enum WizardPage { Welcome, Options, Working, Finished }
public enum InstallMode { Install, Repair, Uninstall }

public sealed partial class InstallerViewModel : ObservableObject
{
    public InstallerViewModel()
    {
        Strings.PropertyChanged += (_, _) => RaiseTexts();
        // The last operation decides the heading shown on the final page.
        _mode = InstallPaths.IsInstalled ? InstallMode.Repair : InstallMode.Install;
    }

    public Strings Strings { get; } = new();

    public IReadOnlyList<Language> Languages => Core.Strings.Languages;

    public Language SelectedLanguage
    {
        get => Strings.Current;
        set { Strings.Current = value; OnPropertyChanged(); }
    }

    [ObservableProperty] public partial WizardPage Page { get; set; } = WizardPage.Welcome;

    private InstallMode _mode;
    public InstallMode Mode
    {
        get => _mode;
        set { if (SetProperty(ref _mode, value)) RaiseTexts(); }
    }

    public bool IsInstalled => InstallPaths.IsInstalled;
    public string TargetFolder => InstallPaths.TargetFolder;

    [ObservableProperty] public partial bool DesktopShortcut { get; set; } = true;
    [ObservableProperty] public partial bool AddClaudeCode { get; set; } = true;
    [ObservableProperty] public partial bool AddClaudeDesktop { get; set; }
    [ObservableProperty] public partial bool AddVisualStudioCode { get; set; } = true;
    [ObservableProperty] public partial bool AddVisualStudio { get; set; }

    [ObservableProperty] public partial string LogLine { get; set; } = "";
    [ObservableProperty] public partial bool Failed { get; set; }
    public ObservableCollection<string> Log { get; } = [];

    // ---- Texts, re-read when the language or the mode changes.
    public string Title => Strings["MCPSoftMaker Setup"];
    public string Tagline => Strings["Design programs and have Claude Code write them."];
    public string ModeQuestion => Strings["What would you like to do?"];
    public string InstallText => Strings["Install"];
    public string RepairText => Strings["Repair"];
    public string UninstallText => Strings["Uninstall"];
    public string InstallDesc => Strings["Install MCPSoftMaker on this computer."];
    public string RepairDesc => Strings["Reinstall the files over the current installation."];
    public string UninstallDesc => Strings["Remove MCPSoftMaker and its shortcuts from this computer."];
    public string LocationLabel => Strings["Install location"];
    public string DesktopShortcutText => Strings["Create a desktop shortcut"];
    public string IntegrationsHeading => Strings["Add the MCPSoftMaker tools to:"];
    public string ClaudeCodeText => Strings["Claude Code"];
    public string ClaudeDesktopText => Strings["Claude Desktop"];
    public string VisualStudioCodeText => Strings["Visual Studio Code"];
    public string VisualStudioText => Strings["Visual Studio"];
    public string BackText => Strings["Back"];
    public string NextText => Strings["Next"];
    public string CancelText => Strings["Cancel"];
    public string CloseText => Strings["Close"];
    public string WelcomeText => Strings["Welcome"];
    public bool RightToLeft => Strings.RightToLeft;

    public bool ShowOptions => Mode != InstallMode.Uninstall;
    public string ActionText => Mode switch { InstallMode.Install => InstallText, InstallMode.Repair => RepairText, _ => UninstallText };

    public string Result => Failed ? "" : Mode switch
    {
        InstallMode.Install => Strings["MCPSoftMaker is installed."],
        InstallMode.Repair => Strings["MCPSoftMaker was repaired."],
        _ => Strings["MCPSoftMaker was removed."]
    };

    public bool OnWelcome => Page == WizardPage.Welcome;
    public bool OnOptions => Page == WizardPage.Options;
    public bool OnWorking => Page == WizardPage.Working;
    public bool OnFinished => Page == WizardPage.Finished;

    private void RaiseTexts()
    {
        foreach (var name in new[]
        {
            nameof(Title), nameof(Tagline), nameof(ModeQuestion), nameof(InstallText), nameof(RepairText), nameof(UninstallText),
            nameof(InstallDesc), nameof(RepairDesc), nameof(UninstallDesc), nameof(LocationLabel), nameof(DesktopShortcutText),
            nameof(IntegrationsHeading), nameof(ClaudeCodeText), nameof(ClaudeDesktopText), nameof(VisualStudioCodeText), nameof(VisualStudioText),
            nameof(BackText), nameof(NextText), nameof(CancelText), nameof(CloseText), nameof(WelcomeText), nameof(RightToLeft),
            nameof(ShowOptions), nameof(ActionText), nameof(Result), nameof(SelectedLanguage)
        })
        {
            OnPropertyChanged(name);
        }
    }

    partial void OnPageChanged(WizardPage value)
    {
        foreach (var name in new[] { nameof(OnWelcome), nameof(OnOptions), nameof(OnWorking), nameof(OnFinished) }) OnPropertyChanged(name);
        NextCommand.NotifyCanExecuteChanged();
        BackCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void ChooseInstall() { Mode = InstallMode.Install; GoOptionsOrRun(); }

    [RelayCommand]
    private void ChooseRepair() { Mode = InstallMode.Repair; GoOptionsOrRun(); }

    [RelayCommand]
    private void ChooseUninstall() { Mode = InstallMode.Uninstall; GoOptionsOrRun(); }

    private void GoOptionsOrRun()
    {
        if (ShowOptions) Page = WizardPage.Options;
        else _ = RunAsync();
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back()
    {
        if (Page == WizardPage.Options) Page = WizardPage.Welcome;
    }

    public bool CanGoBack => Page == WizardPage.Options;

    [RelayCommand]
    private Task Next() => RunAsync();

    private IReadOnlyList<Integrations.Target> ChosenIntegrations()
    {
        var list = new List<Integrations.Target>();
        if (AddClaudeCode) list.Add(Integrations.Target.ClaudeCode);
        if (AddClaudeDesktop) list.Add(Integrations.Target.ClaudeDesktop);
        if (AddVisualStudioCode) list.Add(Integrations.Target.VisualStudioCode);
        if (AddVisualStudio) list.Add(Integrations.Target.VisualStudio);
        return list;
    }

    private async Task RunAsync()
    {
        Failed = false;
        Log.Clear();
        Page = WizardPage.Working;
        void Report(string line) => Dispatcher.UIThread.Post(() => { LogLine = line; Log.Add(line); });
        try
        {
            var choices = new InstallChoices(DesktopShortcut, ChosenIntegrations());
            switch (Mode)
            {
                case InstallMode.Install: await InstallerEngine.InstallAsync(choices, Report); break;
                case InstallMode.Repair: await InstallerEngine.RepairAsync(choices, Report); break;
                default: await InstallerEngine.UninstallAsync(Report); break;
            }
        }
        catch (Exception exception)
        {
            Failed = true;
            LogLine = $"{Strings["Something went wrong:"]} {Strings[exception.Message]}";
            Log.Add(LogLine);
        }
        OnPropertyChanged(nameof(Result));
        Page = WizardPage.Finished;
    }
}
