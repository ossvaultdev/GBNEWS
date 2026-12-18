using System;

namespace LMMarketPulse.MarketData;

public sealed record MarketBar(
    DateTimeOffset Timestamp,
    double? Open,
    double? High,
    double? Low,
    double? Close,
    double? Volume);
