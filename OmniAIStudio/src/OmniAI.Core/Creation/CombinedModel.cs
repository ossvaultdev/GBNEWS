using System.Text.RegularExpressions;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>One box of the drawing of a combined model.</summary>
/// <param name="Kind">Start, Model, Vote or Answer.</param>
/// <param name="Model">The model of the project that the box asks.</param>
/// <param name="Text">What the box receives: {text} is what arrives, {question} the first question, {Name} the answer of another box.</param>
public sealed record CombinedBox(string Name, string Kind, string Model = "", string Text = "{text}", double X = 0, double Y = 0);

/// <param name="When">Empty: always. Otherwise the link is followed only when the answer holds this word, or "other" when no other link is.</param>
public sealed record CombinedLink(string From, string To, string When = "");

/// <summary>Several models that work as one: the answer of a model goes to the next one, or chooses which model answers.</summary>
public sealed partial class CombinedModel
{
    public const string Start = "Start";
    public const string Model = "Model";
    public const string Vote = "Vote";
    public const string Answer = "Answer";
    public const string Other = "other";
    private readonly CombinedBox[] _order;
    private readonly CombinedLink[] _links;

    public CombinedModel(IReadOnlyList<CombinedBox> boxes, IReadOnlyList<CombinedLink> links)
    {
        if (boxes.Select(b => b.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != boxes.Count)
        {
            throw new InvalidDataException(UiText.T("Two boxes have the same name."));
        }

        if (boxes.Count(b => b.Kind == Start) != 1 || boxes.Count(b => b.Kind == Answer) != 1)
        {
            throw new InvalidDataException(UiText.T("A combined model has one Start and one Answer."));
        }

        if (boxes.All(b => b.Kind != Model))
        {
            throw new InvalidDataException(UiText.T("Add at least one model to the drawing."));
        }

        _links = links.ToArray();
        foreach (var link in _links)
        {
            if (!boxes.Any(b => Same(b.Name, link.From)) || !boxes.Any(b => Same(b.Name, link.To)))
            {
                throw new InvalidDataException(UiText.F("The link {0} > {1} joins a box that does not exist.", link.From, link.To));
            }
        }

        // Each box comes after those that feed it.
        var (order, left) = (new List<CombinedBox>(), boxes.ToList());
        while (left.Count > 0)
        {
            var next = left.FirstOrDefault(b => !_links.Any(l => Same(l.To, b.Name) && left.Any(o => Same(o.Name, l.From))))
                ?? throw new InvalidDataException(UiText.T("The links go round in a circle: a combined model goes from Start to Answer."));
            left.Remove(next);
            order.Add(next);
        }

        _order = order.ToArray();
        var reached = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { order.Single(b => b.Kind == Start).Name };
        foreach (var box in order.Where(box => _links.Any(l => Same(l.To, box.Name) && reached.Contains(l.From))))
        {
            reached.Add(box.Name);
        }

        if (!reached.Contains(order.Single(b => b.Kind == Answer).Name))
        {
            throw new InvalidDataException(UiText.T("Link the boxes from Start to Answer."));
        }
    }

    /// <param name="ask">Asks a model of the project: its name, then the text.</param>
    /// <param name="progress">Receives the answer of each box.</param>
    public async Task<string> RunAsync(
        string question,
        Func<string, string, CancellationToken, Task<string>> ask,
        IProgress<(string Box, string Answer)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var answers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var box in _order)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (box.Kind == Start)
            {
                answers[box.Name] = question;
                continue;
            }

            var arriving = _links
                .Where(l => Same(l.To, box.Name) && answers.TryGetValue(l.From, out var before) && Follows(l, before))
                .Select(l => answers[l.From]).ToArray();
            if (arriving.Length == 0)
            {
                // Another way was chosen: this box does not work this time.
                continue;
            }

            var text = box.Kind == Vote
                ? arriving.CountBy(a => a.Trim(), StringComparer.OrdinalIgnoreCase).MaxBy(a => a.Value).Key
                : Place().Replace(box.Text.Length > 0 ? box.Text : "{text}", match => match.Groups[1].Value switch
                {
                    "text" => string.Join("\n\n", arriving),
                    "question" => question,
                    var name => answers.GetValueOrDefault(name) ?? string.Empty
                });
            answers[box.Name] = box.Kind == Model ? await ask(box.Model, text, cancellationToken) : text;
            progress?.Report((box.Name, answers[box.Name]));
        }

        return answers.GetValueOrDefault(_order.Single(b => b.Kind == Answer).Name)
            ?? throw new InvalidDataException(UiText.T("No way led to the answer. Add a link with the word “other”, for all the other cases."));

        // "other" is followed when no other word of the same box is found.
        bool Follows(CombinedLink link, string answer) => link.When.Trim() switch
        {
            "" => true,
            var word when IsOther(word) => !_links.Any(l =>
                Same(l.From, link.From) && l.When.Trim().Length > 0 && !IsOther(l.When.Trim()) && Follows(l, answer)),
            var word => answer.Contains(word, StringComparison.OrdinalIgnoreCase)
        };
    }

    // The French interface asks for the French word; a drawing works in both languages.
    private static bool IsOther(string word) => Same(word, Other) || Same(word, "autre");

    private static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex Place();
}
