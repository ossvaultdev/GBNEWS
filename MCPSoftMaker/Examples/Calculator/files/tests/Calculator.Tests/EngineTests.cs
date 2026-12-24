using Calculator;
using Xunit;

namespace Calculator.Tests;

public class EngineTests
{
    [Theory]
    [InlineData("2+3=", "5")]
    [InlineData("2+3*4=", "20")]
    [InlineData("0.1+0.2=", "0.3")]
    [InlineData("8/2-1=", "3")]
    [InlineData("5+*2=", "10")]
    [InlineData("1/0=", "Division by zero")]
    [InlineData("1/0=7+1=", "8")]
    [InlineData("12C", "0")]
    public void A_series_of_keys_gives_the_result(string keys, string expected)
    {
        var engine = new Engine();
        foreach (var key in keys) engine.Press(key);
        Assert.Equal(expected, engine.Display);
    }
}
