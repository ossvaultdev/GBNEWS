using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCPSoftMaker.Core;

namespace MCPSoftMaker.ViewModels;

/// <summary>A page that does one long work at a time, with its progress, a way to cancel it and the reason of a failure.</summary>
public abstract partial class WorkPage : ObservableObject, IPage
{
    private CancellationTokenSource? _cancellation;

    [ObservableProperty] public partial string Status { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    public partial bool IsBusy { get; set; }
    public bool IsIdle => !IsBusy;

    public void RefuseToLeave() => Status = "Wait until the work in progress ends, or cancel it, before opening another page.";

    public virtual void Rewrite() { }

    public void StopWork() => _cancellation?.Cancel();

    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void Cancel() => StopWork();

    /// <summary>Does the work, then <paramref name="then"/> once the page is free again.</summary>
    protected async Task WorkAsync<T>(Func<IProgress<string>, CancellationToken, Task<T>> work, Action<T> then)
    {
        if (IsBusy) return;
        IsBusy = true;
        _cancellation = new CancellationTokenSource();
        T result;
        try
        {
            // A late progress must not replace the result.
            result = await work(new Progress<string>(text => { if (IsBusy) Status = text; }), _cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            Status = "Cancelled.";
            return;
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Status = Failures.Explain(exception);
            return;
        }
        finally
        {
            _cancellation.Dispose();
            _cancellation = null;
            IsBusy = false;
        }
        then(result);
    }

    protected void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (Failures.IsExpected(exception))
        {
            Status = Failures.Explain(exception);
        }
    }
}
