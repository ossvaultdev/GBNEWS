using System.Numerics;
using System.Runtime.InteropServices;

namespace OmniAI.Core.Creation;

/// <summary>A table of numbers, and how the error changes with each of them.</summary>
internal sealed class Matrix(int rows, int columns, float[]? values = null)
{
    public int Rows { get; } = rows;

    public int Columns { get; } = columns;

    public float[] Values { get; } = values ?? new float[rows * columns];

    public float[] Slopes { get; } = new float[rows * columns];

    public Span<float> Row(int row) => Values.AsSpan(row * Columns, Columns);

    public Span<float> Slope(int row) => Slopes.AsSpan(row * Columns, Columns);
}

/// <summary>
/// Writes down each calculation, then goes through them backwards to find how each weight must change.
/// One tape for each processor: the weights are shared, their slopes are not.
/// </summary>
internal sealed class Tape
{
    private readonly List<Action> _back = [];

    public void Clear() => _back.Clear();

    public void Backward()
    {
        for (var i = _back.Count - 1; i >= 0; i--)
        {
            _back[i]();
        }
    }

    /// <summary>One row of the table for each number.</summary>
    public Matrix Pick(Matrix table, int[] places)
    {
        var result = new Matrix(places.Length, table.Columns);
        for (var i = 0; i < places.Length; i++)
        {
            table.Row(places[i]).CopyTo(result.Row(i));
        }

        _back.Add(() =>
        {
            for (var i = 0; i < places.Length; i++)
            {
                AddScaled(table.Slope(places[i]), result.Slope(i), 1);
            }
        });
        return result;
    }

    public Matrix Add(Matrix a, Matrix b)
    {
        var result = new Matrix(a.Rows, a.Columns);
        a.Values.CopyTo(result.Values, 0);
        AddScaled(result.Values, b.Values, 1);
        _back.Add(() =>
        {
            AddScaled(a.Slopes, result.Slopes, 1);
            AddScaled(b.Slopes, result.Slopes, 1);
        });
        return result;
    }

    public Matrix Multiply(Matrix a, Matrix b)
    {
        var result = new Matrix(a.Rows, b.Columns);
        for (var i = 0; i < a.Rows; i++)
        {
            for (var j = 0; j < a.Columns; j++)
            {
                if (a.Values[i * a.Columns + j] is var value and not 0)
                {
                    AddScaled(result.Row(i), b.Row(j), value);
                }
            }
        }

        _back.Add(() =>
        {
            for (var i = 0; i < a.Rows; i++)
            {
                var slope = result.Slope(i);
                for (var j = 0; j < a.Columns; j++)
                {
                    a.Slopes[i * a.Columns + j] += Dot(slope, b.Row(j));
                    if (a.Values[i * a.Columns + j] is var value and not 0)
                    {
                        AddScaled(b.Slope(j), slope, value);
                    }
                }
            }
        });
        return result;
    }

    public Matrix KeepPositive(Matrix a)
    {
        var result = new Matrix(a.Rows, a.Columns);
        for (var i = 0; i < a.Values.Length; i++)
        {
            result.Values[i] = Math.Max(0, a.Values[i]);
        }

        _back.Add(() =>
        {
            for (var i = 0; i < a.Values.Length; i++)
            {
                if (a.Values[i] > 0)
                {
                    a.Slopes[i] += result.Slopes[i];
                }
            }
        });
        return result;
    }

    /// <summary>Gives each row an average of 0 and a spread of 1, then applies the learned scale.</summary>
    public Matrix Settle(Matrix a, Matrix scale)
    {
        var result = new Matrix(a.Rows, a.Columns);
        var level = new Matrix(a.Rows, a.Columns);
        var spreads = new float[a.Rows];
        for (var i = 0; i < a.Rows; i++)
        {
            var row = a.Row(i);
            var flat = level.Row(i);
            var final = result.Row(i);
            var average = Sum(row) / a.Columns;
            for (var j = 0; j < row.Length; j++)
            {
                flat[j] = row[j] - average;
            }

            spreads[i] = MathF.Sqrt(Dot(flat, flat) / a.Columns + 1e-5f);
            for (var j = 0; j < row.Length; j++)
            {
                flat[j] /= spreads[i];
                final[j] = flat[j] * scale.Values[j];
            }
        }

        _back.Add(() =>
        {
            var slopes = new float[a.Columns];
            for (var i = 0; i < a.Rows; i++)
            {
                var flat = level.Row(i);
                var given = result.Slope(i);
                var wanted = a.Slope(i);
                for (var j = 0; j < slopes.Length; j++)
                {
                    scale.Slopes[j] += given[j] * flat[j];
                    slopes[j] = given[j] * scale.Values[j];
                }

                var average = Sum(slopes) / slopes.Length;
                var along = Dot(slopes, flat) / slopes.Length;
                for (var j = 0; j < slopes.Length; j++)
                {
                    wanted[j] += (slopes[j] - average - along * flat[j]) / spreads[i];
                }
            }
        });
        return result;
    }

    /// <summary>Each position looks at the positions before it, with several looks side by side.</summary>
    public Matrix Attend(Matrix query, Matrix key, Matrix value, int looks)
    {
        var (length, part) = (query.Rows, query.Columns / looks);
        var root = MathF.Sqrt(part);
        var result = new Matrix(length, query.Columns);
        var shares = new float[looks * length * length];
        for (var look = 0; look < looks; look++)
        {
            for (var i = 0; i < length; i++)
            {
                var share = shares.AsSpan((look * length + i) * length, i + 1);
                var asked = query.Row(i).Slice(look * part, part);
                for (var j = 0; j <= i; j++)
                {
                    share[j] = Dot(asked, key.Row(j).Slice(look * part, part)) / root;
                }

                Shares(share);
                var mixed = result.Row(i).Slice(look * part, part);
                for (var j = 0; j <= i; j++)
                {
                    AddScaled(mixed, value.Row(j).Slice(look * part, part), share[j]);
                }
            }
        }

        _back.Add(() =>
        {
            var pulls = new float[length];
            for (var look = 0; look < looks; look++)
            {
                for (var i = 0; i < length; i++)
                {
                    var share = shares.AsSpan((look * length + i) * length, i + 1);
                    var given = result.Slope(i).Slice(look * part, part);
                    var average = 0f;
                    for (var j = 0; j <= i; j++)
                    {
                        pulls[j] = Dot(given, value.Row(j).Slice(look * part, part));
                        average += pulls[j] * share[j];
                        AddScaled(value.Slope(j).Slice(look * part, part), given, share[j]);
                    }

                    var asked = query.Row(i).Slice(look * part, part);
                    var askedSlope = query.Slope(i).Slice(look * part, part);
                    for (var j = 0; j <= i; j++)
                    {
                        var change = share[j] * (pulls[j] - average) / root;
                        AddScaled(askedSlope, key.Row(j).Slice(look * part, part), change);
                        AddScaled(key.Slope(j).Slice(look * part, part), asked, change);
                    }
                }
            }
        });
        return result;
    }

    /// <summary>The average surprise of the model in front of the right letters.</summary>
    public (double Error, int Right) Judge(Matrix guesses, ReadOnlySpan<int> wanted)
    {
        var (error, right) = (0.0, 0);
        var places = wanted.ToArray();
        var chances = new Matrix(guesses.Rows, guesses.Columns, guesses.Values.ToArray());
        for (var i = 0; i < guesses.Rows; i++)
        {
            var row = chances.Row(i);
            if (Highest(row) == places[i])
            {
                right++;
            }

            Shares(row);
            error -= Math.Log(Math.Max(row[places[i]], 1e-12f)) / guesses.Rows;
        }

        _back.Add(() =>
        {
            for (var i = 0; i < guesses.Rows; i++)
            {
                AddScaled(guesses.Slope(i), chances.Row(i), 1f / guesses.Rows);
                guesses.Slope(i)[places[i]] -= 1f / guesses.Rows;
            }
        });
        return (error, right);
    }

    /// <summary>Turns scores into shares whose sum is 1.</summary>
    public static void Shares(Span<float> scores)
    {
        var highest = scores[Highest(scores)];
        var sum = 0f;
        foreach (ref var score in scores)
        {
            score = MathF.Exp(score - highest);
            sum += score;
        }

        foreach (ref var score in scores)
        {
            score /= sum;
        }
    }

    public static int Highest(ReadOnlySpan<float> values)
    {
        var place = 0;
        for (var i = 1; i < values.Length; i++)
        {
            if (values[i] > values[place])
            {
                place = i;
            }
        }

        return place;
    }

    public static float Dot(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        var blocksA = MemoryMarshal.Cast<float, Vector<float>>(a);
        var blocksB = MemoryMarshal.Cast<float, Vector<float>>(b);
        var sum = Vector<float>.Zero;
        for (var i = 0; i < blocksA.Length; i++)
        {
            sum += blocksA[i] * blocksB[i];
        }

        var total = Vector.Sum(sum);
        for (var i = blocksA.Length * Vector<float>.Count; i < a.Length; i++)
        {
            total += a[i] * b[i];
        }

        return total;
    }

    public static void AddScaled(Span<float> target, ReadOnlySpan<float> source, float factor)
    {
        var blocks = MemoryMarshal.Cast<float, Vector<float>>(target);
        var given = MemoryMarshal.Cast<float, Vector<float>>(source);
        for (var i = 0; i < blocks.Length; i++)
        {
            blocks[i] += given[i] * factor;
        }

        for (var i = blocks.Length * Vector<float>.Count; i < target.Length; i++)
        {
            target[i] += source[i] * factor;
        }
    }

    private static float Sum(ReadOnlySpan<float> values)
    {
        var sum = 0f;
        foreach (var value in values)
        {
            sum += value;
        }

        return sum;
    }
}
