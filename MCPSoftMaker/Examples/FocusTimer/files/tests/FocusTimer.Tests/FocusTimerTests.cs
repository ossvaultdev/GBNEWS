using FocusTimer;
using Xunit;

namespace FocusTimer.Tests;

/// <summary>A clock that the test moves by hand: an hour passes at once.</summary>
public sealed class HandClock : TimeProvider
{
    private DateTimeOffset _now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override DateTimeOffset GetUtcNow() => _now;
    public override long GetTimestamp() => _now.Ticks;
    public void Pass(double seconds) => _now = _now.AddSeconds(seconds);
}

public class FocusClockTests
{
    private readonly HandClock _time = new();

    [Fact]
    public void Work_and_breaks_alternate_with_a_long_break_at_the_end()
    {
        var clock = new FocusClock(new FocusSettings { PeriodsBeforeLongBreak = 2, StartsNextAlone = true }, _time);
        clock.Start();
        var phases = new List<Phase>();
        foreach (var minutes in new[] { 25, 5, 25, 15, 25 })
        {
            phases.Add(clock.Phase);
            _time.Pass(minutes * 60 - 1);
            Assert.Null(clock.Tick());
            _time.Pass(1);
            Assert.Equal(minutes, clock.Tick()?.Minutes);
        }
        Assert.Equal([Phase.Focus, Phase.ShortBreak, Phase.Focus, Phase.LongBreak, Phase.Focus], phases);
        Assert.Equal(1, clock.Done);
    }

    [Fact]
    public void A_pause_keeps_the_time_that_is_left()
    {
        var clock = new FocusClock(new FocusSettings(), _time);
        clock.Start();
        _time.Pass(600);
        clock.Pause();
        _time.Pass(3600);
        Assert.Equal(TimeSpan.FromMinutes(15), clock.Left);
        Assert.Equal(0.4, clock.Progress, 6);
        clock.Start();
        _time.Pass(60);
        Assert.Equal(TimeSpan.FromMinutes(14), clock.Left);
        clock.Reset();
        Assert.Equal((TimeSpan.FromMinutes(25), 0d, false), (clock.Left, clock.Progress, clock.IsRunning));
    }

    [Fact]
    public void A_period_that_is_left_early_does_not_count()
    {
        var clock = new FocusClock(new FocusSettings(), _time);
        clock.Start();
        _time.Pass(600);
        clock.Skip();
        Assert.Equal((Phase.ShortBreak, 0, false), (clock.Phase, clock.Done, clock.IsRunning));
        Assert.Null(clock.Tick());
    }

    [Fact]
    public void A_change_of_the_settings_waits_for_the_next_period()
    {
        var settings = new FocusSettings();
        var clock = new FocusClock(settings, _time);
        clock.Start();
        _time.Pass(60);
        settings.FocusMinutes = 50;
        Assert.Equal(TimeSpan.FromMinutes(24), clock.Left);
        clock.Reset();
        Assert.Equal(TimeSpan.FromMinutes(50), clock.Left);
    }
}

public class LapWatchTests
{
    [Fact]
    public void Laps_are_measured_and_compared()
    {
        var time = new HandClock();
        var watch = new LapWatch(time);
        Assert.Null(watch.AddLap());
        watch.Start();
        foreach (var seconds in new[] { 10.5, 8.25, 12 })
        {
            time.Pass(seconds);
            watch.AddLap();
        }
        watch.Stop();
        time.Pass(100);
        Assert.Equal(TimeSpan.FromSeconds(30.75), watch.Elapsed);
        Assert.Equal((2, 3), (watch.Fastest!.Number, watch.Slowest!.Number));
        Assert.Equal(TimeSpan.FromSeconds(10.25), watch.Average);
        Assert.Equal("Lap,Seconds,Total\n1,10.50,10.50\n2,8.25,18.75\n3,12.00,30.75\n", watch.ToCsv());
        watch.Start();
        time.Pass(1);
        Assert.Equal((TimeSpan.FromSeconds(31.75), TimeSpan.FromSeconds(1)), (watch.Elapsed, watch.CurrentLap));
        watch.Reset();
        Assert.Equal((TimeSpan.Zero, 0), (watch.Elapsed, watch.Laps.Count));
    }

    [Fact]
    public void The_time_is_written_with_its_hundredths()
    {
        Assert.Equal("01:02.34", LapWatch.Show(TimeSpan.FromSeconds(62.345)));
        Assert.Equal("1:00:00.00", LapWatch.Show(TimeSpan.FromHours(1)));
    }
}

public class FocusStoreTests
{
    [Fact]
    public void The_history_is_kept_and_counted()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var store = new FocusStore(folder.FullName);
            store.Settings.DailyGoal = 3;
            store.SaveSettings();
            foreach (var (day, task) in new[] { (7, "Report"), (9, "Code"), (10, "Code"), (10, "Report"), (10, "Code") }) store.Add(new Entry(new DateTime(2026, 3, day, 10, 0, 0), 25, task));
            store = new FocusStore(folder.FullName);
            var today = new DateOnly(2026, 3, 10);
            Assert.Equal((3, 3, 2), (store.Settings.DailyGoal, store.PeriodsOn(today), store.Streak(today)));
            Assert.Equal([0, 0, 0, 25, 0, 25, 75], store.Week(today).Select(d => d.Minutes));
            Assert.Equal(new TaskTotal("Code", 3, 75), store.Tasks()[0]);
            // The day that begins does not break the days in a row.
            Assert.Equal((2, 0), (store.Streak(today.AddDays(1)), store.Streak(today.AddDays(2))));
            File.WriteAllText(Path.Combine(folder.FullName, "history.json"), "damaged");
            Assert.Empty(new FocusStore(folder.FullName).Entries);
            Assert.True(File.Exists(Path.Combine(folder.FullName, "history.json.damaged")));
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
