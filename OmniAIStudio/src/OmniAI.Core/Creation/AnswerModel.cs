using System.Text.Json.Serialization;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>Finds the known question that is the nearest, and gives its answer.</summary>
public sealed class AnswerModel : CreatedModel
{
    public const int MinimumExamples = 5;
    private const float Nearest = 0.3f;
    private Dictionary<int, float>[]? _texts;
    private float[]? _rarity;

    /// <summary>The questions, with their answers as labels.</summary>
    public required Labeled[] Known { get; init; }

    public override string Kind => CreationKind.Answers;

    [JsonIgnore]
    public static string Unknown => UiText.T("I do not know.");

    public override string Ask(string text) => Find(text).Answer?.Label ?? Unknown;

    public override string Explain(string text) => Find(text) is ({ } answer, var near)
        ? $"{answer.Label}\n\n{UiText.F("Nearest question ({0} %): {1}", Percent(near), answer.Text)}"
        : Unknown;

    private (Labeled? Answer, float Near) Find(string text)
    {
        if (_texts is null)
        {
            var texts = Known.Select(k => TextFeatures.Sparse(k.Text)).ToArray();
            _rarity = TextFeatures.Rarity(texts);
            _texts = texts.Select(t => TextFeatures.Weigh(t, _rarity)).ToArray();
        }

        var asked = TextFeatures.Weigh(TextFeatures.Sparse(text), _rarity!);
        var (place, best) = (-1, Nearest);
        for (var i = 0; i < _texts.Length; i++)
        {
            var near = asked.Sum(cell => cell.Value * _texts[i].GetValueOrDefault(cell.Key));
            if (near > best)
            {
                (place, best) = (i, near);
            }
        }

        return place < 0 ? (null, 0) : (Known[place], best);
    }

    public override void Check()
    {
        if (Known.Length == 0 || Known.Any(k => k.Text is null || k.Label is null))
        {
            throw Damaged();
        }
    }

    public static TrainedModel Train(IEnumerable<Labeled> examples, AnswerModel? previous = null)
    {
        var all = examples.Select(e => new Labeled(e.Text.Trim(), e.Label.Trim())).Where(e => e.Text.Length > 0 && e.Label.Length > 0)
            .Concat(previous?.Known ?? []).DistinctBy(e => e.Text.ToLowerInvariant()).ToArray();
        if (all.Length < MinimumExamples)
        {
            throw new InvalidDataException(UiText.F("{0} questions with an answer were found. Use at least {1}.", all.Length, MinimumExamples));
        }

        var model = new AnswerModel { Known = all };

        // The questions are asked again with a third of their words removed, as a person in a hurry would.
        var random = new Random(7);
        var tried = all.Take(500).ToArray();
        var right = tried.Count(e =>
        {
            var words = TextFeatures.Words(e.Text);
            for (var left = words.Count / 3; left > 0; left--)
            {
                words.RemoveAt(random.Next(words.Count));
            }

            return model.Ask(string.Join(' ', words)) == e.Label;
        }) / (double)tried.Length;
        return new TrainedModel(
            model,
            UiText.F(
                "{0} questions, {1} different answers. With one word in three removed, {2} % of the questions still find their answer.",
                all.Length, all.Select(e => e.Label).Distinct().Count(), Percent(right)),
            right,
            FirstWords(all[0].Text, 120));
    }
}
