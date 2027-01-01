using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LMMarketPulse.Forecasting;
using LMMarketPulse.MarketData;

namespace LMMarketPulse.Tests;

[Collection("Language")]
public sealed class WindowTests(UiThread ui)
{
    [Fact]
    public Task Language_ChangesTheOpenWindow() => ui.Run(() =>
    {
        var window = new MainWindow();
        var market = window.FindControl<ComboBox>("MarketSelector")!;
        market.SelectedIndex = market.Items.Cast<ComboBoxItem>().ToList().FindIndex(item => (string)item.Content! == "Precious metals");
        var instrument = window.FindControl<ComboBox>("InstrumentSelector")!;
        Assert.Equal("Gold (GC=F)", ((ComboBoxItem)instrument.SelectedItem!).Content);
        instrument.SelectedIndex = 1;

        UiText.SetLanguage(UiText.French);
        Assert.Equal("Métaux précieux", ((ComboBoxItem)market.SelectedItem!).Content);
        Assert.Equal("Argent (SI=F)", ((ComboBoxItem)instrument.SelectedItem!).Content);
        Assert.Equal("Prévision de séries", window.GetLogicalDescendants().OfType<TextBlock>().First(text => text.FontSize == 18).Text);

        window.Close();
    });

    /// <summary>The window is not shown: nothing is downloaded. Its content is laid out at the default size.</summary>
    [Fact]
    public Task DefaultWindow_ShowsEveryLabel_InBothLanguages() => ui.Run(() =>
    {
        string[] sections = ["PriceWorkspace", "NewsWorkspace", "CorporateWorkspace"];
        foreach (var language in new[] { UiText.French, UiText.English })
        {
            UiText.SetLanguage(language);
            var window = new MainWindow();
            Assert.Equal(1260, window.Width);
            Assert.InRange(window.Height, 427, 428); // Three quarters of the first height, 570.
            var root = (Control)window.Content!;
            window.Content = null;
            var host = new Window { Width = window.Width, Height = window.Height, FontSize = window.FontSize, Content = root };
            foreach (var style in window.Styles.ToArray())
            {
                window.Styles.Remove(style);
                host.Styles.Add(style);
            }

            host.Show();
            foreach (var name in sections)
            {
                foreach (var other in sections)
                {
                    window.FindControl<Control>(other)!.IsVisible = other == name;
                }

                host.UpdateLayout();
                var texts = window.FindControl<Control>(name)!.GetVisualDescendants().OfType<TextBlock>()
                    .Where(text => text.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(text.Text) && text.Bounds.Height > 0)
                    .ToArray();
                Assert.True(texts.Length > 15);
                Assert.Empty(texts
                    .Where(text => text.TextWrapping == Avalonia.Media.TextWrapping.NoWrap
                        && text.TextLayout.WidthIncludingTrailingWhitespace > text.Bounds.Width + 1)
                    .Select(text => $"{language} {name}: {text.Text}"));
                // Every text is dark enough on a light background, and light enough on a dark one.
                var (pale, _) = TextContrast.Look(host, $"{language} {name}");
                Assert.True(pale.Count == 0, string.Join('\n', pale));
            }

            host.Close();
            window.Close();
        }
    });

    [Fact]
    public Task Charts_ShareTheirPeriods_AndShowTheForecastZone() => ui.Run(() =>
    {
        var start = new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero);
        var bars = Enumerable.Range(0, 40)
            .Select(day => new MarketBar(start.AddDays(day), 100 + day, 102 + day, 99 + day, 101 + day, 1000 + day))
            .ToArray();
        CartesianChart price = new(), volume = new(), change = new();
        void Render(double[] impulse) => ForecastChartPresenter.Render(
            new ForecastChartData(
                bars.Select(bar => bar.Close!.Value).ToArray(), bars, [], [], impulse, [],
                bars.Select(bar => bar.Volume).ToArray(), new double?[40], []),
            PriceChartMode.Close, price, volume, change, new TabControl(), new TextBlock());

        Render([1, -1, 2]);
        foreach (var chart in new[] { price, volume, change })
        {
            var axis = chart.XAxes.Single();
            Assert.Equal((-0.5, 42.5), (axis.MinLimit, axis.MaxLimit));
            Assert.Equal(43, axis.Labels!.Count);
            Assert.Equal((price.DrawMargin!.Left, price.DrawMargin.Right), (chart.DrawMargin!.Left, chart.DrawMargin.Right));
            // The darker background, and the vertical line.
            Assert.Equal(2, chart.Sections.Count());
        }

        Render([]);
        Assert.Empty(price.Sections);
        Assert.Equal(39.5, volume.XAxes.Single().MaxLimit);
    });
}
