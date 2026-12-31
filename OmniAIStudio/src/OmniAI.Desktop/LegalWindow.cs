using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop;

/// <summary>
/// Affichée une seule fois, au-dessus de la fenêtre principale, lorsque l'avis légal
/// courant n'a pas été accepté. Refuser ferme le programme.
/// </summary>
public sealed class LegalWindow : Window
{
    private static string[] Paragraphs =>
    [
        UiText.T("OmniAI Studio is provided “as is”, without any warranty."),
        UiText.T("To the fullest extent permitted by law, the author accepts no liability for any damage, loss of data, loss of profit or harm resulting from the use of this software, of the models that it runs or of the results that it produces."),
        UiText.T("You must accept this notice to use OmniAI Studio. If you do not agree, decline and the program will close."),
    ];

    public LegalWindow()
    {
        Title = "OmniAI Studio";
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
            MinWidth = 160,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Background = new SolidColorBrush(Color.Parse("#124A82")),
            Foreground = Brushes.White,
            IsDefault = true,
        };
        var decline = new Button
        {
            Content = UiText.T("DECLINE AND QUIT"),
            MinWidth = 160,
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
                    Text = UiText.T("Before you use OmniAI Studio"),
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
