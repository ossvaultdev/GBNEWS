using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System;
using System.IO;

namespace LMMarketPulse;

public partial class App : Application
{
    public override void Initialize()
    {
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "App.Initialize start" + Environment.NewLine);
        AvaloniaXamlLoader.Load(this);
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "App.Initialize complete" + Environment.NewLine);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "Framework initialization complete start" + Environment.NewLine);
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "Creating MainWindow" + Environment.NewLine);
            var mainWindow = new MainWindow
            {
                WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.CenterScreen
            };
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow created" + Environment.NewLine);

            desktop.MainWindow = mainWindow;
            mainWindow.Show();
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "MainWindow shown" + Environment.NewLine);
        }

        base.OnFrameworkInitializationCompleted();
        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "LMMarketPulse-startup.log"), "Framework initialization complete end" + Environment.NewLine);
    }
}