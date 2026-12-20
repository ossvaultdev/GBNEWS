using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LiveChartsCore.SkiaSharpView.Painting;
using LMMarketPulse.MarketData;
using SkiaSharp;

namespace LMMarketPulse.Forecasting;

public enum PriceChartMode
{
    Close,
    Candles,
    Bars
}

public static class ForecastChartPresenter
{
    public static void Render(
        ForecastChartData data,
        PriceChartMode mode,
        CartesianChart priceChart,
        CartesianChart impulseChart,
        CartesianChart volumeChart,
        CartesianChart volumeChangeChart,
        StackPanel indicatorChartsPanel,
        TextBlock status)
    {
        var usableBars = data.MarketBars.Count == data.Closes.Count
            && data.MarketBars.All(bar =>
                bar.Open.HasValue && bar.High.HasValue && bar.Low.HasValue && bar.Close.HasValue);
        var statusMessages = new List<string>();
        if (mode != PriceChartMode.Close && !usableBars)
        {
            statusMessages.Add(
                "Les vues OHLC nécessitent un historique téléchargé avec des valeurs Open, High, Low et Close complètes; affichage de la série de clôture.");
        }

        if (!data.Volume.Any(value => value.HasValue))
        {
            statusMessages.Add(
                "Les volumes et leur variation sont disponibles après récupération des données du marché.");
        }

        status.Text = string.Join(Environment.NewLine, statusMessages);

        var labels = CreateLabels(data.Closes.Count, data.Impulse.Count, data.MarketBars);
        var priceSeries = new List<ISeries>();
        var actual = data.Closes.Select(value => (double?)value)
            .Concat(Enumerable.Repeat<double?>(null, data.Impulse.Count))
            .ToArray();
        priceSeries.Add(new LineSeries<double?>
        {
            Name = "Cours / clôture",
            Values = actual,
            Stroke = new SolidColorPaint(new SKColor(23, 74, 126), 2),
            GeometrySize = 0,
            Fill = null
        });

        // data.Impulse contains the adjusted period series: period 1 fixed,
        // and each following period is the difference from the previous period.
        var projectedPrices = CalculateAdjustedImpulseProjectedPrices(data.Closes[^1], data.Impulse);
        priceSeries.Add(CreateColoredProjectionSeries(
            "Projection positive",
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value > 0,
            new SKColor(34, 139, 102)));
        priceSeries.Add(CreateColoredProjectionSeries(
            "Projection négative",
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value < 0,
            new SKColor(211, 47, 47)));
        priceSeries.Add(CreateColoredProjectionSeries(
            "Projection neutre",
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value == 0,
            new SKColor(83, 145, 190)));
        priceChart.Series = priceSeries;
        priceChart.XAxes = CreateAxes(labels);

        var impulseLabels = CreateLabels(data.Closes.Count, data.Impulse.Count, data.MarketBars);
        var projectedImpulse = Enumerable.Repeat<double?>(null, data.Closes.Count)
            .Concat(data.Impulse.Select(value => (double?)value))
            .ToArray();
        impulseChart.Series =
        [
            new LineSeries<double?>
            {
                Name = "Force d’impulsion positive",
                Values = projectedImpulse.Select(value => value > 0 ? value : null).ToArray(),
                Stroke = new SolidColorPaint(new SKColor(34, 139, 102), 2),
                GeometrySize = 4,
                Fill = null
            },
            new LineSeries<double?>
            {
                Name = "Force d’impulsion négative",
                Values = projectedImpulse.Select(value => value < 0 ? value : null).ToArray(),
                Stroke = new SolidColorPaint(new SKColor(211, 47, 47), 2),
                GeometrySize = 4,
                Fill = null
            },
            new LineSeries<double?>
            {
                Name = "Force d’impulsion neutre",
                Values = projectedImpulse.Select(value => value == 0 ? value : null).ToArray(),
                Stroke = new SolidColorPaint(new SKColor(83, 145, 190), 2),
                GeometrySize = 4,
                Fill = null
            }
        ];
        impulseChart.XAxes = CreateAxes(impulseLabels);

        var volumeLabels = CreateLabels(data.Volume.Count, 0, data.MarketBars);
        volumeChart.Series = data.Volume.Any(value => value.HasValue)
            ?
            [
                new ColumnSeries<double?>
                {
                    Name = "Volume",
                    Values = data.Volume.ToArray(),
                    Fill = new SolidColorPaint(new SKColor(83, 145, 190)),
                    Stroke = null
                }
            ]
            : Array.Empty<ISeries>();
        volumeChart.XAxes = CreateAxes(volumeLabels);

        volumeChangeChart.Series = data.VolumeChange.Any(value => value.HasValue)
            ?
            [
                new ColumnSeries<double?>
                {
                    Name = "Variation du volume (%)",
                    Values = data.VolumeChange.ToArray(),
                    Fill = new SolidColorPaint(new SKColor(109, 124, 145)),
                    Stroke = null
                }
            ]
            : Array.Empty<ISeries>();
        volumeChangeChart.XAxes = CreateAxes(CreateLabels(data.VolumeChange.Count, 0, data.MarketBars));

        indicatorChartsPanel.Children.Clear();
        foreach (var panel in data.IndicatorPanels)
        {
            var chart = new CartesianChart
            {
                Height = 220,
                Series = panel.Series,
                XAxes = CreateAxes(panel.Labels),
                LegendPosition = LegendPosition.Hidden
            };
            indicatorChartsPanel.Children.Add(new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new TextBlock
                    {
                        Text = panel.Title,
                        FontSize = 14,
                        FontWeight = FontWeight.SemiBold,
                        Foreground = new SolidColorBrush(Color.Parse("#172B4D"))
                    },
                    chart
                }
            });
        }
    }

    private static IReadOnlyList<double> CalculateAdjustedImpulseProjectedPrices(
        double latestClose,
        IReadOnlyList<double> impulse)
    {
        var projectedPrices = new double[impulse.Count];
        var previousPrice = latestClose;
        for (var index = 0; index < impulse.Count; index++)
        {
            previousPrice *= 1 + impulse[index] / 100;
            projectedPrices[index] = previousPrice;
        }

        return projectedPrices;
    }

    private static ISeries CreateColoredProjectionSeries(
        string name,
        int historyCount,
        double latestClose,
        IReadOnlyList<double> projectedPrices,
        IReadOnlyList<double> impulse,
        Func<double, bool> matches,
        SKColor color)
    {
        var values = Enumerable.Repeat<double?>(null, historyCount - 1).ToList();
        values.Add(latestClose);
        values.AddRange(Enumerable.Repeat<double?>(null, projectedPrices.Count));

        for (var index = 0; index < projectedPrices.Count; index++)
        {
            if (!matches(impulse[index]))
            {
                continue;
            }

            if (index == 0 || !matches(impulse[index - 1]))
            {
                values[historyCount - 1] = latestClose;
            }

            if (index > 0 && !matches(impulse[index - 1]))
            {
                values[historyCount + index - 1] = projectedPrices[index - 1];
            }

            values[historyCount + index] = projectedPrices[index];
        }

        return new LineSeries<double?>
        {
            Name = name,
            Values = values,
            Stroke = new SolidColorPaint(color, 2),
            GeometrySize = 0,
            Fill = null
        };
    }

    private static ISeries CreateOhlcBarSeries(IReadOnlyList<MarketBar> bars)
    {
        var points = new List<ObservablePoint>(bars.Count * 9);
        for (var index = 0; index < bars.Count; index++)
        {
            var bar = bars[index];
            var open = bar.Open!.Value;
            var high = bar.High!.Value;
            var low = bar.Low!.Value;
            var close = bar.Close!.Value;

            points.Add(new ObservablePoint(index, high));
            points.Add(new ObservablePoint(index, low));
            points.Add(new ObservablePoint(null, null));
            points.Add(new ObservablePoint(index - 0.18, open));
            points.Add(new ObservablePoint(index, open));
            points.Add(new ObservablePoint(null, null));
            points.Add(new ObservablePoint(index, close));
            points.Add(new ObservablePoint(index + 0.18, close));
            points.Add(new ObservablePoint(null, null));
        }

        return new LineSeries<ObservablePoint>
        {
            Name = "OHLC - Barres",
            Values = points,
            Stroke = new SolidColorPaint(new SKColor(45, 70, 96), 1.5f),
            GeometrySize = 0,
            Fill = null
        };
    }

    private static Axis[] CreateAxes(IReadOnlyList<string> labels) =>
    [
        new Axis
        {
            Labels = labels.ToArray(),
            LabelsRotation = 0,
            TextSize = 10
        }
    ];

    private static string[] CreateLabels(
        int historyCount,
        int forecastCount,
        IReadOnlyList<MarketBar> bars)
    {
        var labels = new List<string>(historyCount + forecastCount);
        for (var index = 0; index < historyCount; index++)
        {
            labels.Add(bars.Count == historyCount
                ? bars[index].Timestamp.ToLocalTime().ToString("dd/MM", CultureInfo.GetCultureInfo("fr-FR"))
                : (index + 1).ToString(CultureInfo.InvariantCulture));
        }

        for (var index = 0; index < forecastCount; index++)
        {
            labels.Add($"+{index + 1}");
        }

        return labels.ToArray();
    }
}
