using System.Globalization;
using System.Text;

namespace FocusTimer;

public sealed record Lap(int Number, TimeSpan Time, TimeSpan Total);

/// <summary>A stopwatch with laps. Like the timer, it measures and does not count: its precision is the one of the computer.</summary>
public sealed class LapWatch(TimeProvider time)
{
    private readonly List<Lap> _laps = [];
    private TimeSpan _before;
    private long _started;

    public bool IsRunning { get; private set; }
    public IReadOnlyList<Lap> Laps => _laps;
    public TimeSpan Elapsed => _before + (IsRunning ? time.GetElapsedTime(_started) : TimeSpan.Zero);

    /// <summary>The time since the last lap.</summary>
    public TimeSpan CurrentLap => Elapsed - (_laps.Count == 0 ? TimeSpan.Zero : _laps[^1].Total);

    /// <summary>The fastest and the slowest laps mean something from two laps on.</summary>
    public Lap? Fastest => _laps.Count < 2 ? null : _laps.MinBy(l => l.Time);
    public Lap? Slowest => _laps.Count < 2 ? null : _laps.MaxBy(l => l.Time);
    public TimeSpan Average => _laps.Count == 0 ? TimeSpan.Zero : _laps[^1].Total / _laps.Count;

    public void Start()
    {
        if (IsRunning) return;
        (_started, IsRunning) = (time.GetTimestamp(), true);
    }

    public void Stop()
    {
        if (!IsRunning) return;
        _before = Elapsed;
        IsRunning = false;
    }

    public Lap? AddLap()
    {
        if (!IsRunning) return null;
        var total = Elapsed;
        var lap = new Lap(_laps.Count + 1, total - (_laps.Count == 0 ? TimeSpan.Zero : _laps[^1].Total), total);
        _laps.Add(lap);
        return lap;
    }

    public void Reset()
    {
        (IsRunning, _before) = (false, TimeSpan.Zero);
        _laps.Clear();
    }

    /// <summary>For a spreadsheet: one line for each lap, in seconds.</summary>
    public string ToCsv()
    {
        var text = new StringBuilder("Lap,Seconds,Total\n");
        foreach (var lap in _laps) text.Append(CultureInfo.InvariantCulture, $"{lap.Number},{lap.Time.TotalSeconds:0.00},{lap.Total.TotalSeconds:0.00}\n");
        return text.ToString();
    }

    /// <summary>01:02.34, and 1:01:02.34 from one hour on.</summary>
    public static string Show(TimeSpan time) => time.ToString(time.TotalHours >= 1 ? @"h\:mm\:ss\.ff" : @"mm\:ss\.ff", CultureInfo.InvariantCulture);
}
