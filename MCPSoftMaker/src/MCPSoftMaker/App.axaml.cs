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
            desktop.MainWindow = new MainWindow { DataContext = new MainViewModel(store) };
            desktop.Exit += (_, _) => store.Dispose();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
