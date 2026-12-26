using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MCPSoftMaker.Languages;

namespace MCPSoftMaker.Views;

/// <summary>
/// Shown once, before the main window, when the current legal notice has not
/// been accepted. The same notice appears in the installer and on the store
/// website. Declining closes the program.
/// </summary>
public sealed class LegalWindow : Window
{
    private static readonly string[] Paragraphs =
    {
        "MCPSoftMaker is provided \"as is\", without warranty of any kind.",
        "To the fullest extent permitted by law, the author declines all responsibility for any damage, data loss or lost profit arising from the use of this software or the code it produces.",
        "MCPSoftMaker is proprietary software. The code you generate with it belongs to you and is your responsibility.",
        "You must accept this notice to use MCPSoftMaker. If you do not agree, decline and the program will close.",
    };

    public LegalWindow()
    {
        Title = "MCPSoftMaker";
        Width = 560;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ShowInTaskbar = true;
        Background = new SolidColorBrush(Color.Parse("#F1F1F1"));
        if (Translator.Current.Language.Fonts is { Length: > 0 } fonts)
            FontFamily = new FontFamily($"fonts:Inter#Inter, {fonts}");

        var body = new StackPanel { Spacing = 12 };
        foreach (var paragraph in Paragraphs)
            body.Children.Add(new TextBlock { Text = Translator.T(paragraph), TextWrapping = TextWrapping.Wrap });

        var accept = new Button
        {
            Content = Translator.T("I ACCEPT"),
            Classes = { "primary" },
            MinWidth = 120,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            IsDefault = true,
        };
        var decline = new Button
        {
            Content = Translator.T("DECLINE AND QUIT"),
            MinWidth = 120,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            IsCancel = true,
        };
        accept.Click += (_, _) => Close(true);
        decline.Click += (_, _) => Close(false);

        Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(24),
            Spacing = 18,
            Children =
            {
                new TextBlock
                {
                    Text = Translator.T("Before you use MCPSoftMaker"),
                    FontSize = 18,
                    FontWeight = FontWeight.Bold,
                    Foreground = new SolidColorBrush(Color.Parse("#8C2525")),
                },
                body,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 10,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Children = { decline, accept },
                },
            },
        };
    }
}
