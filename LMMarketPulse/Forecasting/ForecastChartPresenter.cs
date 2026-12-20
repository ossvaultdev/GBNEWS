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
using LiveChartsCore.Drawing;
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
                "OHLC views require downloaded history with complete Open, High, Low and Close values; showing the close series.");
        }

        if (!data.Volume.Any(value => value.HasValue))
        {
            statusMessages.Add(
                "Volume and volume change are available after market data has been downloaded.");
        }

        status.Text = string.Join(Environment.NewLine, statusMessages);

        var labels = CreateLabels(data.Closes.Count, data.Impulse.Count, data.MarketBars);
        var priceSeries = new List<ISeries>();
        if (mode == PriceChartMode.Close || !usableBars)
        {
            var actual = data.Closes.Select(value => (double?)value)
                .Concat(Enumerable.Repeat<double?>(null, data.Impulse.Count))
                .ToArray();
            priceSeries.Add(new LineSeries<double?>
            {
                Name = "Price / close",
                Values = actual,
                Stroke = new SolidColorPaint(new SKColor(23, 74, 126), 2),
                GeometrySize = 0,
                Fill = null
            });
        }
        else if (mode == PriceChartMode.Bars)
        {
            priceSeries.AddRange(CreateOhlcBarSeries(data.MarketBars));
        }
        else
        {
            priceSeries.AddRange(CreateCandlestickSeries(data.MarketBars));
        }

        // data.Impulse contains the adjusted period series: period 1 fixed,
        // and each following period is the difference from the previous period.
        var projectedPrices = CalculateAdjustedImpulseProjectedPrices(data.Closes[^1], data.Impulse);
        priceSeries.Add(CreateColoredProjectionSeries(
            "Positive projection",
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value > 0,
            new SKColor(34, 139, 102)));
        priceSeries.Add(CreateColoredProjectionSeries(
            "Negative projection",
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value < 0,
            new SKColor(211, 47, 47)));
        priceSeries.Add(CreateColoredProjectionSeries(
            "Neutral projection",
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value == 0,
            new SKColor(83, 145, 190)));
        priceSeries.Add(CreateCrosshairSeries("Crosshair vertical"));
        priceSeries.Add(CreateCrosshairSeries("Crosshair horizontal"));
        priceChart.Series = priceSeries;
        priceChart.XAxes = CreateAxes(labels);
        ApplyDarkGrayDrawMargin(priceChart);

        var impulseLabels = CreateLabels(data.Closes.Count, data.Impulse.Count, data.MarketBars);
        var projectedImpulse = Enumerable.Repeat<double?>(null, data.Closes.Count)
            .Concat(data.Impulse.Select(value => (double?)value))
            .ToArray();
        impulseChart.Series =
        [
            new LineSeries<double?>
            {
                Name = "Positive momentum",
                Values = projectedImpulse.Select(value => value > 0 ? value : null).ToArray(),
                Stroke = new SolidColorPaint(new SKColor(34, 139, 102), 2),
                GeometrySize = 4,
                Fill = null
            },
            new LineSeries<double?>
            {
                Name = "Negative momentum",
                Values = projectedImpulse.Select(value => value < 0 ? value : null).ToArray(),
                Stroke = new SolidColorPaint(new SKColor(211, 47, 47), 2),
                GeometrySize = 4,
                Fill = null
            },
            new LineSeries<double?>
            {
                Name = "Neutral momentum",
                Values = projectedImpulse.Select(value => value == 0 ? value : null).ToArray(),
                Stroke = new SolidColorPaint(new SKColor(83, 145, 190), 2),
                GeometrySize = 4,
                Fill = null
            }
        ];
        impulseChart.XAxes = CreateAxes(impulseLabels);
        ApplyDarkGrayDrawMargin(impulseChart);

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
        ApplyDarkGrayDrawMargin(volumeChart);

        volumeChangeChart.Series = data.VolumeChange.Any(value => value.HasValue)
            ?
            [
                new ColumnSeries<double?>
                {
                    Name = "Volume change (%)",
                    Values = data.VolumeChange.ToArray(),
                    Fill = new SolidColorPaint(new SKColor(109, 124, 145)),
                    Stroke = null
                }
            ]
            : Array.Empty<ISeries>();
        volumeChangeChart.XAxes = CreateAxes(CreateLabels(data.VolumeChange.Count, 0, data.MarketBars));
        ApplyDarkGrayDrawMargin(volumeChangeChart);

        indicatorChartsPanel.Children.Clear();
        foreach (var panel in data.IndicatorPanels)
        {
            var chart = new CartesianChart
            {
                Height = 220,
                Series = panel.Series,
                XAxes = CreateAxes(panel.Labels),
                LegendPosition = LegendPosition.Hidden,
                TooltipTextSize = 12
            };
            ApplyDarkGrayDrawMargin(chart);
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
                    new Border
                    {
                        BorderBrush = new SolidColorBrush(Color.Parse("#374151")),
                        BorderThickness = new Avalonia.Thickness(2),
                        CornerRadius = new Avalonia.CornerRadius(8),
                        Padding = new Avalonia.Thickness(6),
                        Child = chart
                    }
                }
            });
        }
    }

    private static void ApplyDarkGrayDrawMargin(CartesianChart chart)
    {
        chart.DrawMarginFrame = new DrawMarginFrame
        {
            Stroke = new SolidColorPaint(new SKColor(55, 65, 81), 1),
            Fill = null
        };
    }

    public static double UpdateCrosshair(
        CartesianChart chart,
        ForecastChartData data,
        double pixelX,
        double pixelY)
    {
        var dataPoint = chart.ScalePixelsToData(new LvcPointD(pixelX, pixelY), 0, 0);
        if (!double.IsFinite(dataPoint.X) || !double.IsFinite(dataPoint.Y))
        {
            return double.NaN;
        }

        var projected = CalculateAdjustedImpulseProjectedPrices(data.Closes[^1], data.Impulse);
        var values = data.Closes.Concat(projected).ToList();
        foreach (var bar in data.MarketBars)
        {
            if (bar.High.HasValue) values.Add(bar.High.Value);
            if (bar.Low.HasValue) values.Add(bar.Low.Value);
        }
        var minimum = values.Min();
        var maximum = values.Max();
        var padding = (maximum - minimum) * 0.05;
        if (padding == 0) padding = Math.Max(Math.Abs(minimum) * 0.05, 1);
        minimum -= padding;
        maximum += padding;

        var xMaximum = data.Closes.Count + data.Impulse.Count - 1;
        var x = Math.Max(0, Math.Min(xMaximum, (double)Math.Round(dataPoint.X)));
        var y = x < data.Closes.Count
            ? data.MarketBars.Count == data.Closes.Count && x < data.MarketBars.Count && data.MarketBars[(int)x].Close.HasValue
                ? data.MarketBars[(int)x].Close!.Value
                : data.Closes[(int)x]
            : projected[(int)x - data.Closes.Count];

        chart.Series = chart.Series.Select(series =>
        {
            if (series.Name == "Crosshair vertical")
            {
                return CreateLineCrosshairSeries(
                    "Crosshair vertical",
                    [new(x, minimum), new(x, maximum)],
                    new SKColor(96, 108, 122, 170));
            }

            if (series.Name == "Crosshair horizontal")
            {
                return CreateLineCrosshairSeries(
                    "Crosshair horizontal",
                    [new(0, y), new(xMaximum, y)],
                    new SKColor(96, 108, 122, 170));
            }

            return series;
        }).ToArray();
        return y;
    }

    public static void ClearCrosshair(CartesianChart chart)
    {
        chart.Series = chart.Series.Select(series =>
        {
            if (series.Name is "Crosshair vertical" or "Crosshair horizontal")
            {
                return CreateCrosshairSeries(series.Name);
            }

            return series;
        }).ToArray();
    }

    private static LineSeries<ObservablePoint> CreateCrosshairSeries(string name) =>
        CreateLineCrosshairSeries(name, [new ObservablePoint(null, null)], new SKColor(96, 108, 122, 170));

    private static LineSeries<ObservablePoint> CreateLineCrosshairSeries(
        string name,
        IReadOnlyList<ObservablePoint> values,
        SKColor color) =>
        new()
        {
            Name = name,
            Values = values,
            Stroke = new SolidColorPaint(color, 1),
            GeometrySize = 0,
            Fill = null,
            LineSmoothness = 0
        };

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

    private static IReadOnlyList<ISeries> CreateCandlestickSeries(IReadOnlyList<MarketBar> bars)
    {
        var wicks = new List<ObservablePoint>(bars.Count * 3);
        var bullishBodies = new List<ObservablePoint>(bars.Count * 3);
        var bearishBodies = new List<ObservablePoint>(bars.Count * 3);

        for (var index = 0; index < bars.Count; index++)
        {
            var bar = bars[index];
            var open = bar.Open!.Value;
            var close = bar.Close!.Value;

            wicks.Add(new ObservablePoint(index, bar.High!.Value));
            wicks.Add(new ObservablePoint(index, bar.Low!.Value));
            wicks.Add(new ObservablePoint(null, null));

            var bodies = close >= open ? bullishBodies : bearishBodies;
            bodies.Add(new ObservablePoint(index, open));
            bodies.Add(new ObservablePoint(index, close));
            bodies.Add(new ObservablePoint(null, null));
        }

        return
        [
            new LineSeries<ObservablePoint>
            {
                Name = "Candlesticks - wicks",
                Values = wicks,
                Stroke = new SolidColorPaint(new SKColor(45, 70, 96), 1),
                GeometrySize = 0,
                Fill = null
            },
            new LineSeries<ObservablePoint>
            {
                Name = "Bullish candlesticks",
                Values = bullishBodies,
                Stroke = new SolidColorPaint(new SKColor(34, 139, 102), 5),
                GeometrySize = 0,
                Fill = null
            },
            new LineSeries<ObservablePoint>
            {
                Name = "Bearish candlesticks",
                Values = bearishBodies,
                Stroke = new SolidColorPaint(new SKColor(211, 47, 47), 5),
                GeometrySize = 0,
                Fill = null
            }
        ];
    }

    private static IReadOnlyList<ISeries> CreateOhlcBarSeries(IReadOnlyList<MarketBar> bars)
    {
        var bullishPoints = new List<ObservablePoint>(bars.Count * 9);
        var bearishPoints = new List<ObservablePoint>(bars.Count * 9);
        for (var index = 0; index < bars.Count; index++)
        {
            var bar = bars[index];
            var open = bar.Open!.Value;
            var high = bar.High!.Value;
            var low = bar.Low!.Value;
            var close = bar.Close!.Value;
            var points = close >= open ? bullishPoints : bearishPoints;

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

        return
        [
            new LineSeries<ObservablePoint>
            {
                Name = "Positive OHLC",
                Values = bullishPoints,
                Stroke = new SolidColorPaint(new SKColor(34, 139, 102), 1.5f),
                GeometrySize = 0,
                Fill = null
            },
            new LineSeries<ObservablePoint>
            {
                Name = "Negative OHLC",
                Values = bearishPoints,
                Stroke = new SolidColorPaint(new SKColor(211, 47, 47), 1.5f),
                GeometrySize = 0,
                Fill = null
            }
        ];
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
