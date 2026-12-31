using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>Puts a text in a category. Each word pushes towards some categories and away from the others.</summary>
public sealed class TextSorterModel : CreatedModel
{
    public const int MinimumExamples = 20;
    private const int MostLabels = 100;

    public required string[] Labels { get; init; }

    /// <summary>One line for each cell of the text, one column for each category.</summary>
    public required float[] Weights { get; init; }

    public required float[] Usual { get; init; }

    /// <summary>What it learned, to learn again with new examples.</summary>
    public required Labeled[] Examples { get; init; }

    public override string Kind => CreationKind.Sorter;

    public override string Ask(string text) => Labels[Tape.Highest(Shares(TextFeatures.Sparse(text)))];

    public override string Explain(string text) => Explain(Labels, Shares(TextFeatures.Sparse(text)));

    internal static string Explain(IReadOnlyList<string> labels, IReadOnlyList<float> shares) =>
        string.Join('\n', labels.Zip(shares).OrderByDescending(pair => pair.Second).Take(10).Select(pair => $"{pair.First}: {(pair.Second * 100).ToString("0.0", UiText.Culture)} %"));

    public float[] Shares(Dictionary<int, float> text)
    {
        var scores = Usual.ToArray();
        foreach (var (cell, value) in text)
        {
            Tape.AddScaled(scores, Weights.AsSpan(cell * Labels.Length, Labels.Length), value);
        }

        Tape.Shares(scores);
        return scores;
    }

    public override void Check()
    {
        if (Labels.Length is < 2 or > MostLabels || Weights.Length != TextFeatures.Cells * Labels.Length || Usual.Length != Labels.Length || Examples is null)
        {
            throw Damaged();
        }
    }

    /// <param name="previous">Its examples are learned again with the new ones, so nothing is forgotten.</param>
    public static TrainedModel Train(
        IEnumerable<Labeled> examples, int passes, IProgress<TrainingStep>? progress = null, CancellationToken stop = default, TextSorterModel? previous = null)
    {
        // The new category of a known text wins. A text in both parts would make the measure too good.
        var all = examples.Select(e => new Labeled(e.Text.Trim(), e.Label.Trim())).Where(e => e.Text.Length > 0 && e.Label.Length > 0)
            .Concat(previous?.Examples ?? []).DistinctBy(e => e.Text).ToArray();
        var labels = all.Select(e => e.Label).Distinct().Order(StringComparer.Ordinal).ToArray();
        if (all.Length < MinimumExamples)
        {
            throw new InvalidDataException(UiText.F("{0} different examples were found. Use at least {1}, and several hundred for a good result.", all.Length, MinimumExamples));
        }

        if (labels.Length is < 2 or > MostLabels)
        {
            throw new InvalidDataException(UiText.F("{0} categories were found. Use from 2 to {1}: check the chosen column.", labels.Length, MostLabels));
        }

        var random = new Random(7);
        random.Shuffle(all);
        var kept = all.GroupBy(e => e.Label).SelectMany(group => group.Take(group.Count() / 5)).ToHashSet();
        if (kept.Count == 0)
        {
            throw new InvalidDataException(UiText.T("Each category needs at least five examples."));
        }

        var data = all.Where(e => !kept.Contains(e)).Select(e => (Text: TextFeatures.Sparse(e.Text), Label: Array.IndexOf(labels, e.Label))).ToArray();
        var model = new TextSorterModel
        {
            Labels = labels, Weights = new float[TextFeatures.Cells * labels.Length], Usual = new float[labels.Length], Examples = all
        };
        for (var pass = 0; pass < passes; pass++)
        {
            stop.ThrowIfCancellationRequested();
            random.Shuffle(data);
            var pace = 2f * (1 - pass / (float)passes) + 0.05f;
            foreach (var (text, label) in data)
            {
                var error = model.Shares(text);
                error[label] -= 1;
                Tape.AddScaled(model.Usual, error, -0.05f * pace);
                foreach (var (cell, value) in text)
                {
                    var weights = model.Weights.AsSpan(cell * labels.Length, labels.Length);
                    // A small pull towards zero: no word becomes too important.
                    Tape.AddScaled(weights, weights, -2e-4f * pace);
                    Tape.AddScaled(weights, error, -pace * value);
                }
            }

            progress?.Report(new TrainingStep((pass + 1.0) / passes, UiText.F("Pass {0} of {1}", pass + 1, passes)));
        }

        var answers = kept.Select(e => (e.Label, Right: model.Ask(e.Text) == e.Label)).ToArray();
        var usual = answers.CountBy(a => a.Label).Max(count => count.Value) / (double)answers.Length;
        var right = answers.Count(a => a.Right) / (double)answers.Length;
        return new TrainedModel(
            model,
            UiText.F(
                "{0} examples learned. On {1} examples kept aside, {2} % are right ({3} % when always answering the most frequent category). By category: {4}.",
                data.Length, kept.Count, Percent(right), Percent(usual),
                string.Join(", ", answers.GroupBy(a => a.Label).Select(g => $"{g.Key} {Percent(g.Count(a => a.Right) / (double)g.Count())} %"))),
            right,
            FirstWords(kept.First().Text, 120));
    }
}
