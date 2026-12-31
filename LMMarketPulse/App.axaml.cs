using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace LMMarketPulse;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            UiText.SetLanguage(UiText.ReadChoice());
            var mainWindow = new MainWindow
            {
                WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.CenterScreen
            };

            desktop.MainWindow = mainWindow;
            mainWindow.Show();

            // On the first use (or after the notice changes), the legal notice must be
            // accepted before anything else. Declining closes the program.
            if (!LegalGate.Accepted)
            {
                mainWindow.Opened += async (_, _) =>
                {
                    var accepted = await new LegalWindow().ShowDialog<bool>(mainWindow);
                    if (accepted) LegalGate.Accept();
                    else mainWindow.Close();
                };
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}