using System.Globalization;

namespace Calculator;

/// <summary>The rules of the calculator, without any window: the tests use it directly.</summary>
public sealed class Engine
{
    private decimal _left;
    private char _operation;
    private bool _starting = true;

    public string Display { get; private set; } = "0";

    /// <summary>Receives one key: 0 to 9, a point, + - * / = or C.</summary>
    public void Press(char key)
    {
        try
        {
            if (char.IsAsciiDigit(key)) AddDigit(key);
            else if (key == '.') AddPoint();
            else if (key == 'C') Clear();
            else if (key == '=') Compute();
            else if ("+-*/".Contains(key)) Choose(key);
        }
        catch (Exception exception) when (exception is DivideByZeroException or OverflowException)
        {
            Clear();
            Display = exception is DivideByZeroException ? "Division by zero" : "Too large";
        }
    }

    private void AddDigit(char digit)
    {
        if (_starting) Display = "";
        _starting = false;
        // A decimal holds 28 digits.
        if (Display.Length < 28) Display = Display == "0" ? digit.ToString() : Display + digit;
    }

    private void AddPoint()
    {
        if (_starting) Display = "0";
        _starting = false;
        if (!Display.Contains('.')) Display += ".";
    }

    private void Choose(char operation)
    {
        // "2 + 3 +" shows 5 before it continues. A second operation only replaces the first.
        if (!_starting) Compute();
        _left = Value();
        _operation = operation;
        _starting = true;
    }

    private void Compute()
    {
        var right = Value();
        var result = _operation switch
        {
            '+' => _left + right,
            '-' => _left - right,
            '*' => _left * right,
            '/' => _left / right,
            _ => right
        };
        Display = result.ToString("0.############", CultureInfo.InvariantCulture);
        _operation = '\0';
        _starting = true;
    }

    private void Clear()
    {
        (_left, _operation, _starting, Display) = (0, '\0', true, "0");
    }

    private decimal Value() => decimal.TryParse(Display, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0;
}
