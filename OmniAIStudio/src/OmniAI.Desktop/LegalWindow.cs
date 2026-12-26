using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace OmniAI.Desktop;

/// <summary>
/// Affichée une seule fois, au-dessus de la fenêtre principale, lorsque l'avis légal
/// courant n'a pas été accepté. Refuser ferme le programme.
/// </summary>
public sealed class LegalWindow : Window
{
    private static readonly string[] Paragraphs =
    {
        "OmniAI Studio est fourni « en l'état », sans aucune garantie.",
        "Dans toute la mesure permise par la loi, l'auteur décline toute responsabilité pour tout dommage, perte de données, perte de profit ou préjudice résultant de l'utilisation de ce logiciel, des modèles qu'il exécute ou des résultats qu'il produit.",
        "Vous devez accepter ces mentions pour utiliser OmniAI Studio. Si vous n'êtes pas d'accord, refusez et le programme se fermera.",
    };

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
            Content = "J'ACCEPTE",
            MinWidth = 160,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Background = new SolidColorBrush(Color.Parse("#1F6FEB")),
            Foreground = Brushes.White,
            IsDefault = true,
        };
        var decline = new Button
        {
            Content = "REFUSER ET QUITTER",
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
                    Text = "Avant d'utiliser OmniAI Studio",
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
