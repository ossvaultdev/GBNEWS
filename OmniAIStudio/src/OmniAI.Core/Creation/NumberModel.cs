using System.Globalization;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <param name="Value">Empty for a column of numbers. Otherwise the input is 1 when the column holds this word.</param>
/// <param name="Usual">Used when the number is missing.</param>
public sealed record NumberInput(string Column, string Value, float Usual);

/// <summary>A question on one input, or a leaf when <paramref name="Left"/> is 0. The left way is taken when the input is not above the limit.</summary>
public sealed record TreeNode(int Input, float Limit, int Left, int Right, float Value);

/// <summary>Predicts a number with many small trees: each one corrects what the previous ones got wrong.</summary>
public sealed class NumberModel : CreatedModel
{
    public const int MinimumRows = 30;
    private const int Depth = 3, Steps = 24, MostWords = 20;
    private const float Pace = 0.1f;

    public required string Target { get; init; }

    public required NumberInput[] Inputs { get; init; }

    public required float Start { get; init; }

    public required TreeNode[][] Trees { get; init; }

    public required string[] Header { get; init; }

    public required string[][] Rows { get; init; }

    public override string Kind => CreationKind.Numbers;

    public override string Ask(string text) => Predict(Inputs, Parse(text)).ToString("0.######", CultureInfo.InvariantCulture);

    public float Predict(NumberInput[] inputs, IReadOnlyDictionary<string, string> values) => Predict(Read(inputs, values));

    private float Predict(float[] x) => Start + Trees.Sum(tree => Follow(tree, x));

    /// <summary>Reads "Surface = 80; Rooms = 3".</summary>
    public static Dictionary<string, string> Parse(string text)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in text.Split([';', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var place = part.IndexOfAny(['=', ':']);
            if (place <= 0)
            {
                throw new InvalidDataException(UiText.T("Write the values this way: Surface = 80; Rooms = 3"));
            }

            values[part[..place].Trim()] = part[(place + 1)..].Trim();
        }

        return values;
    }

    public static float[] Read(NumberInput[] inputs, IReadOnlyDictionary<string, string> values)
    {
        if (!inputs.Any(input => values.ContainsKey(input.Column)))
        {
            throw new InvalidDataException(UiText.F("Give at least one of these values: {0}", string.Join(", ", inputs.Select(input => input.Column).Distinct())));
        }

        return inputs.Select(input => Read(input, values.GetValueOrDefault(input.Column) ?? string.Empty)).ToArray();
    }

    private static float Read(NumberInput input, string text) => input.Value.Length > 0
        ? text.Trim().Equals(input.Value, StringComparison.OrdinalIgnoreCase) ? 1 : 0
        : Number(text) ?? input.Usual;

    /// <summary>Accepts 12.5 and 12,5.</summary>
    public static float? Number(string text) =>
        float.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && float.IsFinite(number) ? number : null;

    private static float Follow(TreeNode[] tree, float[] x)
    {
        var place = 0;
        while (tree[place].Left != 0)
        {
            place = x[tree[place].Input] <= tree[place].Limit ? tree[place].Left : tree[place].Right;
        }

        return tree[place].Value;
    }

    public override void Check()
    {
        // A way always goes further in the list: no tree can turn in circles.
        if (Inputs.Length == 0 || Header is null || Rows is null || !float.IsFinite(Start)
            || Trees.Any(tree => tree.Length == 0 || tree.Index().Any(node => node.Item.Left != 0
                && (node.Item.Input < 0 || node.Item.Input >= Inputs.Length || node.Item.Left <= node.Index || node.Item.Right <= node.Index
                    || node.Item.Left >= tree.Length || node.Item.Right >= tree.Length))))
        {
            throw Damaged();
        }
    }

    public static TrainedModel Train(
        DataTable table, string target, int most, IProgress<TrainingStep>? progress = null, CancellationToken stop = default, NumberModel? previous = null)
    {
        if (previous is not null)
        {
            // The earlier rows are learned again with the new ones.
            var places = previous.Header.Select(table.Place).ToArray();
            table = new DataTable(previous.Header, [.. table.Rows.Select(row => places.Select(place => row[place]).ToArray()), .. previous.Rows]);
            target = previous.Target;
        }

        var goal = table.Place(target);
        var rows = table.Rows.Where(row => Number(row[goal]) is not null).ToArray();
        if (rows.Length < MinimumRows)
        {
            throw new InvalidDataException(UiText.F("{0} rows have a number in “{1}”. Use at least {2}, and several hundred for a good result.", rows.Length, table.Header[goal], MinimumRows));
        }

        new Random(7).Shuffle(rows);
        var inputs = table.Header.Index().Where(column => column.Index != goal).SelectMany(column => Describe(column.Item, rows.Select(row => row[column.Index]).ToArray())).ToArray();
        if (inputs.Length == 0)
        {
            throw new InvalidDataException(UiText.T("No other column holds numbers or repeated words: nothing can be learned."));
        }

        var data = rows.Select(row => (X: inputs.Select(input => Read(input, row[table.Place(input.Column)])).ToArray(), Y: Number(row[goal])!.Value)).ToArray();
        var (kept, learned) = (data[..(data.Length / 5)], data[(data.Length / 5)..]);
        var start = learned.Average(d => d.Y);

        // The possible limits of each input, and the step where each row stands.
        var limits = inputs.Select((_, i) => learned.Select(d => d.X[i]).Order().ToArray())
            .Select(sorted => Enumerable.Range(1, Steps - 1).Select(s => sorted[s * (sorted.Length - 1) / Steps]).Distinct().ToArray()).ToArray();
        var stands = learned.Select(d => d.X.Select((x, i) => limits[i].Count(limit => x > limit)).ToArray()).ToArray();
        var left = learned.Select(d => d.Y - start).ToArray();
        var guesses = kept.Select(_ => start).ToArray();
        var gains = new double[inputs.Length];
        var trees = new List<TreeNode[]>();
        var (best, bestCount) = (Error(), 0);
        var baseline = best;
        for (var round = 0; round < most && trees.Count - bestCount < 40; round++)
        {
            stop.ThrowIfCancellationRequested();
            var tree = new List<TreeNode>();
            Grow(tree, Enumerable.Range(0, learned.Length).ToArray(), Depth);
            var grown = tree.ToArray();
            trees.Add(grown);
            for (var i = 0; i < left.Length; i++)
            {
                left[i] -= Follow(grown, learned[i].X);
            }

            for (var i = 0; i < guesses.Length; i++)
            {
                guesses[i] += Follow(grown, kept[i].X);
            }

            if (Error() is var error && error < best)
            {
                (best, bestCount) = (error, trees.Count);
            }

            if (round % 10 == 9 || round == most - 1)
            {
                progress?.Report(new TrainingStep((round + 1.0) / most, UiText.F("Tree {0}: average error {1}", round + 1, Show(error))));
            }
        }

        progress?.Report(new TrainingStep(1, UiText.F("{0} trees kept.", bestCount)));
        var model = new NumberModel
        {
            Target = table.Header[goal], Inputs = inputs, Start = start, Trees = trees.Take(bestCount).ToArray(), Header = table.Header.ToArray(), Rows = rows
        };
        var total = Math.Max(gains.Sum(), 1e-9);
        var useful = inputs.Select((input, i) => (input.Column, Gain: gains[i] / total)).GroupBy(g => g.Column).Select(g => (g.Key, Gain: g.Sum(x => x.Gain))).OrderByDescending(g => g.Gain).Take(5);
        return new TrainedModel(
            model,
            UiText.F(
                "{0} rows learned. On {1} rows kept aside, {2} is wrong by {3} on average ({4} when always answering the average). What counts most: {5}.",
                learned.Length, kept.Length, model.Target, Show(best), Show(baseline), string.Join(", ", useful.Select(g => $"{g.Key} {Percent(g.Gain)} %"))),
            baseline > 0 ? 1 - best / baseline : 0,
            string.Join("; ", table.Header.Index().Where(c => c.Index != goal && inputs.Any(i => i.Column == c.Item)).Select(c => $"{c.Item} = {rows[0][c.Index]}")));

        double Error() => kept.Select((k, i) => (double)Math.Abs(k.Y - guesses[i])).Average();

        int Grow(List<TreeNode> tree, int[] here, int depth)
        {
            var place = tree.Count;
            tree.Add(null!);
            var (gain, input, cut) = depth == 0 ? (0, 0, 0) : Split(here);
            if (gain <= 1e-9)
            {
                // A leaf that few rows reach moves less.
                tree[place] = new TreeNode(0, 0, 0, 0, (float)(Pace * here.Sum(i => (double)left[i]) / (here.Length + 1)));
                return place;
            }

            gains[input] += gain;
            var first = Grow(tree, here.Where(i => stands[i][input] <= cut).ToArray(), depth - 1);
            var second = Grow(tree, here.Where(i => stands[i][input] > cut).ToArray(), depth - 1);
            tree[place] = new TreeNode(input, limits[input][cut], first, second, 0);
            return place;
        }

        (double Gain, int Input, int Cut) Split(int[] here)
        {
            var found = (Gain: 0.0, Input: 0, Cut: 0);
            var all = here.Sum(i => (double)left[i]);
            for (var input = 0; input < limits.Length; input++)
            {
                var (sums, counts) = (new double[Steps], new int[Steps]);
                foreach (var i in here)
                {
                    sums[stands[i][input]] += left[i];
                    counts[stands[i][input]]++;
                }

                var (sum, count) = (0.0, 0);
                for (var cut = 0; cut < limits[input].Length; cut++)
                {
                    sum += sums[cut];
                    count += counts[cut];
                    var others = here.Length - count;
                    if (count < 3 || others < 3)
                    {
                        continue;
                    }

                    var gain = sum * sum / count + (all - sum) * (all - sum) / others - all * all / here.Length;
                    if (gain > found.Gain)
                    {
                        found = (gain, input, cut);
                    }
                }
            }

            return found;
        }
    }

    private static IEnumerable<NumberInput> Describe(string column, string[] values)
    {
        values = values.Select(v => v.Trim()).Where(v => v.Length > 0).ToArray();
        var numbers = values.Select(Number).OfType<float>().Order().ToArray();
        if (values.Length == 0)
        {
            return [];
        }

        return numbers.Length >= values.Length * 0.9
            ? [new NumberInput(column, string.Empty, numbers[numbers.Length / 2])]
            : values.CountBy(v => v, StringComparer.OrdinalIgnoreCase).Where(v => v.Value > 1).OrderByDescending(v => v.Value).Take(MostWords)
                .Select(v => new NumberInput(column, v.Key, 0));
    }

    private static string Show(double value) => value.ToString("#,0.###", UiText.Culture);
}
