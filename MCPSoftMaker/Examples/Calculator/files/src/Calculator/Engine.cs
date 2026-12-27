using System.Globalization;

namespace Calculator;

/// <summary>The rules of the calculator, without any window: the tests use it directly.</summary>
public sealed class Engine
{
    /// <summary>The formula being typed, then its result.</summary>
    public string Display { get; private set; } = "";

    /// <summary>The formula of the result that is shown, or nothing while a formula is typed.</summary>
    public string Last { get; private set; } = "";

    /// <summary>Receives one key: 0 to 9, a point, + - * / ^ ( ), 'r' for a root, 's' for a square, '=', 'C' to clear or '\b' to go back.</summary>
    public void Press(char key)
    {
        switch (key)
        {
            case '=':
                Equal();
                return;
            case 'C':
                Display = "";
                break;
            case '\b':
                if (Display.Length > 0) Display = Display[..^1];
                break;
            case 'r':
                Begin("sqrt(");
                break;
            case 's':
                Display += "^2";
                break;
            case '.' or '(' or (>= '0' and <= '9'):
                Begin(key.ToString());
                break;
            case '+' or '-' or '*' or '/' or '^' or ')':
                Display += key;
                break;
            default:
                return;
        }
        (Last, Message) = ("", "");
    }

    // After a result, a number begins another formula and an operation continues it.
    private void Begin(string text) => Display = Last.Length > 0 ? text : Display + text;

    private void Equal()
    {
        if (Display.Length == 0 || Last.Length > 0) return;
        (Last, Display) = (Display, Compute(Display));
        // A message is not a number: it stands above, and the formula stays to be corrected.
        if (decimal.TryParse(Display, NumberStyles.Number, CultureInfo.InvariantCulture, out _)) return;
        (Message, Display, Last) = (Display, Last, "");
    }

    /// <summary>What is wrong in the formula, or nothing.</summary>
    public string Message { get; private set; } = "";

    /// <summary>Gives the result of a formula, or a sentence that says what is wrong.</summary>
    public static string Compute(string formula)
    {
        try
        {
            var reader = new Reader(formula);
            return reader.Read().ToString("0.############", CultureInfo.InvariantCulture);
        }
        catch (DivideByZeroException)
        {
            return "Division by zero";
        }
        catch (OverflowException)
        {
            return "Too large";
        }
        catch (FormatException)
        {
            return "This formula is not complete";
        }
    }

    /// <summary>Reads a formula from left to right: powers first, then * and /, then + and -.</summary>
    private sealed class Reader(string text)
    {
        private int _at;

        public decimal Read()
        {
            var result = Sum();
            return _at == text.Length ? result : throw new FormatException();
        }

        private bool Next(char sign)
        {
            if (_at >= text.Length || text[_at] != sign) return false;
            _at++;
            return true;
        }

        private decimal Sum()
        {
            var left = Product();
            while (true)
            {
                if (Next('+')) left += Product();
                else if (Next('-')) left -= Product();
                else return left;
            }
        }

        private decimal Product()
        {
            var left = Sign();
            while (true)
            {
                if (Next('*')) left *= Sign();
                else if (Next('/')) left /= Sign();
                else return left;
            }
        }

        private decimal Sign() => Next('-') ? -Sign() : Power();

        private decimal Power()
        {
            var left = Value();
            return Next('^') ? Raise(left, Sign()) : left;
        }

        private decimal Value()
        {
            if (Next('('))
            {
                var inside = Sum();
                return Next(')') ? inside : throw new FormatException();
            }
            if (text.AsSpan(_at).StartsWith("sqrt("))
            {
                _at += 4;
                var number = Value();
                return number < 0 ? throw new FormatException() : (decimal)Math.Sqrt((double)number);
            }
            var start = _at;
            while (_at < text.Length && (char.IsAsciiDigit(text[_at]) || text[_at] == '.')) _at++;
            return decimal.Parse(text.AsSpan(start, _at - start), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
        }

        private static decimal Raise(decimal number, decimal power)
        {
            // A whole power keeps the exact decimals: 1.1 ^ 2 is 1.21.
            if (power != decimal.Truncate(power) || Math.Abs(power) > 200) return (decimal)Math.Pow((double)number, (double)power);
            var result = 1m;
            for (var i = 0; i < Math.Abs(power); i++) result *= number;
            return power < 0 ? 1 / result : result;
        }
    }
}
