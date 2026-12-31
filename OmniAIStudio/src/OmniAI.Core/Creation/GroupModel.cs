using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>Finds which texts speak of the same thing. Each group is described by its own words.</summary>
public sealed class GroupModel : CreatedModel
{
    public const int MinimumTexts = 20;
    public const int MostGroups = 50;

    public required string[] Names { get; init; }

    public required float[] Rarity { get; init; }

    /// <summary>One line for each group, one column for each cell.</summary>
    public required float[] Centers { get; init; }

    public required string[] Texts { get; init; }

    public override string Kind => CreationKind.Groups;

    public override string Ask(string text) => Names[Tape.Highest(Nearness(text))];

    public override string Explain(string text) => Explain(Names, Nearness(text));

    internal static string Explain(IReadOnlyList<string> names, IReadOnlyList<float> nearness) =>
        string.Join('\n', names.Zip(nearness).OrderByDescending(pair => pair.Second).Take(5).Select(pair => UiText.F("{0}: nearness {1} %", pair.First, Percent(pair.Second))));

    public float[] Nearness(string text) => Nearness(TextFeatures.Weigh(TextFeatures.Sparse(text), Rarity), Centers);

    private static float[] Nearness(Dictionary<int, float> text, float[] centers)
    {
        var nearness = new float[centers.Length / TextFeatures.Cells];
        for (var group = 0; group < nearness.Length; group++)
        {
            foreach (var (cell, value) in text)
            {
                nearness[group] += value * centers[group * TextFeatures.Cells + cell];
            }
        }

        return nearness;
    }

    public override void Check()
    {
        if (Names.Length is < 2 or > MostGroups || Rarity.Length != TextFeatures.Cells || Centers.Length != Names.Length * TextFeatures.Cells || Texts is null)
        {
            throw Damaged();
        }
    }

    public static TrainedModel Train(
        IEnumerable<string> texts, int groups, IProgress<TrainingStep>? progress = null, CancellationToken stop = default, GroupModel? previous = null)
    {
        var all = texts.Select(t => t.Trim()).Concat(previous?.Texts ?? []).Where(t => TextFeatures.Words(t).Count > 1).Distinct().ToArray();
        if (all.Length < MinimumTexts)
        {
            throw new InvalidDataException(UiText.F("{0} different texts were found. Use at least {1}, and several hundred for a good result.", all.Length, MinimumTexts));
        }

        var most = Math.Min(MostGroups, all.Length / 5);
        if (groups < 2 || groups > most)
        {
            throw new InvalidDataException(UiText.F("Choose from 2 to {0} groups for these texts.", most));
        }

        var random = new Random(7);
        random.Shuffle(all);
        var raw = all.Select(TextFeatures.Sparse).ToArray();
        var rarity = TextFeatures.Rarity(raw);
        var data = raw.Select(t => TextFeatures.Weigh(t, rarity)).ToArray();
        var aside = data.Length / 5;

        // A first drawing can be unlucky: the best of several is kept.
        const int Tries = 6, Passes = 15;
        var (best, bestCenters) = (double.NegativeInfinity, Array.Empty<float>());
        for (var trial = 0; trial < Tries; trial++)
        {
            var centers = Begin();
            for (var pass = 0; pass < Passes; pass++)
            {
                stop.ThrowIfCancellationRequested();
                centers = Move(centers);
                progress?.Report(new TrainingStep(
                    (trial * Passes + pass + 1.0) / (Tries * Passes), UiText.F("Try {0} of {1}, pass {2}", trial + 1, Tries, pass + 1)));
            }

            var near = data.Skip(aside).Average(t => (double)Nearness(t, centers).Max());
            if (near > best)
            {
                (best, bestCenters) = (near, centers);
            }
        }

        var chosen = data.Select(t => Tape.Highest(Nearness(t, bestCenters))).ToArray();
        var model = new GroupModel { Names = Describe(), Rarity = rarity, Centers = bestCenters, Texts = all };
        var one = Shorten(data.Skip(aside).Aggregate(new float[TextFeatures.Cells], Put));
        var (kept, single) = (data.Take(aside).Average(t => (double)Nearness(t, bestCenters).Max()), data.Take(aside).Average(t => (double)Nearness(t, one).Max()));
        return new TrainedModel(
            model,
            UiText.F(
                "{0} texts in {1} groups: {2}. The texts kept aside are near their group at {3} % ({4} % with one single group).",
                all.Length, groups, string.Join("; ", model.Names.Select((name, group) => $"{name} ({chosen.Count(c => c == group)})")), Percent(kept), Percent(single)),
            kept,
            FirstWords(all[0], 120));

        // Each new center is a text far from the centers already chosen.
        float[] Begin()
        {
            var places = new List<int> { random.Next(aside, data.Length) };
            while (places.Count < groups)
            {
                var far = data.Skip(aside).Select(t => 1 - places.Max(p => t.Sum(cell => cell.Value * data[p].GetValueOrDefault(cell.Key)))).Select(x => (double)Math.Max(0, x) * x).ToArray();
                var draw = random.NextDouble() * far.Sum();
                var place = 0;
                while (place < far.Length - 1 && (draw -= far[place]) > 0)
                {
                    place++;
                }

                places.Add(aside + place);
            }

            return places.SelectMany(p => Shorten(Put(new float[TextFeatures.Cells], data[p]))).ToArray();
        }

        float[] Move(float[] centers)
        {
            var moved = Enumerable.Range(0, groups).Select(_ => new float[TextFeatures.Cells]).ToArray();
            foreach (var text in data.Skip(aside))
            {
                Put(moved[Tape.Highest(Nearness(text, centers))], text);
            }

            return moved.SelectMany(center => center.Any(v => v != 0) ? Shorten(center) : Shorten(Put(center, data[random.Next(aside, data.Length)]))).ToArray();
        }

        // The words that are frequent in the group and rare elsewhere.
        string[] Describe()
        {
            var words = all.Select(t => TextFeatures.Words(t).Where(w => w.Length > 2).Distinct().ToArray()).ToArray();
            var everywhere = words.SelectMany(w => w).CountBy(w => w).ToDictionary();
            var used = new HashSet<string>();
            return Enumerable.Range(0, groups).Select(group =>
            {
                var own = words.Where((_, i) => chosen[i] == group).ToArray();
                var name = string.Join(", ", own.SelectMany(w => w).CountBy(w => w)
                    .OrderByDescending(w => w.Value * (double)w.Value / everywhere[w.Key]).ThenBy(w => w.Key).Take(3).Select(w => w.Key));
                name = name.Length > 0 ? name : UiText.F("group {0}", group + 1);
                return used.Add(name) ? name : $"{name} ({group + 1})";
            }).ToArray();
        }
    }

    private static float[] Put(float[] center, Dictionary<int, float> text)
    {
        foreach (var (cell, value) in text)
        {
            center[cell] += value;
        }

        return center;
    }

    private static float[] Shorten(float[] center)
    {
        var length = MathF.Sqrt(Tape.Dot(center, center));
        return length == 0 ? center : center.Select(value => value / length).ToArray();
    }
}
