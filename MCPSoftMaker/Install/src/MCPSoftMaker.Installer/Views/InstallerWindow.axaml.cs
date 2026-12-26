using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MCPSoftMaker.Installer.Views;

public partial class InstallerWindow : Window
{
    public InstallerWindow() => InitializeComponent();

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
