using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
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

public sealed record IndicatorChartMetadata(
    int PointCount,
    IReadOnlyList<ISeries> Series);

public static class ForecastChartPresenter
{
    /// <summary>Room above the prices for the name of the forecast zone.</summary>
    public const float PriceTopMargin = 16;
    public const float RightMargin = 14;
    private const float SideLabelsWidth = 46;
    private const float DateLabelsHeight = 24;
    private static readonly SKColor AxisColor = new(20, 34, 56);
    private static readonly SKColor GridColor = new(196, 206, 219);
    private static readonly ConditionalWeakTable<object, Tuple<double, double>> BoundsCache = new();

    public static void Render(
        ForecastChartData data,
        PriceChartMode mode,
        CartesianChart priceChart,
        CartesianChart volumeChart,
        CartesianChart volumeChangeChart,
        TabControl indicatorChartsPanel,
        TextBlock status)
    {
        var usableBars = data.MarketBars.Count == data.Closes.Count
            && data.MarketBars.All(bar =>
                bar.Open.HasValue && bar.High.HasValue && bar.Low.HasValue && bar.Close.HasValue);
        var statusMessages = new List<string>();
        if (mode != PriceChartMode.Close && !usableBars)
        {
            statusMessages.Add(
                UiText.T("OHLC views require downloaded history with complete Open, High, Low and Close values; showing the close series."));
        }

        status.Text = string.Join(Environment.NewLine, statusMessages);

        var labels = CreateLabels(data.Closes.Count, data.Impulse.Count, data.MarketBars);
        var priceSeries = new List<ISeries>();
        if (mode == PriceChartMode.Close || !usableBars)
        {
            priceSeries.Add(CreateHistoricalLineSeries(
                UiText.T("Price / close"),
                data.Closes.Select(value => (double?)value).ToArray(),
                new SKColor(23, 74, 126),
                2));
        }
        else if (mode == PriceChartMode.Bars)
        {
            priceSeries.AddRange(CreateOhlcBarSeries(data.MarketBars));
        }
        else
        {
            priceSeries.AddRange(CreateCandlestickSeries(data.MarketBars));
        }

        AddParallelMainChartIndicators(priceSeries, data);

        // data.Impulse contains the adjusted period series: period 1 fixed,
        // and each following period is the difference from the previous period.
        var projectedPrices = CalculateAdjustedImpulseProjectedPrices(data.Closes[^1], data.Impulse);
        priceSeries.Add(CreateColoredProjectionSeries(
            UiText.T("Positive projection"),
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value > 0,
            new SKColor(34, 139, 102)));
        priceSeries.Add(CreateColoredProjectionSeries(
            UiText.T("Negative projection"),
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value < 0,
            new SKColor(211, 47, 47)));
        priceSeries.Add(CreateColoredProjectionSeries(
            UiText.T("Neutral projection"),
            data.Closes.Count,
            data.Closes[^1],
            projectedPrices,
            data.Impulse,
            value => value == 0,
            new SKColor(38, 104, 158)));
        priceSeries.Add(CreateCrosshairSeries("Crosshair vertical"));
        priceSeries.Add(CreateCrosshairSeries("Crosshair horizontal"));
        priceChart.Series = priceSeries;
        // Every chart has the same periods and the same side margins: a period is at the same place in all of them.
        priceChart.XAxes = CreateAxes(labels, data.Closes.Count);
        priceChart.YAxes = CreateValueAxes();
        ApplyDarkGrayDrawMargin(priceChart, PriceTopMargin);
        ShowForecastZone(priceChart, data);
        ApplyTransparentTooltip(priceChart);

        volumeChart.Series = data.Volume.Any(value => value.HasValue)
            ?
            [
                new ColumnSeries<ObservablePoint>
                {
                    Name = "Volume",
                    Values = ChartSampling.Columns(data.Volume),
                    Fill = new SolidColorPaint(new SKColor(38, 104, 158)),
                    Stroke = null,
                    Padding = 1,
                    MaxBarWidth = 40
                },
                CreateCrosshairSeries("Crosshair vertical")
            ]
            : [CreateCrosshairSeries("Crosshair vertical")];
        volumeChart.XAxes = CreateAxes(labels, data.Closes.Count);
        volumeChart.YAxes = CreateLowChartValueAxes(data.Volume.OfType<double>(), fromZero: true);
        ApplyDarkGrayDrawMargin(volumeChart);
        ShowForecastZone(volumeChart, data);
        ApplyTransparentTooltip(volumeChart);

        volumeChangeChart.Series = data.VolumeChange.Any(value => value.HasValue)
            ?
            [
                new ColumnSeries<ObservablePoint>
                {
                    Name = UiText.T("Volume change (%)"),
                    Values = ChartSampling.Columns(data.VolumeChange),
                    Fill = new SolidColorPaint(new SKColor(66, 84, 110)),
                    Stroke = null,
                    Padding = 1,
                    MaxBarWidth = 40
                },
                CreateCrosshairSeries("Crosshair vertical")
            ]
            : [CreateCrosshairSeries("Crosshair vertical")];
        volumeChangeChart.XAxes = CreateAxes(labels, data.Closes.Count);
        volumeChangeChart.YAxes = CreateLowChartValueAxes(data.VolumeChange.OfType<double>(), fromZero: true);
        ApplyDarkGrayDrawMargin(volumeChangeChart);
        ShowForecastZone(volumeChangeChart, data);
        ApplyTransparentTooltip(volumeChangeChart);

        foreach (var item in indicatorChartsPanel.Items
                     .OfType<TabItem>()
                     .Where(item => Equals(item.Tag, "indicator"))
                     .ToArray())
        {
            indicatorChartsPanel.Items.Remove(item);
        }

        foreach (var panel in data.IndicatorPanels)
        {
            var chart = new CartesianChart
            {
                Height = 72,
                AnimationsSpeed = TimeSpan.Zero,
                Series = panel.Series.Append(CreateCrosshairSeries("Crosshair vertical")).ToArray(),
                XAxes = CreateAxes(labels, data.Closes.Count),
                YAxes = CreateLowChartValueAxes(panel.Series.SelectMany(GetSeriesNumericValues), fromZero: false),
                LegendPosition = LegendPosition.Hidden,
                TooltipTextSize = 11
            };
            chart.Tag = new IndicatorChartMetadata(panel.Labels.Count, panel.Series);
            ApplyDarkGrayDrawMargin(chart);
            ShowForecastZone(chart, data);
            ApplyTransparentTooltip(chart);
            indicatorChartsPanel.Items.Add(new TabItem
            {
                Header = panel.Title,
                Tag = "indicator",
                Content = new Border
                {
                    BorderBrush = new SolidColorBrush(Color.Parse("#1F2D44")),
                    BorderThickness = new Avalonia.Thickness(2),
                    CornerRadius = new Avalonia.CornerRadius(8),
                    Padding = new Avalonia.Thickness(3, 6),
                    Child = chart
                }
            });
        }
    }

    /// <summary>A darker background after the last known price, and a vertical line between the two parts.</summary>
    private static void ShowForecastZone(CartesianChart chart, ForecastChartData data)
    {
        if (data.Impulse.Count == 0)
        {
            chart.Sections = [];
            return;
        }

        var lastPrice = data.Closes.Count - 1;
        chart.Sections =
        [
            new RectangularSection
            {
                Xi = lastPrice,
                Xj = lastPrice + data.Impulse.Count + 0.5,
                Fill = new SolidColorPaint(new SKColor(148, 166, 190, 120))
            },
            new RectangularSection
            {
                Xi = lastPrice,
                Xj = lastPrice,
                Stroke = new SolidColorPaint(new SKColor(18, 52, 92), 1.5f)
            }
        ];
    }

    private static void ApplyDarkGrayDrawMargin(CartesianChart chart, float top = 6)
    {
        chart.DrawMargin = new Margin(SideLabelsWidth, top, RightMargin, DateLabelsHeight);
        chart.DrawMarginFrame = new DrawMarginFrame
        {
            Stroke = new SolidColorPaint(new SKColor(31, 45, 68), 1),
            Fill = null
        };
    }

    private static void ApplyTransparentTooltip(CartesianChart chart)
    {
        chart.TooltipBackgroundPaint =
            new SolidColorPaint(new SKColor(255, 255, 255, 215));
    }

    private static void AddParallelMainChartIndicators(
        ICollection<ISeries> priceSeries,
        ForecastChartData data)
    {
        foreach (var projection in data.Projections)
        {
            if (projection.Name.StartsWith("Moving average", StringComparison.OrdinalIgnoreCase))
            {
                var match = Regex.Match(projection.Name, @"\bperiod\s+(\d+)\)");
                if (match.Success && int.TryParse(match.Groups[1].Value, out var period))
                {
                    priceSeries.Add(CreateHistoricalLineSeries(
                        UiText.F("Moving average ({0})", period),
                        CalculateMovingAverage(data.Closes, period),
                        new SKColor(91, 58, 150)));
                }
            }
            else if (projection.Name.StartsWith("EMA", StringComparison.OrdinalIgnoreCase))
            {
                var match = Regex.Match(projection.Name, @"\((\d+)/(\d+)\)");
                if (match.Success
                    && int.TryParse(match.Groups[1].Value, out var fast)
                    && int.TryParse(match.Groups[2].Value, out var slow))
                {
                    priceSeries.Add(CreateHistoricalLineSeries(
                        UiText.F("Fast EMA ({0})", fast),
                        CalculateEma(data.Closes, fast),
                        new SKColor(23, 74, 126)));
                    priceSeries.Add(CreateHistoricalLineSeries(
                        UiText.F("Slow EMA ({0})", slow),
                        CalculateEma(data.Closes, slow),
                        new SKColor(221, 110, 31)));
                }
            }
            else if (projection.Name.StartsWith("Ichimoku", StringComparison.OrdinalIgnoreCase))
            {
                var match = Regex.Match(projection.Name, @"\((\d+)/(\d+)/(\d+)\)");
                if (match.Success
                    && int.TryParse(match.Groups[1].Value, out var conversion)
                    && int.TryParse(match.Groups[2].Value, out var basePeriod)
                    && int.TryParse(match.Groups[3].Value, out var spanB))
                {
                    var (conversionLine, baseLine, spanALine, spanBLine) =
                        CalculateIchimoku(data.MarketBars, data.Closes, conversion, basePeriod, spanB);
                    priceSeries.Add(CreateHistoricalLineSeries(UiText.T("Ichimoku conversion"), conversionLine, new SKColor(23, 74, 126)));
                    priceSeries.Add(CreateHistoricalLineSeries(UiText.T("Ichimoku base"), baseLine, new SKColor(221, 110, 31)));
                    priceSeries.Add(CreateHistoricalLineSeries(UiText.T("Ichimoku span A"), spanALine, new SKColor(34, 139, 102)));
                    priceSeries.Add(CreateHistoricalLineSeries(UiText.T("Ichimoku span B"), spanBLine, new SKColor(176, 76, 76)));
                }
            }
        }
    }

    private static IReadOnlyList<double?> CalculateMovingAverage(
        IReadOnlyList<double> values,
        int period) =>
        RollingWindow.Average(values, period).Select(value => (double?)value).ToArray();

    private static IReadOnlyList<double?> CalculateEma(
        IReadOnlyList<double> values,
        int period)
    {
        var result = new double?[values.Count];
        if (values.Count == 0)
        {
            return result;
        }

        var ema = values[0];
        var multiplier = 2d / (period + 1d);
        for (var index = 0; index < values.Count; index++)
        {
            ema = index == 0 ? values[0] : (values[index] - ema) * multiplier + ema;
            result[index] = ema;
        }

        return result;
    }

    private static (
        IReadOnlyList<double?> Conversion,
        IReadOnlyList<double?> Base,
        IReadOnlyList<double?> SpanA,
        IReadOnlyList<double?> SpanB)
        CalculateIchimoku(
            IReadOnlyList<MarketBar> bars,
            IReadOnlyList<double> closes,
            int conversionPeriod,
            int basePeriod,
            int spanBPeriod)
    {
        var count = bars.Count > 0 ? bars.Count : closes.Count;
        var highs = Enumerable.Range(0, count)
            .Select(index => bars.Count == count && bars[index].High.HasValue
                ? bars[index].High!.Value
                : closes[index])
            .ToArray();
        var lows = Enumerable.Range(0, count)
            .Select(index => bars.Count == count && bars[index].Low.HasValue
                ? bars[index].Low!.Value
                : closes[index])
            .ToArray();

        double?[] midpoint(int period)
        {
            var highest = RollingWindow.Max(highs, period);
            var lowest = RollingWindow.Min(lows, period);
            return highest.Zip(lowest, (high, low) => (double?)((high + low) / 2d)).ToArray();
        }

        var conversion = midpoint(conversionPeriod);
        var baseLine = midpoint(basePeriod);
        var spanA = new double?[count];
        var spanB = midpoint(spanBPeriod);
        for (var index = 0; index < count; index++)
        {
            spanA[index] = conversion[index].HasValue && baseLine[index].HasValue
                ? (conversion[index]!.Value + baseLine[index]!.Value) / 2d
                : null;
        }

        return (conversion, baseLine, spanA, spanB);
    }

    internal static LineSeries<ObservablePoint> CreateHistoricalLineSeries(
        string name,
        IReadOnlyList<double?> values,
        SKColor color,
        float strokeThickness = 1)
    {
        var series = new LineSeries<ObservablePoint>
        {
            Name = name,
            Values = ChartSampling.Line(values),
            Stroke = new SolidColorPaint(color, strokeThickness),
            GeometrySize = 0,
            Fill = null
        };
        if (ChartSampling.Step(values.Count) > 1)
        {
            // Curves between the extremes of each bucket would overshoot them.
            series.LineSmoothness = 0;
        }

        return series;
    }

    public static double UpdateCrosshair(
        CartesianChart chart,
        ForecastChartData data,
        double pixelX,
        double pixelY)
    {
        return UpdateCrosshair(chart, data, pixelX, pixelY, out _);
    }

    public static double UpdateCrosshair(
        CartesianChart chart,
        ForecastChartData data,
        double pixelX,
        double pixelY,
        out int index)
    {
        var dataPoint = chart.ScalePixelsToData(new LvcPointD(pixelX, pixelY), 0, 0);
        if (!double.IsFinite(dataPoint.X) || !double.IsFinite(dataPoint.Y))
        {
            index = -1;
            return double.NaN;
        }

        var xMaximum = data.Closes.Count + data.Impulse.Count - 1;
        var x = Math.Max(0, Math.Min(xMaximum, (double)Math.Round(dataPoint.X)));
        index = (int)x;
        return UpdateCrosshair(chart, data, index);
    }

    public static double UpdateCrosshair(
        CartesianChart chart,
        ForecastChartData data,
        int index)
    {
        var projected = CalculateAdjustedImpulseProjectedPrices(data.Closes[^1], data.Impulse);
        var (minimum, maximum) = GetBounds(data, () => data.Closes
            .Concat(projected)
            .Concat(data.MarketBars.Where(bar => bar.High.HasValue).Select(bar => bar.High!.Value))
            .Concat(data.MarketBars.Where(bar => bar.Low.HasValue).Select(bar => bar.Low!.Value)));

        var xMaximum = data.Closes.Count + data.Impulse.Count - 1;
        var x = Math.Max(0, Math.Min(xMaximum, index));
        var y = x < data.Closes.Count
            ? data.MarketBars.Count == data.Closes.Count && x < data.MarketBars.Count && data.MarketBars[(int)x].Close.HasValue
                ? data.MarketBars[(int)x].Close!.Value
                : data.Closes[(int)x]
            : projected[(int)x - data.Closes.Count];

        MoveCrosshair(chart, "Crosshair vertical", new(x, minimum), new(x, maximum));
        MoveCrosshair(chart, "Crosshair horizontal", new(0, y), new(xMaximum, y));
        return y;
    }

    public static int UpdateVerticalCrosshair(
        CartesianChart chart,
        IReadOnlyList<double?> values,
        double pixelX,
        double pixelY)
    {
        var dataPoint = chart.ScalePixelsToData(new LvcPointD(pixelX, pixelY), 0, 0);
        if (!double.IsFinite(dataPoint.X) || values.Count == 0)
        {
            return -1;
        }

        var index = Math.Max(0, Math.Min(LastPeriod(chart, values.Count), (int)Math.Round(dataPoint.X)));
        UpdateVerticalCrosshair(chart, values, index);
        return index;
    }

    public static void UpdateVerticalCrosshair(
        CartesianChart chart,
        IReadOnlyList<double?> values,
        int index)
    {
        if (values.Count == 0)
        {
            return;
        }

        index = Math.Max(0, Math.Min(LastPeriod(chart, values.Count), index));
        var (minimum, maximum) = GetBounds(values, () => values
            .Where(value => value.HasValue && double.IsFinite(value.Value))
            .Select(value => value!.Value));
        MoveCrosshair(chart, "Crosshair vertical", new(index, minimum), new(index, maximum));
    }

    public static void UpdateVerticalCrosshair(
        CartesianChart chart,
        IndicatorChartMetadata metadata,
        int index)
    {
        if (metadata.PointCount <= 0)
        {
            return;
        }

        index = Math.Max(0, Math.Min(LastPeriod(chart, metadata.PointCount), index));
        var (minimum, maximum) = GetBounds(metadata, () => metadata.Series.SelectMany(GetSeriesNumericValues));
        MoveCrosshair(chart, "Crosshair vertical", new(index, minimum), new(index, maximum));
    }

    // The forecast periods have no volume, but the line must stay under that of the prices.
    private static int LastPeriod(CartesianChart chart, int valueCount) =>
        chart.XAxes.FirstOrDefault()?.MaxLimit is { } limit ? (int)Math.Floor(limit) : valueCount - 1;

    // The bounds of a rendered series never change: they are computed once, not at every pointer move.
    private static (double Minimum, double Maximum) GetBounds(object source, Func<IEnumerable<double>> getValues)
    {
        if (BoundsCache.TryGetValue(source, out var cached))
        {
            return (cached.Item1, cached.Item2);
        }

        var minimum = double.PositiveInfinity;
        var maximum = double.NegativeInfinity;
        foreach (var value in getValues())
        {
            minimum = Math.Min(minimum, value);
            maximum = Math.Max(maximum, value);
        }

        if (minimum > maximum)
        {
            (minimum, maximum) = (0, 1);
        }

        var padding = (maximum - minimum) * 0.05;
        if (padding == 0)
        {
            padding = Math.Max(Math.Abs(minimum) * 0.05, 1);
        }

        minimum -= padding;
        maximum += padding;
        BoundsCache.AddOrUpdate(source, Tuple.Create(minimum, maximum));
        return (minimum, maximum);
    }

    // Only the crosshair changes; replacing the whole series list would rebuild the entire chart.
    private static void MoveCrosshair(CartesianChart chart, string name, ObservablePoint start, ObservablePoint end)
    {
        var crosshair = chart.Series
            .OfType<LineSeries<ObservablePoint>>()
            .FirstOrDefault(series => series.Name == name);
        if (crosshair is null
            || (crosshair.Values is ObservablePoint[] { Length: 2 } current
                && current[0].X == start.X
                && current[0].Y == start.Y))
        {
            return;
        }

        crosshair.Values = new[] { start, end };
    }

    private static IEnumerable<double> GetSeriesNumericValues(ISeries series)
    {
        var valuesProperty = series.GetType().GetProperty("Values");
        if (valuesProperty?.GetValue(series) is not System.Collections.IEnumerable values)
        {
            yield break;
        }

        foreach (var value in values)
        {
            if (value is ObservablePoint { Y: { } number } && double.IsFinite(number))
            {
                yield return number;
            }
        }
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
        // The first point is the latest close, at the end of the history.
        var values = new double?[projectedPrices.Count + 1];
        values[0] = latestClose;
        for (var index = 0; index < projectedPrices.Count; index++)
        {
            if (!matches(impulse[index]))
            {
                continue;
            }

            if (index > 0 && !matches(impulse[index - 1]))
            {
                values[index] = projectedPrices[index - 1];
            }

            values[index + 1] = projectedPrices[index];
        }

        return new LineSeries<ObservablePoint>
        {
            Name = name,
            Values = values
                .Select((value, index) => value.HasValue
                    ? new ObservablePoint(historyCount - 1 + index, value)
                    : new ObservablePoint(null, null))
                .ToArray(),
            Stroke = new SolidColorPaint(color, 2),
            GeometrySize = 0,
            Fill = null
        };
    }

    private static IReadOnlyList<ISeries> CreateCandlestickSeries(IReadOnlyList<MarketBar> bars)
    {
        var wicks = new List<ObservablePoint>();
        var bullishBodies = new List<ObservablePoint>();
        var bearishBodies = new List<ObservablePoint>();

        foreach (var (index, open, high, low, close) in ChartSampling.Bars(bars))
        {
            wicks.Add(new ObservablePoint(index, high));
            wicks.Add(new ObservablePoint(index, low));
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
                Name = UiText.T("Candlesticks - wicks"),
                Values = wicks,
                Stroke = new SolidColorPaint(new SKColor(45, 70, 96), 1),
                GeometrySize = 0,
                Fill = null
            },
            new LineSeries<ObservablePoint>
            {
                Name = UiText.T("Bullish candlesticks"),
                Values = bullishBodies,
                Stroke = new SolidColorPaint(new SKColor(34, 139, 102), 5),
                GeometrySize = 0,
                Fill = null
            },
            new LineSeries<ObservablePoint>
            {
                Name = UiText.T("Bearish candlesticks"),
                Values = bearishBodies,
                Stroke = new SolidColorPaint(new SKColor(211, 47, 47), 5),
                GeometrySize = 0,
                Fill = null
            }
        ];
    }

    private static IReadOnlyList<ISeries> CreateOhlcBarSeries(IReadOnlyList<MarketBar> bars)
    {
        var bullishPoints = new List<ObservablePoint>();
        var bearishPoints = new List<ObservablePoint>();
        var tickWidth = 0.18 * ChartSampling.Step(bars.Count);
        foreach (var (index, open, high, low, close) in ChartSampling.Bars(bars))
        {
            var points = close >= open ? bullishPoints : bearishPoints;

            points.Add(new ObservablePoint(index, high));
            points.Add(new ObservablePoint(index, low));
            points.Add(new ObservablePoint(null, null));
            points.Add(new ObservablePoint(index - tickWidth, open));
            points.Add(new ObservablePoint(index, open));
            points.Add(new ObservablePoint(null, null));
            points.Add(new ObservablePoint(index, close));
            points.Add(new ObservablePoint(index + tickWidth, close));
            points.Add(new ObservablePoint(null, null));
        }

        return
        [
            new LineSeries<ObservablePoint>
            {
                Name = UiText.T("Positive OHLC"),
                Values = bullishPoints,
                Stroke = new SolidColorPaint(new SKColor(34, 139, 102), 1.5f),
                GeometrySize = 0,
                Fill = null
            },
            new LineSeries<ObservablePoint>
            {
                Name = UiText.T("Negative OHLC"),
                Values = bearishPoints,
                Stroke = new SolidColorPaint(new SKColor(211, 47, 47), 1.5f),
                GeometrySize = 0,
                Fill = null
            }
        ];
    }

    private static Axis[] CreateAxes(IReadOnlyList<string> labels, int historyCount) =>
    [
        new Axis
        {
            Labels = labels.ToArray(),
            LabelsRotation = 0,
            TextSize = 10,
            LabelsPaint = new SolidColorPaint(AxisColor),
            MinLimit = -0.5,
            MaxLimit = labels.Count - 0.5,
            // Columns that represent several bars must be as wide as these bars.
            UnitWidth = ChartSampling.Step(historyCount)
        }
    ];

    private static Axis[] CreateValueAxes() =>
    [
        new Axis
        {
            TextSize = 9,
            LabelsPaint = new SolidColorPaint(AxisColor),
            SeparatorsPaint = new SolidColorPaint(GridColor, 1)
        }
    ];

    /// <summary>On a low chart, two to four round labels: more would cover each other.</summary>
    private static Axis[] CreateLowChartValueAxes(IEnumerable<double> values, bool fromZero)
    {
        var axes = CreateValueAxes();
        var known = values.Where(double.IsFinite).ToArray();
        if (known.Length == 0)
        {
            return axes;
        }

        var minimum = fromZero ? Math.Min(0, known.Min()) : known.Min();
        var maximum = fromZero ? Math.Max(0, known.Max()) : known.Max();
        var range = maximum - minimum;
        if (range <= 0 || !double.IsFinite(range))
        {
            return axes;
        }

        var power = Math.Pow(10, Math.Floor(Math.Log10(range / 2)));
        var digit = range / 2 / power;
        var step = (digit >= 5 ? 5 : digit >= 2 ? 2 : 1) * power;
        var labels = new List<double>();
        for (var multiple = Math.Ceiling(minimum / step); multiple * step <= maximum; multiple++)
        {
            labels.Add(multiple * step);
        }

        axes[0].MinLimit = minimum < 0 || !fromZero ? minimum - range * 0.05 : minimum;
        axes[0].MaxLimit = maximum + range * 0.05;
        axes[0].CustomSeparators = labels;
        return axes;
    }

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
