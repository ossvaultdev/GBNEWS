namespace UnitConverter;

/// <summary>A unit, and how to reach the base unit of its quantity: base = value * Factor + Offset.</summary>
public sealed record Unit(string Name, double Factor, double Offset = 0);

public sealed record Quantity(string Name, IReadOnlyList<Unit> Units);

public static class Units
{
    public static IReadOnlyList<Quantity> All { get; } =
    [
        new("Length", [new("metre", 1), new("kilometre", 1000), new("centimetre", 0.01), new("inch", 0.0254), new("foot", 0.3048), new("mile", 1609.344)]),
        new("Mass", [new("kilogram", 1), new("gram", 0.001), new("pound", 0.45359237), new("ounce", 0.028349523125)]),
        new("Temperature", [new("kelvin", 1), new("degree Celsius", 1, 273.15), new("degree Fahrenheit", 5 / 9d, 459.67 * 5 / 9)]),
        new("Speed", [new("metre per second", 1), new("kilometre per hour", 1 / 3.6), new("mile per hour", 0.44704), new("knot", 1852 / 3600d)])
    ];

    public static double Convert(double value, Unit from, Unit to) => (value * from.Factor + from.Offset - to.Offset) / to.Factor;
}
