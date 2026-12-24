namespace PollSite;

/// <summary>One poll, shared by every visitor. It is in memory: the votes are lost when the server stops.</summary>
public sealed class Poll
{
    private readonly Lock _lock = new();
    private readonly Dictionary<string, int> _votes = new() { ["C#"] = 0, ["Python"] = 0, ["TypeScript"] = 0, ["Java"] = 0 };

    public string Question => "Which language do you prefer?";

    /// <summary>Raised on the thread of the visitor who votes: each page must return to its own.</summary>
    public event Action? Changed;

    public IReadOnlyList<(string Choice, int Votes, double Share)> Results()
    {
        lock (_lock)
        {
            var total = Math.Max(1, _votes.Values.Sum());
            return _votes.Select(v => (v.Key, v.Value, (double)v.Value / total)).ToArray();
        }
    }

    public void Vote(string choice)
    {
        lock (_lock)
        {
            if (!_votes.ContainsKey(choice)) throw new ArgumentException("This choice does not exist.", nameof(choice));
            _votes[choice]++;
        }
        Changed?.Invoke();
    }
}
