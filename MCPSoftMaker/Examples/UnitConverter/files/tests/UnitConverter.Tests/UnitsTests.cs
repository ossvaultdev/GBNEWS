using UnitConverter;
using Xunit;

namespace UnitConverter.Tests;

public class UnitsTests
{
    [Theory]
    [InlineData("Length", 1, "mile", "kilometre", 1.609344)]
    [InlineData("Temperature", 100, "degree Celsius", "degree Fahrenheit", 212)]
    [InlineData("Temperature", -40, "degree Fahrenheit", "degree Celsius", -40)]
    [InlineData("Speed", 36, "kilometre per hour", "metre per second", 10)]
    public void Known_values_are_exact(string quantity, double value, string from, string to, double expected)
    {
        var units = Units.All.Single(q => q.Name == quantity).Units;
        Assert.Equal(expected, Units.Convert(value, units.Single(u => u.Name == from), units.Single(u => u.Name == to)), 9);
    }
}
