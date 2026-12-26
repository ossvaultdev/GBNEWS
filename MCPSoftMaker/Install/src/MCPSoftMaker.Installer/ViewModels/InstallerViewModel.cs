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

public enum WizardPage { Welcome, Legal, Options, Working, Finished }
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

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    public partial bool AcceptedLegal { get; set; }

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
    public string LegalHeading => Strings["Legal notice"];
    public string LegalTitle => Strings["Before you use MCPSoftMaker"];
    public string LegalPara1 => Strings["MCPSoftMaker is provided \"as is\", without warranty of any kind."];
    public string LegalPara2 => Strings["To the fullest extent permitted by law, the author declines all responsibility for any damage, data loss or lost profit arising from the use of this software or the code it produces."];
    public string LegalPara3 => Strings["MCPSoftMaker is proprietary software. The code you generate with it belongs to you and is your responsibility."];
    public string LegalAcceptText => Strings["I have read and accept the notice above."];
    public bool RightToLeft => Strings.RightToLeft;

    public bool ShowOptions => Mode != InstallMode.Uninstall;
    public string ActionText => Mode switch { InstallMode.Install => InstallText, InstallMode.Repair => RepairText, _ => UninstallText };

    /// <summary>The Back/proceed buttons show on the legal and options pages.</summary>
    public bool ShowProceed => Page is WizardPage.Legal or WizardPage.Options;
    public string ProceedText => Page == WizardPage.Legal ? NextText : ActionText;

    public string Result => Failed ? "" : Mode switch
    {
        InstallMode.Install => Strings["MCPSoftMaker is installed."],
        InstallMode.Repair => Strings["MCPSoftMaker was repaired."],
        _ => Strings["MCPSoftMaker was removed."]
    };

    public bool OnWelcome => Page == WizardPage.Welcome;
    public bool OnLegal => Page == WizardPage.Legal;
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
            nameof(LegalHeading), nameof(LegalTitle), nameof(LegalPara1), nameof(LegalPara2), nameof(LegalPara3), nameof(LegalAcceptText),
            nameof(ShowOptions), nameof(ActionText), nameof(ShowProceed), nameof(ProceedText), nameof(Result), nameof(SelectedLanguage)
        })
        {
            OnPropertyChanged(name);
        }
    }

    partial void OnPageChanged(WizardPage value)
    {
        foreach (var name in new[] { nameof(OnWelcome), nameof(OnLegal), nameof(OnOptions), nameof(OnWorking), nameof(OnFinished), nameof(CanGoBack), nameof(ShowProceed), nameof(ProceedText) }) OnPropertyChanged(name);
        NextCommand.NotifyCanExecuteChanged();
        BackCommand.NotifyCanExecuteChanged();
    }

    // Installing requires accepting the legal notice first; repairing and uninstalling do not.
    [RelayCommand]
    private void ChooseInstall() { Mode = InstallMode.Install; Page = WizardPage.Legal; }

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
        Page = Page switch
        {
            WizardPage.Legal => WizardPage.Welcome,
            WizardPage.Options => Mode == InstallMode.Install ? WizardPage.Legal : WizardPage.Welcome,
            _ => Page
        };
    }

    public bool CanGoBack => Page is WizardPage.Legal or WizardPage.Options;

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private Task Next()
    {
        if (Page == WizardPage.Legal)
        {
            Page = WizardPage.Options;
            return Task.CompletedTask;
        }
        return RunAsync();
    }

    public bool CanGoNext => Page != WizardPage.Legal || AcceptedLegal;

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
