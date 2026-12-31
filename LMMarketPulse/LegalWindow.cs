using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace LMMarketPulse;

/// <summary>
/// Shown once, over the main window, when the current legal notice has not been
/// accepted. Declining closes the program.
/// </summary>
public sealed class LegalWindow : Window
{
    private static string[] Paragraphs => new[]
    {
        UiText.T("LM Market Pulse is provided \"as is\", without warranty of any kind."),
        UiText.T("To the fullest extent permitted by law, the author declines all responsibility for any damage, data loss, lost profit or financial loss arising from the use of this software, its forecasts or the information it shows. Nothing here is financial advice."),
        UiText.T("You must accept this notice to use LM Market Pulse. If you do not agree, decline and the program will close."),
    };

    public LegalWindow()
    {
        Title = "LM Market Pulse";
        Width = 560;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Background = new SolidColorBrush(Color.Parse("#F1F1F1"));

        var body = new StackPanel { Spacing = 12 };
        foreach (var paragraph in Paragraphs)
            body.Children.Add(new TextBlock { Text = paragraph, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Black });

        var accept = new Button
        {
            Content = UiText.T("I ACCEPT"),
            MinWidth = 140,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Background = new SolidColorBrush(Color.Parse("#1F6FEB")),
            Foreground = Brushes.White,
            IsDefault = true,
        };
        var decline = new Button
        {
            Content = UiText.T("DECLINE AND QUIT"),
            MinWidth = 140,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            IsCancel = true,
        };
        accept.Click += (_, _) => Close(true);
        decline.Click += (_, _) => Close(false);

        Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 18,
            Children =
            {
                new TextBlock
                {
                    Text = UiText.T("Before you use LM Market Pulse"),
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
