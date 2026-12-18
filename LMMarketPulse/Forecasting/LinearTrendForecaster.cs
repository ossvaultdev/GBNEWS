using System;
using System.Collections.Generic;
using System.Linq;

namespace LMMarketPulse.Forecasting;

public static class LinearTrendForecaster
{
    public static IReadOnlyList<double> Forecast(IReadOnlyList<double> observations, int steps)
    {
        ArgumentNullException.ThrowIfNull(observations);

        if (observations.Count < 2)
        {
            throw new ArgumentException("La série doit contenir au moins deux valeurs.", nameof(observations));
        }

        if (steps is < 1 or > 24)
        {
            throw new ArgumentOutOfRangeException(nameof(steps), "L’horizon doit être compris entre 1 et 24.");
        }

        var maxMagnitude = 0d;
        foreach (var observation in observations)
        {
            if (!double.IsFinite(observation))
            {
                throw new ArgumentException("Toutes les valeurs doivent être des nombres finis.", nameof(observations));
            }

            maxMagnitude = Math.Max(maxMagnitude, Math.Abs(observation));
        }

        var scale = maxMagnitude == 0 ? 1 : maxMagnitude;
        var mean = observations.Average(value => value / scale);
        var meanIndex = (observations.Count - 1) / 2d;
        var covariance = 0d;
        var variance = 0d;

        for (var index = 0; index < observations.Count; index++)
        {
            var centeredIndex = index - meanIndex;
            covariance += centeredIndex * (observations[index] / scale - mean);
            variance += centeredIndex * centeredIndex;
        }

        var slope = covariance / variance;
        var forecasts = new double[steps];

        for (var step = 0; step < steps; step++)
        {
            var forecast = (mean + slope * (observations.Count + step - meanIndex)) * scale;
            if (!double.IsFinite(forecast))
            {
                throw new InvalidOperationException("La prévision dépasse la plage numérique prise en charge.");
            }

            forecasts[step] = forecast;
        }

        return forecasts;
    }
}
