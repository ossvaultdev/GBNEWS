using System.Collections.Generic;
using LiveChartsCore;
using LMMarketPulse.MarketData;

namespace LMMarketPulse.Forecasting;

public sealed record ForecastChartProjection(
    string Name,
    IReadOnlyList<double> Values);

public sealed record ForecastChartPanel(
    string Title,
    IReadOnlyList<ISeries> Series,
    IReadOnlyList<string> Labels);

public sealed record ForecastChartData(
    IReadOnlyList<double> Closes,
    IReadOnlyList<MarketBar> MarketBars,
    IReadOnlyList<ForecastChartProjection> Projections,
    IReadOnlyList<double> AverageForecast,
    IReadOnlyList<double> Impulse,
    IReadOnlyList<double?> Agreement,
    IReadOnlyList<double?> Volume,
    IReadOnlyList<double?> VolumeChange,
    IReadOnlyList<ForecastChartPanel> IndicatorPanels);
