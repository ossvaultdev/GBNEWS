using System;
using System.Collections.Generic;

namespace LMMarketPulse.Forecasting;

/// <summary>Sliding-window calculations whose cost does not depend on the window size.</summary>
internal static class RollingWindow
{
    public static double[] Max(IReadOnlyList<double> values, int period) => Extreme(values, period, 1);

    public static double[] Min(IReadOnlyList<double> values, int period) => Extreme(values, period, -1);

    /// <summary>Average of the last <paramref name="period"/> values, or of the available ones at the start.</summary>
    public static double[] Average(IReadOnlyList<double> values, int period)
    {
        var result = new double[values.Count];
        var sum = 0d;
        var correction = 0d;
        for (var index = 0; index < values.Count; index++)
        {
            Add(values[index]);
            if (index >= period) Add(-values[index - period]);
            result[index] = (sum + correction) / Math.Min(period, index + 1);
        }

        return result;

        // Neumaier summation keeps the rounding error from growing along the series.
        void Add(double value)
        {
            var next = sum + value;
            correction += Math.Abs(sum) >= Math.Abs(value) ? sum - next + value : value - next + sum;
            sum = next;
        }
    }

    // Monotonic queue: each index enters and leaves the queue once.
    private static double[] Extreme(IReadOnlyList<double> values, int period, int sign)
    {
        var result = new double[values.Count];
        var queue = new int[values.Count];
        int head = 0, tail = 0;
        for (var index = 0; index < values.Count; index++)
        {
            while (tail > head && sign * values[queue[tail - 1]] <= sign * values[index]) tail--;
            queue[tail++] = index;
            if (queue[head] <= index - period) head++;
            result[index] = values[queue[head]];
        }

        return result;
    }
}
