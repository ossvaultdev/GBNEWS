using Calculator;
using Xunit;

namespace Calculator.Tests;

public class EngineTests
{
    [Theory]
    [InlineData("2+3=", "5")]
    [InlineData("2+3*4=", "14")]
    [InlineData("(2+3)*4=", "20")]
    [InlineData("0.1+0.2=", "0.3")]
    [InlineData("8/2-1=", "3")]
    [InlineData("-2^2=", "-4")]
    [InlineData("2^3^2=", "512")]
    [InlineData("1.1s=", "1.21")]
    [InlineData("r9)+1=", "4")]
    [InlineData("4^-1=", "0.25")]
    // After a result, a number begins again and an operation continues.
    [InlineData("2+3=7", "7")]
    [InlineData("2+3=*2=", "10")]
    [InlineData("12\b", "1")]
    [InlineData("12C", "")]
    public void A_series_of_keys_gives_the_result(string keys, string expected) => Assert.Equal(expected, Type(keys).Display);

    [Theory]
    [InlineData("1/0=", "Division by zero")]
    [InlineData("9^200=", "Too large")]
    [InlineData("2+=", "This formula is not complete")]
    [InlineData("(2+3=", "This formula is not complete")]
    [InlineData("1.2.3=", "This formula is not complete")]
    [InlineData("r(-4))=", "This formula is not complete")]
    public void A_wrong_formula_stays_to_be_corrected(string keys, string message)
    {
        var engine = Type(keys);
        Assert.Equal(message, engine.Message);
        Assert.NotEmpty(engine.Display);
    }

    private static Engine Type(string keys)
    {
        var engine = new Engine();
        foreach (var key in keys) engine.Press(key);
        return engine;
    }
}
