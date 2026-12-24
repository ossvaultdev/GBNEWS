namespace TipCalculator;

public static class Bill
{
    /// <summary>Shares a bill. The cents that cannot be divided go to the first people, so that the sum is exact.</summary>
    public static IReadOnlyList<decimal> Share(decimal amount, decimal tipPercent, int people)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentOutOfRangeException.ThrowIfNegative(tipPercent);
        ArgumentOutOfRangeException.ThrowIfLessThan(people, 1);
        var cents = (long)Math.Round(Total(amount, tipPercent) * 100);
        return Enumerable.Range(0, people).Select(i => (cents / people + (i < cents % people ? 1 : 0)) / 100m).ToArray();
    }

    public static decimal Total(decimal amount, decimal tipPercent) => Math.Round(amount * (1 + tipPercent / 100), 2, MidpointRounding.AwayFromZero);
}
