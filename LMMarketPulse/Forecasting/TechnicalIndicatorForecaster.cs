using System;
using System.Collections.Generic;
using System.Linq;
using LMMarketPulse.MarketData;

namespace LMMarketPulse.Forecasting;

public sealed record TechnicalIndicatorProjection(
    IReadOnlyList<double> Values,
    double Signal);

public static class TechnicalIndicatorForecaster
{
    private const int ProjectionMovementWindow = 14;

    public static TechnicalIndicatorProjection Ema(
        IReadOnlyList<double> closes,
        int steps)
    {
        ValidateCloses(closes, steps, minimumCount: 26, "EMA (12/26)");
        var fast = ExponentialMovingAverage(closes, 12);
        var slow = ExponentialMovingAverage(closes, 26);
        return Project(closes, steps, Math.Sign(fast[^1] - slow[^1]));
    }

    public static TechnicalIndicatorProjection Stochastic(
        IReadOnlyList<MarketBar> marketBars,
        IReadOnlyList<double> closes,
        int steps)
    {
        const int lookback = 14;
        const int smoothing = 3;
        ValidateCloses(closes, steps, minimumCount: lookback + 2 * smoothing - 2, "Stochastic (14,3,3)");
        var bars = GetPriceBars(marketBars, lookback + 2 * smoothing - 2, "Stochastic");
        var fastK = new double[bars.Length];
        for (var index = lookback - 1; index < bars.Length; index++)
        {
            var window = bars.Skip(index - lookback + 1).Take(lookback).ToArray();
            var highestHigh = window.Max(bar => bar.High);
            var lowestLow = window.Min(bar => bar.Low);
            var range = highestHigh - lowestLow;
            fastK[index] = range == 0
                ? 50
                : (bars[index].Close - lowestLow) / range * 100;
            EnsureFinite(fastK[index]);
        }

        var slowK = new double[bars.Length];
        var firstSlowKIndex = lookback + smoothing - 2;
        for (var index = firstSlowKIndex; index < bars.Length; index++)
        {
            slowK[index] = Mean(fastK, index - smoothing + 1, smoothing);
        }

        var slowD = new double[bars.Length];
        var firstSlowDIndex = firstSlowKIndex + smoothing - 1;
        for (var index = firstSlowDIndex; index < bars.Length; index++)
        {
            slowD[index] = Mean(slowK, index - smoothing + 1, smoothing);
        }

        var currentK = slowK[^1];
        var currentD = slowD[^1];
        var signal = currentK <= 20
            ? 1
            : currentK >= 80
                ? -1
                : currentK > currentD
                    ? 0.5
                    : currentK < currentD
                        ? -0.5
                        : 0;
        return Project(closes, steps, signal);
    }

    public static TechnicalIndicatorProjection Macd(
        IReadOnlyList<double> closes,
        int steps)
    {
        ValidateCloses(closes, steps, minimumCount: 34, "MACD (12/26/9)");
        var fast = ExponentialMovingAverage(closes, 12);
        var slow = ExponentialMovingAverage(closes, 26);
        var macd = Enumerable.Range(0, closes.Count)
            .Select(index => fast[index] - slow[index])
            .ToArray();
        var signalLine = ExponentialMovingAverage(macd, 9);
        return Project(closes, steps, Math.Sign(macd[^1] - signalLine[^1]));
    }

    public static TechnicalIndicatorProjection Rsi(
        IReadOnlyList<double> closes,
        int steps)
    {
        const int period = 14;
        ValidateCloses(closes, steps, minimumCount: period + 1, "RSI (14)");

        var averageGain = 0d;
        var averageLoss = 0d;
        for (var index = 1; index <= period; index++)
        {
            var change = closes[index] - closes[index - 1];
            EnsureFinite(change);
            averageGain += Math.Max(change, 0);
            averageLoss += Math.Max(-change, 0);
        }

        averageGain /= period;
        averageLoss /= period;
        for (var index = period + 1; index < closes.Count; index++)
        {
            var change = closes[index] - closes[index - 1];
            EnsureFinite(change);
            averageGain = (averageGain * (period - 1) + Math.Max(change, 0)) / period;
            averageLoss = (averageLoss * (period - 1) + Math.Max(-change, 0)) / period;
        }

        var rsi = averageGain == 0 && averageLoss == 0
            ? 50
            : averageLoss == 0
                ? 100
                : averageGain == 0
                    ? 0
                    : 100 - 100 / (1 + averageGain / averageLoss);
        var signal = rsi <= 30
            ? 1
            : rsi >= 70
                ? -1
                : 0;
        return Project(closes, steps, signal);
    }

    public static TechnicalIndicatorProjection Ichimoku(
        IReadOnlyList<MarketBar> marketBars,
        IReadOnlyList<double> closes,
        int steps)
    {
        const int conversionPeriod = 9;
        const int basePeriod = 26;
        const int spanBPeriod = 52;
        ValidateCloses(closes, steps, minimumCount: spanBPeriod, "Ichimoku (9/26/52)");
        var bars = GetPriceBars(marketBars, spanBPeriod, "Ichimoku");
        var conversionLine = Midpoint(bars, conversionPeriod);
        var baseLine = Midpoint(bars, basePeriod);
        var leadingSpanA = (conversionLine + baseLine) / 2;
        var leadingSpanB = Midpoint(bars, spanBPeriod);
        var latestClose = bars[^1].Close;
        var cloudTop = Math.Max(leadingSpanA, leadingSpanB);
        var cloudBottom = Math.Min(leadingSpanA, leadingSpanB);
        var signal = latestClose > cloudTop && conversionLine > baseLine
            ? 1
            : latestClose < cloudBottom && conversionLine < baseLine
                ? -1
                : 0;
        return Project(closes, steps, signal);
    }

    public static TechnicalIndicatorProjection Dmi(
        IReadOnlyList<MarketBar> marketBars,
        IReadOnlyList<double> closes,
        int steps)
    {
        ValidateCloses(closes, steps, minimumCount: 15, "DMI (14)");
        var snapshot = CalculateDmi(marketBars, requireAdx: false);
        var total = snapshot.PlusDi + snapshot.MinusDi;
        var signal = total == 0
            ? 0
            : (snapshot.PlusDi - snapshot.MinusDi) / total;
        return Project(closes, steps, signal);
    }

    public static TechnicalIndicatorProjection Adx(
        IReadOnlyList<MarketBar> marketBars,
        IReadOnlyList<double> closes,
        int steps)
    {
        ValidateCloses(closes, steps, minimumCount: 28, "ADX (14)");
        var snapshot = CalculateDmi(marketBars, requireAdx: true);
        var trendStrength = Math.Clamp((snapshot.Adx - 25) / 25, 0, 1);
        var direction = Math.Sign(snapshot.PlusDi - snapshot.MinusDi);
        return Project(closes, steps, direction * trendStrength);
    }

    private static TechnicalIndicatorProjection Project(
        IReadOnlyList<double> closes,
        int steps,
        double signal)
    {
        ValidateCloses(closes, steps, minimumCount: 2, "Indicateur technique");
        if (!double.IsFinite(signal) || signal is < -1 or > 1)
        {
            throw new InvalidOperationException("Le signal technique calculé est invalide.");
        }

        var firstDifferenceIndex = Math.Max(1, closes.Count - ProjectionMovementWindow);
        var movements = new double[closes.Count - firstDifferenceIndex];
        for (var index = firstDifferenceIndex; index < closes.Count; index++)
        {
            movements[index - firstDifferenceIndex] = Math.Abs(closes[index] - closes[index - 1]);
            EnsureFinite(movements[index - firstDifferenceIndex]);
        }

        var maximumMovement = movements.Max();
        var averageMovement = maximumMovement == 0
            ? 0
            : movements.Average(movement => movement / maximumMovement) * maximumMovement;
        var forecasts = new double[steps];
        for (var step = 0; step < steps; step++)
        {
            forecasts[step] = closes[^1] + signal * averageMovement * (step + 1);
            EnsureFinite(forecasts[step]);
        }

        return new TechnicalIndicatorProjection(forecasts, signal);
    }

    private static double[] ExponentialMovingAverage(IReadOnlyList<double> values, int period)
    {
        var result = new double[values.Count];
        result[0] = values[0];
        var smoothing = 2d / (period + 1);
        for (var index = 1; index < values.Count; index++)
        {
            result[index] = smoothing * values[index] + (1 - smoothing) * result[index - 1];
            EnsureFinite(result[index]);
        }

        return result;
    }

    private static double Midpoint(IReadOnlyList<PriceBar> bars, int period)
    {
        var window = bars.Skip(bars.Count - period).Take(period).ToArray();
        return (window.Max(bar => bar.High) + window.Min(bar => bar.Low)) / 2;
    }

    private static double Mean(IReadOnlyList<double> values, int startIndex, int count) =>
        values.Skip(startIndex).Take(count).Average();

    private static DmiSnapshot CalculateDmi(
        IReadOnlyList<MarketBar> marketBars,
        bool requireAdx)
    {
        const int period = 14;
        var minimumBars = requireAdx ? period * 2 : period + 1;
        var bars = GetPriceBars(marketBars, minimumBars, requireAdx ? "ADX" : "DMI");
        var trueRange = new double[bars.Length];
        var positiveMovement = new double[bars.Length];
        var negativeMovement = new double[bars.Length];

        for (var index = 1; index < bars.Length; index++)
        {
            var upMove = bars[index].High - bars[index - 1].High;
            var downMove = bars[index - 1].Low - bars[index].Low;
            EnsureFinite(upMove, downMove);
            positiveMovement[index] = upMove > downMove && upMove > 0 ? upMove : 0;
            negativeMovement[index] = downMove > upMove && downMove > 0 ? downMove : 0;
            trueRange[index] = Math.Max(
                bars[index].High - bars[index].Low,
                Math.Max(
                    Math.Abs(bars[index].High - bars[index - 1].Close),
                    Math.Abs(bars[index].Low - bars[index - 1].Close)));
            EnsureFinite(trueRange[index], positiveMovement[index], negativeMovement[index]);
        }

        var smoothedTrueRange = new double[bars.Length];
        var smoothedPositiveMovement = new double[bars.Length];
        var smoothedNegativeMovement = new double[bars.Length];
        for (var index = 1; index <= period; index++)
        {
            smoothedTrueRange[period] += trueRange[index];
            smoothedPositiveMovement[period] += positiveMovement[index];
            smoothedNegativeMovement[period] += negativeMovement[index];
        }

        for (var index = period + 1; index < bars.Length; index++)
        {
            smoothedTrueRange[index] =
                smoothedTrueRange[index - 1] - smoothedTrueRange[index - 1] / period + trueRange[index];
            smoothedPositiveMovement[index] =
                smoothedPositiveMovement[index - 1] - smoothedPositiveMovement[index - 1] / period
                + positiveMovement[index];
            smoothedNegativeMovement[index] =
                smoothedNegativeMovement[index - 1] - smoothedNegativeMovement[index - 1] / period
                + negativeMovement[index];
        }

        var plusDi = new double[bars.Length];
        var minusDi = new double[bars.Length];
        var dx = new double[bars.Length];
        for (var index = period; index < bars.Length; index++)
        {
            if (smoothedTrueRange[index] != 0)
            {
                plusDi[index] = 100 * smoothedPositiveMovement[index] / smoothedTrueRange[index];
                minusDi[index] = 100 * smoothedNegativeMovement[index] / smoothedTrueRange[index];
            }

            var directionalTotal = plusDi[index] + minusDi[index];
            dx[index] = directionalTotal == 0
                ? 0
                : 100 * Math.Abs(plusDi[index] - minusDi[index]) / directionalTotal;
            EnsureFinite(plusDi[index], minusDi[index], dx[index]);
        }

        var adx = 0d;
        if (requireAdx)
        {
            var firstAdxIndex = period * 2 - 1;
            adx = Enumerable.Range(period, period).Average(index => dx[index]);
            for (var index = firstAdxIndex + 1; index < bars.Length; index++)
            {
                adx = (adx * (period - 1) + dx[index]) / period;
            }

            EnsureFinite(adx);
        }

        return new DmiSnapshot(plusDi[^1], minusDi[^1], adx);
    }

    private static PriceBar[] GetPriceBars(
        IReadOnlyList<MarketBar> marketBars,
        int minimumCount,
        string indicatorName)
    {
        var bars = marketBars
            .Where(bar =>
                bar.High.HasValue
                && bar.Low.HasValue
                && bar.Close.HasValue)
            .Select(bar => new PriceBar(bar.High!.Value, bar.Low!.Value, bar.Close!.Value))
            .ToArray();
        if (bars.Length < minimumCount)
        {
            throw new InvalidOperationException(
                $"{indicatorName} nécessite au moins {minimumCount} cours OHLC complets. " +
                "Récupérez un historique de marché plus long.");
        }

        foreach (var bar in bars)
        {
            if (!double.IsFinite(bar.High)
                || !double.IsFinite(bar.Low)
                || !double.IsFinite(bar.Close)
                || bar.High < bar.Low)
            {
                throw new InvalidOperationException($"{indicatorName} nécessite des cours OHLC valides.");
            }
        }

        return bars;
    }

    private static void ValidateCloses(
        IReadOnlyList<double> closes,
        int steps,
        int minimumCount,
        string indicatorName)
    {
        ArgumentNullException.ThrowIfNull(closes);
        if (closes.Count < minimumCount)
        {
            throw new InvalidOperationException(
                $"{indicatorName} nécessite au moins {minimumCount} cours de clôture.");
        }

        if (steps is < 1 or > 24)
        {
            throw new InvalidOperationException("L’horizon doit être compris entre 1 et 24.");
        }

        if (closes.Any(value => !double.IsFinite(value)))
        {
            throw new InvalidOperationException("Toutes les observations doivent être des nombres finis.");
        }
    }

    private static void EnsureFinite(params double[] values)
    {
        if (values.Any(value => !double.IsFinite(value)))
        {
            throw new InvalidOperationException(
                "Le calcul de l’indicateur technique a dépassé la plage numérique prise en charge.");
        }
    }

    private sealed record PriceBar(double High, double Low, double Close);

    private sealed record DmiSnapshot(double PlusDi, double MinusDi, double Adx);
}
