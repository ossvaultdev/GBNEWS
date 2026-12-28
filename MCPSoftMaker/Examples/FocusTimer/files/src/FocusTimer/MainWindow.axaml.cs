using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

namespace FocusTimer;

public sealed record LapRow(string Name, string Time, string Total, string Mark, IBrush Color);

public sealed record DayBar(string Day, string Minutes, double Height, string Tip);

public sealed record TaskRow(string Task, string Time);

/// <summary>Shows the clock, the stopwatch and the history. The three are separate classes, tested without a window.</summary>
public partial class MainWindow : Window
{
    private static readonly IBrush Work = Brush.Parse("#E4573D"), Rest = Brush.Parse("#3DAA6D"), Long = Brush.Parse("#3FA7D6");
    private readonly FocusStore _store;
    private readonly TimeProvider _time;
    private readonly FocusClock _clock;
    private readonly LapWatch _watch;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(40) };
    private bool _asksToClear;

    public MainWindow() : this(new FocusStore(FocusStore.DefaultFolder), TimeProvider.System) { }

    public MainWindow(FocusStore store, TimeProvider time)
    {
        InitializeComponent();
        (_store, _time) = (store, time);
        (_clock, _watch) = (new FocusClock(store.Settings, time), new LapWatch(time));
        var settings = store.Settings;
        (FocusBox.Value, ShortBox.Value, LongBox.Value) = (settings.FocusMinutes, settings.ShortMinutes, settings.LongMinutes);
        (PeriodsBox.Value, GoalBox.Value) = (settings.PeriodsBeforeLongBreak, settings.DailyGoal);
        (NextBox.IsChecked, SoundBox.IsChecked, TaskBox.Text) = (settings.StartsNextAlone, settings.PlaysSound, settings.LastTask);
        foreach (var box in new[] { FocusBox, ShortBox, LongBox, PeriodsBox, GoalBox }) box.ValueChanged += (_, _) => KeepSettings();
        foreach (var box in new[] { NextBox, SoundBox }) box.IsCheckedChanged += (_, _) => KeepSettings();
        _timer.Tick += (_, _) => Refresh();
        _timer.Start();
        Closed += (_, _) =>
        {
            _timer.Stop();
            store.SaveSettings();
        };
        StatusText.Text = "Space: start or pause. L: lap. R: reset. Ctrl+1, 2, 3: pages.";
        ShowTimer();
        ShowLaps();
        ShowStatistics();
    }

    private DateOnly Today => DateOnly.FromDateTime(_time.GetLocalNow().DateTime);

    /// <summary>One step of the clock: the timer calls it, and so do the tests.</summary>
    public void Refresh()
    {
        if (_clock.Tick() is { } finished) Finish(finished);
        if (_clock.IsRunning) ShowTimer();
        if (_watch.IsRunning) ShowWatch();
    }

    private void Finish(FinishedPeriod finished)
    {
        if (finished.Phase == Phase.Focus)
        {
            var task = string.IsNullOrWhiteSpace(TaskBox.Text) ? "Without a name" : TaskBox.Text.Trim();
            _store.Add(new Entry(_time.GetLocalNow().DateTime, finished.Minutes, task));
            ShowStatistics();
        }
        StatusText.Text = finished.Phase == Phase.Focus ? "Well done: take a break." : "The break is over: back to work.";
        if (_store.Settings.PlaysSound) Sound.Play();
        // Seen also when another program is in front.
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        ShowTimer();
    }

    private void ShowTimer()
    {
        var left = TimeSpan.FromSeconds(Math.Ceiling(_clock.Left.TotalSeconds));
        TimeText.Text = $"{(int)left.TotalMinutes:00}:{left.Seconds:00}";
        (PhaseText.Text, PhaseText.Foreground) = _clock.Phase switch
        {
            Phase.Focus => ("Focus", Work), Phase.ShortBreak => ("Short break", Rest), _ => ("Long break", Long)
        };
        (FocusRing.Stroke, FocusRing.Value) = (PhaseText.Foreground, _clock.Progress);
        var periods = _store.Settings.PeriodsBeforeLongBreak;
        CycleText.Text = new string('●', Math.Min(_clock.Done, periods)) + new string('○', Math.Max(0, periods - _clock.Done));
        StartButton.Content = _clock.IsRunning ? "Pause" : _clock.Progress > 0 ? "Continue" : "Start";
        Title = _clock.IsRunning ? $"{TimeText.Text} {PhaseText.Text}" : "FocusTimer";
        var (done, goal) = (_store.PeriodsOn(Today), _store.Settings.DailyGoal);
        (GoalText.Text, GoalBar.Maximum, GoalBar.Value) = ($"{done} of {goal} periods today" + (done >= goal ? ": goal reached" : ""), goal, Math.Min(done, goal));
    }

    private void ShowWatch()
    {
        WatchText.Text = LapWatch.Show(_watch.Elapsed);
        LapText.Text = _watch.Laps.Count == 0 ? "" : $"Lap {_watch.Laps.Count + 1}   {LapWatch.Show(_watch.CurrentLap)}";
        WatchRing.Value = _watch.Elapsed.TotalSeconds % 60 / 60;
        WatchButton.Content = _watch.IsRunning ? "Stop" : _watch.Elapsed > TimeSpan.Zero ? "Continue" : "Start";
        LapButton.IsEnabled = _watch.IsRunning;
    }

    private void ShowLaps()
    {
        var (fastest, slowest) = (_watch.Fastest, _watch.Slowest);
        LapList.ItemsSource = _watch.Laps.Reverse().Select(lap => new LapRow($"Lap {lap.Number}", LapWatch.Show(lap.Time), LapWatch.Show(lap.Total),
            lap == fastest ? "Fastest" : lap == slowest ? "Slowest" : "", lap == fastest ? Rest : Work)).ToArray();
        LapSummary.Text = _watch.Laps.Count == 0 ? "Click Lap to keep an intermediate time." : $"{_watch.Laps.Count} laps, {LapWatch.Show(_watch.Average)} on average";
        ExportButton.IsEnabled = _watch.Laps.Count > 0;
        ShowWatch();
    }

    private void ShowStatistics()
    {
        var week = _store.Week(Today);
        var highest = Math.Max(1, week.Max(d => d.Minutes));
        (TodayText.Text, WeekText.Text, StreakText.Text) = (Hours(week[^1].Minutes), Hours(week.Sum(d => d.Minutes)), $"{_store.Streak(Today)}");
        WeekChart.ItemsSource = week.Select(d => new DayBar(d.Day.ToString("ddd", CultureInfo.InvariantCulture), d.Minutes == 0 ? "" : $"{d.Minutes}",
            120.0 * d.Minutes / highest, $"{d.Day:yyyy-MM-dd}: {Hours(d.Minutes)}")).ToArray();
        TaskList.ItemsSource = _store.Tasks().Select(t => new TaskRow(t.Task, $"{Hours(t.Minutes)} in {t.Periods} periods")).ToArray();
        ClearButton.IsEnabled = _store.Entries.Count > 0;
    }

    private static string Hours(int minutes) => minutes < 60 ? $"{minutes} min" : $"{minutes / 60} h {minutes % 60:00}";

    private void KeepSettings()
    {
        var settings = _store.Settings;
        settings.FocusMinutes = (int)(FocusBox.Value ?? settings.FocusMinutes);
        settings.ShortMinutes = (int)(ShortBox.Value ?? settings.ShortMinutes);
        settings.LongMinutes = (int)(LongBox.Value ?? settings.LongMinutes);
        settings.PeriodsBeforeLongBreak = (int)(PeriodsBox.Value ?? settings.PeriodsBeforeLongBreak);
        settings.DailyGoal = (int)(GoalBox.Value ?? settings.DailyGoal);
        (settings.StartsNextAlone, settings.PlaysSound) = (NextBox.IsChecked == true, SoundBox.IsChecked == true);
        _store.SaveSettings();
        ShowTimer();
    }

    private void OnTask(object? sender, TextChangedEventArgs e) => _store.Settings.LastTask = TaskBox.Text ?? "";

    private void OnStart(object? sender, RoutedEventArgs e)
    {
        if (_clock.IsRunning) _clock.Pause();
        else _clock.Start();
        ShowTimer();
    }

    private void OnReset(object? sender, RoutedEventArgs e)
    {
        _clock.Reset();
        ShowTimer();
    }

    private void OnSkip(object? sender, RoutedEventArgs e)
    {
        _clock.Skip();
        ShowTimer();
    }

    private void OnWatch(object? sender, RoutedEventArgs e)
    {
        if (_watch.IsRunning) _watch.Stop();
        else _watch.Start();
        ShowWatch();
    }

    private void OnLap(object? sender, RoutedEventArgs e)
    {
        if (_watch.AddLap() is not null) ShowLaps();
    }

    private void OnWatchReset(object? sender, RoutedEventArgs e)
    {
        _watch.Reset();
        ShowLaps();
    }

    private async void OnExport(object? sender, RoutedEventArgs e)
    {
        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { SuggestedFileName = "laps.csv", DefaultExtension = "csv" });
            if (file is null) return;
            await using var stream = await file.OpenWriteAsync();
            await using var writer = new StreamWriter(stream);
            await writer.WriteAsync(_watch.ToCsv());
            StatusText.Text = $"Saved: {file.Name}";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = exception.Message;
        }
    }

    /// <summary>The first click asks, the second one clears.</summary>
    private void OnClear(object? sender, RoutedEventArgs e)
    {
        _asksToClear = !_asksToClear;
        ClearButton.Content = _asksToClear ? "Click again to clear all" : "Clear the history";
        if (_asksToClear) return;
        _store.ClearHistory();
        ShowStatistics();
        ShowTimer();
    }

    private void OnTop(object? sender, RoutedEventArgs e) => Topmost = TopBox.IsChecked == true;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || FocusManager?.GetFocusedElement() is TextBox) return;
        if (e.KeyModifiers == KeyModifiers.Control && e.Key is >= Key.D1 and <= Key.D3)
        {
            Pages.SelectedIndex = e.Key - Key.D1;
            e.Handled = true;
        }
        if (e.KeyModifiers != KeyModifiers.None) return;
        var watch = Pages.SelectedIndex == 1;
        e.Handled = true;
        if (e.Key == Key.Space && watch) OnWatch(null, e);
        else if (e.Key == Key.Space && Pages.SelectedIndex == 0) OnStart(null, e);
        else if (e.Key == Key.R && watch) OnWatchReset(null, e);
        else if (e.Key == Key.R && Pages.SelectedIndex == 0) OnReset(null, e);
        else if (e.Key == Key.L && watch) OnLap(null, e);
        else if (e.Key == Key.S && Pages.SelectedIndex == 0) OnSkip(null, e);
        else e.Handled = false;
    }
}
