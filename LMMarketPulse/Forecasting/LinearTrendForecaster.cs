using System;
using System.Collections.Generic;
using System.Linq;

namespace LMMarketPulse.Forecasting;

public static class LinearTrendForecaster
{
    public static IReadOnlyList<double> Forecast(
        IReadOnlyList<double> observations,
        int steps,
        int window = 0)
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

        if (window != 0 && (window < 2 || window > observations.Count))
        {
            throw new ArgumentOutOfRangeException(
                nameof(window),
                "La fenêtre doit être égale à 0 (toute la série) ou comprise entre 2 et le nombre d’observations.");
        }

        var startIndex = window == 0 ? 0 : observations.Count - window;
        var count = observations.Count - startIndex;
        var maxMagnitude = 0d;
        for (var index = 0; index < observations.Count; index++)
        {
            if (!double.IsFinite(observations[index]))
            {
                throw new ArgumentException("Toutes les valeurs doivent être des nombres finis.", nameof(observations));
            }

            if (index >= startIndex)
            {
                maxMagnitude = Math.Max(maxMagnitude, Math.Abs(observations[index]));
            }
        }

        var scale = maxMagnitude == 0 ? 1 : maxMagnitude;
        var mean = observations.Skip(startIndex).Average(value => value / scale);
        var meanIndex = (count - 1) / 2d;
        var covariance = 0d;
        var variance = 0d;

        for (var index = 0; index < count; index++)
        {
            var centeredIndex = index - meanIndex;
            covariance += centeredIndex * (observations[startIndex + index] / scale - mean);
            variance += centeredIndex * centeredIndex;
        }

        var slope = covariance / variance;
        var forecasts = new double[steps];

        for (var step = 0; step < steps; step++)
        {
            var forecast = (mean + slope * (count + step - meanIndex)) * scale;
            if (!double.IsFinite(forecast))
            {
                throw new InvalidOperationException("La prévision dépasse la plage numérique prise en charge.");
            }

            forecasts[step] = forecast;
        }

        return forecasts;
    }
}
