using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LMMarketPulse.MarketData;
using SkiaSharp;

namespace LMMarketPulse.Forecasting;

public static class TechnicalIndicatorChartFactory
{
    public static IReadOnlyList<ForecastChartPanel> Create(
        IReadOnlyList<double> closes,
        IReadOnlyList<MarketBar> marketBars,
        bool showEma,
        int emaFast,
        int emaSlow,
        bool showStochastic,
        int stochasticLookback,
        int stochasticKSmoothing,
        int stochasticDSmoothing,
        bool showMacd,
        int macdFast,
        int macdSlow,
        int macdSignal,
        bool showRsi,
        int rsiPeriod,
        bool showIchimoku,
        int ichimokuConversion,
        int ichimokuBase,
        int ichimokuSpanB,
        bool showDmi,
        int dmiPeriod,
        bool showAdx,
        int adxPeriod)
    {
        var panels = new List<ForecastChartPanel>();
        if (showEma)
        {
            var fast = Ema(closes, emaFast);
            var slow = Ema(closes, emaSlow);
            panels.Add(CreatePanel(
                $"EMA ({emaFast}/{emaSlow})",
                closes.Count,
                marketBars,
                Line("EMA rapide", fast, new SKColor(23, 74, 126)),
                Line("EMA lente", slow, new SKColor(221, 110, 31))));
        }

        if (showStochastic)
        {
            var bars = GetOhlcBars(marketBars);
            var (k, d) = Stochastic(bars, stochasticLookback, stochasticKSmoothing, stochasticDSmoothing);
            panels.Add(CreatePanel(
                $"Stochastic ({stochasticLookback},{stochasticKSmoothing},{stochasticDSmoothing})",
                bars.Length,
                marketBars,
                Line("%K", k, new SKColor(23, 74, 126)),
                Line("%D", d, new SKColor(221, 110, 31))));
        }

        if (showMacd)
        {
            var (macd, signal) = Macd(closes, macdFast, macdSlow, macdSignal);
            var histogram = macd.Zip(signal, (value, signalValue) => value - signalValue).ToArray();
            panels.Add(CreatePanel(
                $"MACD ({macdFast}/{macdSlow}/{macdSignal})",
                closes.Count,
                marketBars,
                Line("MACD", macd, new SKColor(23, 74, 126)),
                Line("Signal", signal, new SKColor(221, 110, 31)),
                Columns("Histogramme", histogram, new SKColor(83, 145, 190))));
        }

        if (showRsi)
        {
            panels.Add(CreatePanel(
                $"RSI ({rsiPeriod})",
                closes.Count,
                marketBars,
                Line("RSI", Rsi(closes, rsiPeriod), new SKColor(123, 92, 176))));
        }

        if (showIchimoku)
        {
            var bars = GetOhlcBars(marketBars);
            var (conversion, baseline, spanA, spanB) =
                Ichimoku(bars, ichimokuConversion, ichimokuBase, ichimokuSpanB);
            panels.Add(CreatePanel(
                $"Ichimoku ({ichimokuConversion}/{ichimokuBase}/{ichimokuSpanB})",
                bars.Length,
                marketBars,
                Line("Conversion", conversion, new SKColor(23, 74, 126)),
                Line("Base", baseline, new SKColor(221, 110, 31)),
                Line("Span A", spanA, new SKColor(34, 139, 102)),
                Line("Span B", spanB, new SKColor(176, 76, 76))));
        }

        if (showDmi)
        {
            var bars = GetOhlcBars(marketBars);
            var (plusDi, minusDi, _) = Dmi(bars, dmiPeriod);
            panels.Add(CreatePanel(
                $"DMI ({dmiPeriod})",
                bars.Length,
                marketBars,
                Line($"+DI ({dmiPeriod})", plusDi, new SKColor(23, 74, 126)),
                Line($"-DI ({dmiPeriod})", minusDi, new SKColor(221, 110, 31))));
        }

        if (showAdx)
        {
            var bars = GetOhlcBars(marketBars);
            var (_, _, adx) = Dmi(bars, adxPeriod);
            panels.Add(CreatePanel(
                $"ADX ({adxPeriod})",
                bars.Length,
                marketBars,
                Line($"ADX ({adxPeriod})", adx, new SKColor(123, 92, 176))));
        }

        return panels;
    }

    private static ForecastChartPanel CreatePanel(
        string title,
        int count,
        IReadOnlyList<MarketBar> bars,
        params ISeries[] series)
    {
        var labels = new string[count];
        for (var index = 0; index < count; index++)
        {
            labels[index] = bars.Count == count
                ? bars[index].Timestamp.ToLocalTime().ToString("dd/MM", CultureInfo.GetCultureInfo("fr-FR"))
                : (index + 1).ToString(CultureInfo.InvariantCulture);
        }

        return new ForecastChartPanel(title, series, labels);
    }

    private static LineSeries<double?> Line(
        string name,
        IReadOnlyList<double?> values,
        SKColor color) =>
        new()
        {
            Name = name,
            Values = values.ToArray(),
            Stroke = new SolidColorPaint(color, 2),
            GeometrySize = 0,
            Fill = null
        };

    private static LineSeries<double?> Line(
        string name,
        IReadOnlyList<double> values,
        SKColor color) =>
        Line(name, values.Select(value => (double?)value).ToArray(), color);

    private static ColumnSeries<double?> Columns(
        string name,
        IReadOnlyList<double> values,
        SKColor color) =>
        new()
        {
            Name = name,
            Values = values.Select(value => (double?)value).ToArray(),
            Fill = new SolidColorPaint(color),
            Stroke = null,
            Padding = 1,
            MaxBarWidth = 40
        };

    private static double[] Ema(IReadOnlyList<double> values, int period)
    {
        var result = new double[values.Count];
        result[0] = values[0];
        var alpha = 2d / (period + 1);
        for (var index = 1; index < values.Count; index++)
        {
            result[index] = alpha * values[index] + (1 - alpha) * result[index - 1];
        }

        return result;
    }

    private static IReadOnlyList<double?> Rsi(IReadOnlyList<double> closes, int period)
    {
        var result = new double?[closes.Count];
        var gains = 0d;
        var losses = 0d;
        for (var index = 1; index <= period; index++)
        {
            var change = closes[index] - closes[index - 1];
            gains += Math.Max(change, 0);
            losses += Math.Max(-change, 0);
        }

        var averageGain = gains / period;
        var averageLoss = losses / period;
        result[period] = CalculateRsi(averageGain, averageLoss);
        for (var index = period + 1; index < closes.Count; index++)
        {
            var change = closes[index] - closes[index - 1];
            averageGain = (averageGain * (period - 1) + Math.Max(change, 0)) / period;
            averageLoss = (averageLoss * (period - 1) + Math.Max(-change, 0)) / period;
            result[index] = CalculateRsi(averageGain, averageLoss);
        }

        return result;
    }

    private static double CalculateRsi(double averageGain, double averageLoss) =>
        averageGain == 0 && averageLoss == 0
            ? 50
            : averageLoss == 0
                ? 100
                : averageGain == 0
                    ? 0
                    : 100 - 100 / (1 + averageGain / averageLoss);

    private static (double?[] K, double?[] D) Stochastic(
        IReadOnlyList<PriceBar> bars,
        int lookback,
        int kSmoothing,
        int dSmoothing)
    {
        var fastK = new double?[bars.Count];
        for (var index = lookback - 1; index < bars.Count; index++)
        {
            var window = bars.Skip(index - lookback + 1).Take(lookback).ToArray();
            var highest = window.Max(bar => bar.High);
            var lowest = window.Min(bar => bar.Low);
            fastK[index] = highest == lowest
                ? 50
                : (bars[index].Close - lowest) / (highest - lowest) * 100;
        }

        var k = new double?[bars.Count];
        for (var index = lookback + kSmoothing - 2; index < bars.Count; index++)
        {
            k[index] = fastK.Skip(index - kSmoothing + 1).Take(kSmoothing).Average(value => value!.Value);
        }

        var d = new double?[bars.Count];
        for (var index = lookback + kSmoothing + dSmoothing - 3; index < bars.Count; index++)
        {
            d[index] = k.Skip(index - dSmoothing + 1).Take(dSmoothing).Average(value => value!.Value);
        }

        return (k, d);
    }

    private static (double[] Macd, double[] Signal) Macd(
        IReadOnlyList<double> closes,
        int fastPeriod,
        int slowPeriod,
        int signalPeriod)
    {
        var fast = Ema(closes, fastPeriod);
        var slow = Ema(closes, slowPeriod);
        var macd = Enumerable.Range(0, closes.Count).Select(index => fast[index] - slow[index]).ToArray();
        return (macd, Ema(macd, signalPeriod));
    }

    private static (double?[] Conversion, double?[] Base, double?[] SpanA, double?[] SpanB) Ichimoku(
        IReadOnlyList<PriceBar> bars,
        int conversionPeriod,
        int basePeriod,
        int spanBPeriod)
    {
        var conversion = MidpointSeries(bars, conversionPeriod);
        var baseline = MidpointSeries(bars, basePeriod);
        var spanB = MidpointSeries(bars, spanBPeriod);
        var spanA = new double?[bars.Count];
        for (var index = 0; index < bars.Count; index++)
        {
            if (conversion[index].HasValue && baseline[index].HasValue)
            {
                spanA[index] = (conversion[index]!.Value + baseline[index]!.Value) / 2;
            }
        }

        return (conversion, baseline, spanA, spanB);
    }

    private static double?[] MidpointSeries(IReadOnlyList<PriceBar> bars, int period)
    {
        var values = new double?[bars.Count];
        for (var index = period - 1; index < bars.Count; index++)
        {
            var window = bars.Skip(index - period + 1).Take(period).ToArray();
            values[index] = (window.Max(bar => bar.High) + window.Min(bar => bar.Low)) / 2;
        }

        return values;
    }

    private static (double?[] PlusDi, double?[] MinusDi, double?[] Adx) Dmi(
        IReadOnlyList<PriceBar> bars,
        int period)
    {
        var ranges = new double[bars.Count];
        var positive = new double[bars.Count];
        var negative = new double[bars.Count];
        for (var index = 1; index < bars.Count; index++)
        {
            var up = bars[index].High - bars[index - 1].High;
            var down = bars[index - 1].Low - bars[index].Low;
            positive[index] = up > down && up > 0 ? up : 0;
            negative[index] = down > up && down > 0 ? down : 0;
            ranges[index] = Math.Max(
                bars[index].High - bars[index].Low,
                Math.Max(
                    Math.Abs(bars[index].High - bars[index - 1].Close),
                    Math.Abs(bars[index].Low - bars[index - 1].Close)));
        }

        var plusDi = new double?[bars.Count];
        var minusDi = new double?[bars.Count];
        var dx = new double?[bars.Count];
        var smoothedRange = 0d;
        var smoothedPositive = 0d;
        var smoothedNegative = 0d;
        for (var index = 1; index <= period && index < bars.Count; index++)
        {
            smoothedRange += ranges[index];
            smoothedPositive += positive[index];
            smoothedNegative += negative[index];
        }

        if (bars.Count <= period)
        {
            return (plusDi, minusDi, new double?[bars.Count]);
        }

        var adxSeries = new double?[bars.Count];
        for (var index = period; index < bars.Count; index++)
        {
            if (index > period)
            {
                smoothedRange = smoothedRange - smoothedRange / period + ranges[index];
                smoothedPositive = smoothedPositive - smoothedPositive / period + positive[index];
                smoothedNegative = smoothedNegative - smoothedNegative / period + negative[index];
            }

            if (smoothedRange != 0)
            {
                plusDi[index] = 100 * smoothedPositive / smoothedRange;
                minusDi[index] = 100 * smoothedNegative / smoothedRange;
            }
            else
            {
                plusDi[index] = 0;
                minusDi[index] = 0;
            }

            var total = plusDi[index]!.Value + minusDi[index]!.Value;
            dx[index] = total == 0
                ? 0
                : 100 * Math.Abs(plusDi[index]!.Value - minusDi[index]!.Value) / total;
        }

        if (bars.Count >= period * 2)
        {
            var firstAdxIndex = period * 2 - 1;
            var adx = Enumerable.Range(period, period).Average(index => dx[index]!.Value);
            adxSeries[firstAdxIndex] = adx;
            for (var index = firstAdxIndex + 1; index < bars.Count; index++)
            {
                adx = (adx * (period - 1) + dx[index]!.Value) / period;
                adxSeries[index] = adx;
            }
        }

        return (plusDi, minusDi, adxSeries);
    }

    private static PriceBar[] GetOhlcBars(IReadOnlyList<MarketBar> marketBars) =>
        marketBars
            .Where(bar => bar.High.HasValue && bar.Low.HasValue && bar.Close.HasValue)
            .Select(bar => new PriceBar(bar.High!.Value, bar.Low!.Value, bar.Close!.Value))
            .ToArray();

    private sealed record PriceBar(double High, double Low, double Close);
}
