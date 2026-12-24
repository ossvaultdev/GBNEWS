using System;
using System.Collections.Generic;
using System.Linq;

namespace LMMarketPulse.Forecasting;

public static class AdditionalForecastModels
{
    public static IReadOnlyList<double> MovingAverage(
        IReadOnlyList<double> observations,
        int steps,
        int period = 5)
    {
        Validate(observations, steps, minimumCount: 2);

        if (period < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(period), "La période doit être positive.");
        }

        var window = Math.Min(period, observations.Count);
        var start = observations.Count - window;
        var scale = observations.Skip(start).Max(value => Math.Abs(value));
        var average = scale == 0
            ? 0
            : observations.Skip(start).Average(value => value / scale) * scale;
        return Enumerable.Repeat(average, steps).ToArray();
    }

    public static IReadOnlyList<double> Holt(
        IReadOnlyList<double> observations,
        int steps,
        double levelSmoothing = 0.5,
        double trendSmoothing = 0.3)
    {
        Validate(observations, steps, minimumCount: 2);
        if (!double.IsFinite(levelSmoothing) || levelSmoothing is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(levelSmoothing),
                "Le paramètre alpha doit être compris entre 0 et 1.");
        }

        if (!double.IsFinite(trendSmoothing) || trendSmoothing is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(trendSmoothing),
                "Le paramètre beta doit être compris entre 0 et 1.");
        }

        var level = observations[0];
        var trend = observations[1] - observations[0];
        EnsureFinite(level, trend);

        for (var index = 1; index < observations.Count; index++)
        {
            var previousLevel = level;
            level = levelSmoothing * observations[index]
                + (1 - levelSmoothing) * (level + trend);
            trend = trendSmoothing * (level - previousLevel)
                + (1 - trendSmoothing) * trend;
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

    public static IReadOnlyList<double> Arima110(
        IReadOnlyList<double> observations,
        int steps,
        int estimationWindow = 0)
    {
        Validate(observations, steps, minimumCount: 3);
        if (estimationWindow != 0
            && (estimationWindow < 3 || estimationWindow > observations.Count))
        {
            throw new ArgumentOutOfRangeException(
                nameof(estimationWindow),
                "La fenêtre d’estimation doit être égale à 0 (toute la série) ou comprise entre 3 et le nombre d’observations.");
        }

        var startIndex = estimationWindow == 0
            ? 0
            : observations.Count - estimationWindow;
        var differences = new double[observations.Count - startIndex - 1];
        for (var index = 0; index < differences.Length; index++)
        {
            differences[index] = observations[startIndex + index + 1] - observations[startIndex + index];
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

    private static void EnsureFinite(params ReadOnlySpan<double> values)
    {
        foreach (var value in values)
        {
            if (!double.IsFinite(value))
            {
                throw new InvalidOperationException("Le calcul du modèle a dépassé la plage numérique prise en charge.");
            }
        }
    }
}
