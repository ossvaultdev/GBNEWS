using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace LMMarketPulse;

/// <summary>Dark enough to be read on a white table.</summary>
internal static class ValueBrushes
{
    public static readonly IBrush Neutral = new ImmutableSolidColorBrush(Color.Parse("#334155"));
    public static readonly IBrush Falling = new ImmutableSolidColorBrush(Color.Parse("#B3141B"));
    public static readonly IBrush Rising = new ImmutableSolidColorBrush(Color.Parse("#0B6B3A"));
}
