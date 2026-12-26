using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MCPSoftMaker.Installer.ViewModels;
using MCPSoftMaker.Installer.Views;

namespace MCPSoftMaker.Installer;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new InstallerWindow { DataContext = new InstallerViewModel() };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
