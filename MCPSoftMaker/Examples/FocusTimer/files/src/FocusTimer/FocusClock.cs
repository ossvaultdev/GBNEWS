namespace FocusTimer;

public enum Phase { Focus, ShortBreak, LongBreak }

/// <summary>The lengths that the user chooses, kept between two runs.</summary>
public sealed class FocusSettings
{
    public int FocusMinutes { get; set; } = 25;
    public int ShortMinutes { get; set; } = 5;
    public int LongMinutes { get; set; } = 15;
    public int PeriodsBeforeLongBreak { get; set; } = 4;
    public int DailyGoal { get; set; } = 8;
    public bool StartsNextAlone { get; set; }
    public bool PlaysSound { get; set; } = true;
    public string LastTask { get; set; } = "";
}

/// <summary>A period that has ended by itself: only these count.</summary>
public sealed record FinishedPeriod(Phase Phase, int Minutes);

/// <summary>
/// Alternates work and breaks. It knows nothing of the window, and measures with the clock of the computer instead of counting
/// the ticks: a slow window or a computer that sleeps never makes it late.
/// </summary>
public sealed class FocusClock(FocusSettings settings, TimeProvider time)
{
    private DateTimeOffset _end;
    private TimeSpan? _left;

    public Phase Phase { get; private set; } = Phase.Focus;
    public bool IsRunning { get; private set; }

    /// <summary>The work periods done since the last long break.</summary>
    public int Done { get; private set; }

    /// <summary>The length of the period: it is fixed when the period starts, so that a change of the settings waits for the next one.</summary>
    public TimeSpan Length { get; private set; } = TimeSpan.FromMinutes(settings.FocusMinutes);

    public TimeSpan Left => IsRunning ? Max(_end - time.GetUtcNow()) : _left ?? LengthOf(Phase);

    /// <summary>From 0 to 1.</summary>
    public double Progress => _left is null && !IsRunning ? 0 : Math.Clamp(1 - Left / Length, 0, 1);

    public void Start()
    {
        if (IsRunning) return;
        if (_left is null) Length = LengthOf(Phase);
        _end = time.GetUtcNow() + (_left ?? Length);
        IsRunning = true;
    }

    public void Pause()
    {
        if (!IsRunning) return;
        _left = Left;
        IsRunning = false;
    }

    /// <summary>The same period again, from its beginning.</summary>
    public void Reset()
    {
        (IsRunning, _left) = (false, null);
        Length = LengthOf(Phase);
    }

    /// <summary>Leaves the period: work that is left early does not count.</summary>
    public void Skip() => Enter(Phase == Phase.Focus ? Phase.ShortBreak : Phase.Focus);

    /// <summary>To call several times each second. Gives the period that has just ended, or null.</summary>
    public FinishedPeriod? Tick()
    {
        if (!IsRunning || Left > TimeSpan.Zero) return null;
        var finished = new FinishedPeriod(Phase, (int)Length.TotalMinutes);
        if (Phase == Phase.Focus)
        {
            Done++;
            Enter(Done >= settings.PeriodsBeforeLongBreak ? Phase.LongBreak : Phase.ShortBreak);
        }
        else
        {
            if (Phase == Phase.LongBreak) Done = 0;
            Enter(Phase.Focus);
        }
        if (settings.StartsNextAlone) Start();
        return finished;
    }

    private void Enter(Phase phase)
    {
        if (Phase == Phase.LongBreak) Done = 0;
        Phase = phase;
        Reset();
    }

    private TimeSpan LengthOf(Phase phase) => TimeSpan.FromMinutes(phase switch
    {
        Phase.Focus => settings.FocusMinutes, Phase.ShortBreak => settings.ShortMinutes, _ => settings.LongMinutes
    });

    private static TimeSpan Max(TimeSpan value) => value > TimeSpan.Zero ? value : TimeSpan.Zero;
}
