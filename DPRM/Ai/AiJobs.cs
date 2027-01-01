using System.Collections.Concurrent;
using GBNews_PRJ1.Tables;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Ai;

/// <summary>A few rows calculated to try a model. Nothing is written in the table.</summary>
public sealed record AiPreview(IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<string>> Rows);

/// <summary>A long work of a model: a training, a download or the calculation of a column.</summary>
public sealed class AiJob(string title, int workspaceId)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title => title;
    public int WorkspaceId => workspaceId;

    /// <summary>From 0 to 1.</summary>
    public double Progress { get; set; }
    public string Step { get; set; } = string.Empty;
    public string State { get; internal set; } = Running;
    public string Message { get; internal set; } = string.Empty;
    public AiPreview? Preview { get; set; }
    internal CancellationTokenSource Stop { get; } = new();

    public const string Running = "running", Done = "done", Failed = "failed", Stopped = "stopped";
}

/// <summary>One work at a time for each user. The pages follow it, and can stop it.</summary>
public sealed class AiJobs(ILogger<AiJobs> logger) : IDisposable
{
    private readonly ConcurrentDictionary<string, AiJob> _jobs = new();

    public AiJob? Find(string userId) => _jobs.GetValueOrDefault(userId);

    public void Start(string userId, string title, int workspaceId, Func<AiJob, CancellationToken, Task<string>> work)
    {
        var job = new AiJob(title, workspaceId);
        _jobs.AddOrUpdate(userId, job, (_, known) => known.State == AiJob.Running
            ? throw new TableException(T("A model is already working. Wait for its end, or stop it."))
            : job);
        _ = Task.Run(async () =>
        {
            try
            {
                job.Message = await work(job, job.Stop.Token);
                job.Progress = 1;
                job.State = AiJob.Done;
            }
            catch (OperationCanceledException) when (job.Stop.IsCancellationRequested)
            {
                job.Message = T("Stopped: nothing was changed.");
                job.State = AiJob.Stopped;
            }
            catch (Exception exception)
            {
                if (!IsExpected(exception)) logger.LogError(exception, "The work of a model failed.");
                job.Message = Explain(exception);
                job.State = AiJob.Failed;
            }
        });
    }

    public void Stop(string userId) => Find(userId)?.Stop.Cancel();

    /// <summary>Forgets a finished work.</summary>
    public void Close(string userId)
    {
        if (Find(userId) is { } job && job.State != AiJob.Running) _jobs.TryRemove(KeyValuePair.Create(userId, job));
    }

    public void Dispose()
    {
        foreach (var job in _jobs.Values) job.Stop.Cancel();
    }

    /// <summary>A problem that the user can correct, with a message for them.</summary>
    public static bool IsExpected(Exception exception) =>
        exception is TableException or InvalidDataException or HttpRequestException or IOException or UnauthorizedAccessException
            or KeyNotFoundException or NotSupportedException or InvalidOperationException or TimeoutException or ArgumentException or OperationCanceledException;

    public static string Explain(Exception exception) => exception switch
    {
        HttpRequestException { HttpRequestError: HttpRequestError.ConnectionError } =>
            F("The AI server does not answer: start Ollama in AI MODELS, or check the address. ({0})", exception.Message),
        OperationCanceledException => T("The server took too long to answer."),
        _ => exception.Message
    };
}
