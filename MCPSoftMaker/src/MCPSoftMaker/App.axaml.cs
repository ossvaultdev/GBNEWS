using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MCPSoftMaker.Core;
using MCPSoftMaker.ViewModels;
using MCPSoftMaker.Views;

namespace MCPSoftMaker;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var store = new MetadataStore();
            var license = new LicenseService();
            var main = new MainWindow { DataContext = new MainViewModel(store, license: license) };
            desktop.MainWindow = main;
            desktop.Exit += (_, _) => store.Dispose();

            // On first run (or after the notice changes), the legal notice must be
            // accepted before anything else. Declining closes the program.
            if (!license.LegalAccepted)
            {
                main.Opened += async (_, _) =>
                {
                    var accepted = await new LegalWindow().ShowDialog<bool>(main);
                    if (accepted) license.AcceptLegal();
                    else main.Close();
                };
            }
        }
        base.OnFrameworkInitializationCompleted();
    }
}
