using System.Text.Json;

namespace FocusTimer;

/// <summary>A work period that was done to its end.</summary>
public sealed record Entry(DateTime End, int Minutes, string Task);

public sealed record DayTotal(DateOnly Day, int Minutes);

public sealed record TaskTotal(string Task, int Periods, int Minutes);

/// <summary>Keeps the settings and the work periods in JSON files, and counts them.</summary>
public sealed class FocusStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _folder;
    private readonly List<Entry> _entries;

    public FocusStore(string folder)
    {
        _folder = folder;
        Settings = Read<FocusSettings>("settings.json") ?? new FocusSettings();
        _entries = Read<List<Entry>>("history.json") ?? [];
    }

    public static string DefaultFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppInfo.Name);

    public FocusSettings Settings { get; }
    public IReadOnlyList<Entry> Entries => _entries;

    public void Add(Entry entry)
    {
        _entries.Add(entry);
        Write("history.json", _entries);
    }

    public void SaveSettings() => Write("settings.json", Settings);

    public void ClearHistory()
    {
        _entries.Clear();
        Write("history.json", _entries);
    }

    public int PeriodsOn(DateOnly day) => _entries.Count(e => DateOnly.FromDateTime(e.End) == day);

    /// <summary>The seven days that end with this one, also those without work.</summary>
    public IReadOnlyList<DayTotal> Week(DateOnly today) =>
        [.. Enumerable.Range(-6, 7).Select(today.AddDays).Select(day => new DayTotal(day, _entries.Where(e => DateOnly.FromDateTime(e.End) == day).Sum(e => e.Minutes)))];

    /// <summary>The days in a row with work. Today does not break it while the day is not over.</summary>
    public int Streak(DateOnly today)
    {
        var days = _entries.Select(e => DateOnly.FromDateTime(e.End)).ToHashSet();
        var day = days.Contains(today) ? today : today.AddDays(-1);
        var count = 0;
        for (; days.Contains(day); day = day.AddDays(-1)) count++;
        return count;
    }

    public IReadOnlyList<TaskTotal> Tasks() =>
        [.. _entries.GroupBy(e => e.Task).Select(g => new TaskTotal(g.Key, g.Count(), g.Sum(e => e.Minutes))).OrderByDescending(t => t.Minutes)];

    /// <summary>A damaged file is put aside, not lost: the program starts all the same.</summary>
    private T? Read<T>(string name) where T : class
    {
        var file = Path.Combine(_folder, name);
        if (!File.Exists(file)) return null;
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(file));
        }
        catch (JsonException)
        {
            File.Move(file, file + ".damaged", true);
            return null;
        }
    }

    private void Write<T>(string name, T value)
    {
        Directory.CreateDirectory(_folder);
        // Written beside, then moved: a failure in the middle never damages the file.
        var file = Path.Combine(_folder, name);
        File.WriteAllText(file + ".tmp", JsonSerializer.Serialize(value, Options));
        File.Move(file + ".tmp", file, true);
    }
}
