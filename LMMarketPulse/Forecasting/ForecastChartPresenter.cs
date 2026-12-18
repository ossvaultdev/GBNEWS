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
    private static readonly SKColor[] ProjectionColors =
    [
        new(84, 105, 129),
        new(34, 139, 102),
        new(123, 92, 176),
        new(176, 76, 76),
        new(42, 137, 164)
    ];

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
        var effectiveMode = mode == PriceChartMode.Close || !usableBars
            ? PriceChartMode.Close
            : mode;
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

        var labels = CreateLabels(data.Closes.Count, data.AverageForecast.Count, data.MarketBars);
        var priceSeries = new List<ISeries>();
        if (effectiveMode == PriceChartMode.Close)
        {
            var actual = data.Closes.Select(value => (double?)value)
                .Concat(Enumerable.Repeat<double?>(null, data.AverageForecast.Count))
                .ToArray();
            priceSeries.Add(new LineSeries<double?>
            {
                Name = "Cours / clôture",
                Values = actual,
                Stroke = new SolidColorPaint(new SKColor(23, 74, 126), 2),
                GeometrySize = 0,
                Fill = null
            });
        }
        else
        {
            if (effectiveMode == PriceChartMode.Bars)
            {
                priceSeries.Add(CreateOhlcBarSeries(data.MarketBars));
            }
            else
            {
                var financialPoints = data.MarketBars.Select(bar => new FinancialPointI(
                    bar.High!.Value,
                    bar.Open!.Value,
                    bar.Close!.Value,
                    bar.Low!.Value)).ToArray();
                priceSeries.Add(new CandlesticksSeries<FinancialPointI>
                {
                    Name = "OHLC - Bougies",
                    Values = financialPoints,
                    MaxBarWidth = 18
                });
            }
        }

        for (var index = 0; index < data.Projections.Count; index++)
        {
            var projection = data.Projections[index];
            priceSeries.Add(CreateProjectionSeries(
                projection.Name,
                data.Closes.Count,
                data.Closes[^1],
                projection.Values,
                ProjectionColors[index % ProjectionColors.Length],
                2));
        }

        priceSeries.Add(CreateProjectionSeries(
            "Moyenne des prévisions",
            data.Closes.Count,
            data.Closes[^1],
            data.AverageForecast,
            new SKColor(221, 110, 31),
            3));
        priceChart.Series = priceSeries;
        priceChart.XAxes = CreateAxes(labels);

        var impulseLabels = CreateLabels(data.Closes.Count, data.Impulse.Count, data.MarketBars);
        var historicalChanges = new double?[impulseLabels.Length];
        for (var index = 1; index < data.Closes.Count; index++)
        {
            var previous = data.Closes[index - 1];
            var change = previous == 0
                ? double.NaN
                : (data.Closes[index] - previous) / Math.Abs(previous) * 100;
            historicalChanges[index] = double.IsFinite(change) ? change : null;
        }

        var projectedImpulse = Enumerable.Repeat<double?>(null, data.Closes.Count)
            .Concat(data.Impulse.Select(value => (double?)value))
            .ToArray();
        var projectedAgreement = Enumerable.Repeat<double?>(null, data.Closes.Count)
            .Concat(data.Agreement)
            .ToArray();
        impulseChart.Series =
        [
            new ColumnSeries<double?>
            {
                Name = "Variation historique (%)",
                Values = historicalChanges,
                Fill = new SolidColorPaint(new SKColor(83, 145, 190)),
                Stroke = null
            },
            new ColumnSeries<double?>
            {
                Name = "Impulsion moyenne prévue (%)",
                Values = projectedImpulse,
                Fill = new SolidColorPaint(new SKColor(34, 139, 102)),
                Stroke = null
            },
            new LineSeries<double?>
            {
                Name = "Accord entre modèles (%)",
                Values = projectedAgreement,
                Stroke = new SolidColorPaint(new SKColor(123, 92, 176), 2),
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
                LegendPosition = LegendPosition.Bottom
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

    private static ISeries CreateProjectionSeries(
        string name,
        int historyCount,
        double latestClose,
        IReadOnlyList<double> forecasts,
        SKColor color,
        float strokeWidth)
    {
        var values = Enumerable.Repeat<double?>(null, historyCount - 1).ToList();
        values.Add(latestClose);
        values.AddRange(forecasts.Select(value => (double?)value));

        return new LineSeries<double?>
        {
            Name = name,
            Values = values,
            Stroke = new SolidColorPaint(color, strokeWidth),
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
