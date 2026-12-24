using System;
using System.Collections.Generic;
using LiveChartsCore.Defaults;
using LMMarketPulse.MarketData;

namespace LMMarketPulse.Forecasting;

/// <summary>
/// Reduces long series to what a chart can show. Points keep their original index as X value,
/// so labels, crosshairs and markers stay aligned. Short series are left complete.
/// </summary>
internal static class ChartSampling
{
    private const int MaximumBuckets = 800;

    public static int Step(int count) => Math.Max(1, (count + MaximumBuckets - 1) / MaximumBuckets);

    /// <summary>Keeps the lowest and highest value of each bucket, so that no extreme disappears.</summary>
    public static List<ObservablePoint> Line(IReadOnlyList<double?> values)
    {
        var step = Step(values.Count);
        var points = new List<ObservablePoint>(Math.Min(values.Count, MaximumBuckets * 2));
        for (var start = 0; start < values.Count; start += step)
        {
            int lowest = -1, highest = -1;
            for (var index = start; index < Math.Min(start + step, values.Count); index++)
            {
                if (values[index] is not { } value) continue;
                if (lowest < 0 || value < values[lowest]) lowest = index;
                if (highest < 0 || value > values[highest]) highest = index;
            }

            if (lowest < 0)
            {
                points.Add(new ObservablePoint(null, null));
                continue;
            }

            var first = Math.Min(lowest, highest);
            var last = Math.Max(lowest, highest);
            points.Add(new ObservablePoint(first, values[first]));
            if (last != first) points.Add(new ObservablePoint(last, values[last]));
        }

        return points;
    }

    /// <summary>Keeps the value with the largest magnitude of each bucket.</summary>
    public static List<ObservablePoint> Columns(IReadOnlyList<double?> values)
    {
        var step = Step(values.Count);
        var points = new List<ObservablePoint>(Math.Min(values.Count, MaximumBuckets));
        for (var start = 0; start < values.Count; start += step)
        {
            double? largest = null;
            for (var index = start; index < Math.Min(start + step, values.Count); index++)
            {
                if (values[index] is { } value && (largest is null || Math.Abs(value) > Math.Abs(largest.Value)))
                {
                    largest = value;
                }
            }

            if (largest.HasValue) points.Add(new ObservablePoint(start + (step - 1) / 2d, largest));
        }

        return points;
    }

    /// <summary>Merges each bucket into one bar. Every bar must have complete OHLC values.</summary>
    public static List<(double X, double Open, double High, double Low, double Close)> Bars(
        IReadOnlyList<MarketBar> bars)
    {
        var step = Step(bars.Count);
        var result = new List<(double X, double Open, double High, double Low, double Close)>();
        for (var start = 0; start < bars.Count; start += step)
        {
            var end = Math.Min(start + step, bars.Count);
            var high = double.MinValue;
            var low = double.MaxValue;
            for (var index = start; index < end; index++)
            {
                high = Math.Max(high, bars[index].High!.Value);
                low = Math.Min(low, bars[index].Low!.Value);
            }

            result.Add((start + (step - 1) / 2d, bars[start].Open!.Value, high, low, bars[end - 1].Close!.Value));
        }

        return result;
    }
}
