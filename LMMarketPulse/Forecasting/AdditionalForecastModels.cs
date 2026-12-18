using System;
using System.Collections.Generic;
using System.Linq;

namespace LMMarketPulse.Forecasting;

public static class AdditionalForecastModels
{
    private const double HoltLevelSmoothing = 0.5;
    private const double HoltTrendSmoothing = 0.3;

    public static IReadOnlyList<double> MovingAverage(IReadOnlyList<double> observations, int steps)
    {
        Validate(observations, steps, minimumCount: 2);

        var window = Math.Min(5, observations.Count);
        var start = observations.Count - window;
        var scale = observations.Skip(start).Max(value => Math.Abs(value));
        var average = scale == 0
            ? 0
            : observations.Skip(start).Average(value => value / scale) * scale;
        return Enumerable.Repeat(average, steps).ToArray();
    }

    public static IReadOnlyList<double> Holt(IReadOnlyList<double> observations, int steps)
    {
        Validate(observations, steps, minimumCount: 2);

        var level = observations[0];
        var trend = observations[1] - observations[0];
        EnsureFinite(level, trend);

        for (var index = 1; index < observations.Count; index++)
        {
            var previousLevel = level;
            level = HoltLevelSmoothing * observations[index]
                + (1 - HoltLevelSmoothing) * (level + trend);
            trend = HoltTrendSmoothing * (level - previousLevel)
                + (1 - HoltTrendSmoothing) * trend;
            EnsureFinite(level, trend);
        }

        var forecasts = new double[steps];
        for (var step = 0; step < steps; step++)
        {
            forecasts[step] = level + (step + 1) * trend;
            EnsureFinite(forecasts[step]);
        }

        return forecasts;
    }

    public static IReadOnlyList<double> Arima110(IReadOnlyList<double> observations, int steps)
    {
        Validate(observations, steps, minimumCount: 3);

        var differences = new double[observations.Count - 1];
        for (var index = 0; index < differences.Length; index++)
        {
            differences[index] = observations[index + 1] - observations[index];
            EnsureFinite(differences[index]);
        }

        var covariance = 0d;
        var lagVariance = 0d;
        for (var index = 1; index < differences.Length; index++)
        {
            covariance += differences[index] * differences[index - 1];
            lagVariance += differences[index - 1] * differences[index - 1];
        }

        EnsureFinite(covariance, lagVariance);
        var coefficient = lagVariance == 0
            ? 0
            : Math.Clamp(covariance / lagVariance, -0.98, 0.98);
        EnsureFinite(coefficient);

        var forecasts = new double[steps];
        var level = observations[^1];
        var nextDifference = differences[^1];
        for (var step = 0; step < steps; step++)
        {
            nextDifference *= coefficient;
            level += nextDifference;
            EnsureFinite(nextDifference, level);
            forecasts[step] = level;
        }

        return forecasts;
    }

    private static void Validate(
        IReadOnlyList<double> observations,
        int steps,
        int minimumCount)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Count < minimumCount)
        {
            throw new InvalidOperationException(
                $"Ce modèle nécessite au moins {minimumCount} observations.");
        }

        if (steps is < 1 or > 24)
        {
            throw new InvalidOperationException("L’horizon doit être compris entre 1 et 24.");
        }

        if (observations.Any(value => !double.IsFinite(value)))
        {
            throw new InvalidOperationException("Toutes les observations doivent être des nombres finis.");
        }
    }

    private static void EnsureFinite(params double[] values)
    {
        if (values.Any(value => !double.IsFinite(value)))
        {
            throw new InvalidOperationException("Le calcul du modèle a dépassé la plage numérique prise en charge.");
        }
    }
}
