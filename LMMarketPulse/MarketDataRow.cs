namespace LMMarketPulse;

public sealed record MarketDataRow(
    int Id,
    string DateTimeText,
    string OpenText,
    string HighText,
    string LowText,
    string CloseText,
    string VolumeText,
    string CloseChangeText,
    string VolumeChangeText);
