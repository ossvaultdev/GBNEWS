using System.Text;
using Avalonia.Threading;

namespace MCPSoftMaker.ViewModels;

/// <summary>
/// Shows the output of a program that can write thousands of lines: they arrive on any thread, are drawn
/// together a few times each second, and only the end of a very long output is kept.
/// </summary>
public sealed class OutputBuffer(Action<string> show) : IProgress<string>
{
    private const int Maximum = 200_000;
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(150);
    private readonly StringBuilder _text = new();
    private bool _waiting;

    public void Start(string text)
    {
        lock (_text) _text.Clear().Append(text);
        Flush();
    }

    public void Report(string line)
    {
        lock (_text)
        {
            _text.AppendLine(line);
            if (_text.Length > Maximum) _text.Remove(0, _text.Length - Maximum * 3 / 4);
            if (_waiting) return;
            _waiting = true;
        }
        Dispatcher.UIThread.Post(() => DispatcherTimer.RunOnce(Flush, Interval));
    }

    /// <summary>Shows at once what has arrived. Called on the thread of the interface.</summary>
    public void Flush()
    {
        string text;
        lock (_text)
        {
            _waiting = false;
            text = _text.ToString();
        }
        show(text);
    }
}
