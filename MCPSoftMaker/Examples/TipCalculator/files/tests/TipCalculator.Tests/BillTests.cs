using TipCalculator;
using Xunit;

namespace TipCalculator.Tests;

public class BillTests
{
    [Theory]
    [InlineData(100, 10, 3)]
    [InlineData(47.35, 15, 7)]
    [InlineData(0, 10, 2)]
    public void The_shares_make_the_exact_total(double amount, double tip, int people)
    {
        var shares = Bill.Share((decimal)amount, (decimal)tip, people);
        Assert.Equal(Bill.Total((decimal)amount, (decimal)tip), shares.Sum());
        Assert.True(shares.Max() - shares.Min() <= 0.01m);
    }

    [Fact]
    public void A_bill_needs_somebody_to_pay() => Assert.Throws<ArgumentOutOfRangeException>(() => Bill.Share(10, 0, 0));
}
