using System.IO.Pipes;

namespace MCPSoftMaker;

/// <summary>
/// Keeps one window for each user: a second start brings the first window to the front. A lock on a file and a pipe do it,
/// because named events only exist on Windows.
/// </summary>
public sealed class SingleInterface : IDisposable
{
    private readonly FileStream _lock;
    private readonly string _pipe;
    private readonly CancellationTokenSource _stop = new();

    private SingleInterface(FileStream file, string pipe) => (_lock, _pipe) = (file, pipe);

    /// <summary>Returns nothing when another window is already open, after having shown it.</summary>
    /// <param name="folder">The folder of the data: another one has its own window.</param>
    public static bool TryOpen(string folder, out SingleInterface? opened)
    {
        opened = null;
        var pipe = PipeName(folder);
        FileStream file;
        try
        {
            Directory.CreateDirectory(folder);
            file = new FileStream(Path.Combine(folder, "interface.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }
        catch (IOException)
        {
            // The first window may still be starting, or no window answers: this one then opens all the same.
            return !Show(pipe);
        }
        catch (UnauthorizedAccessException)
        {
            return true;
        }
        opened = new SingleInterface(file, pipe);
        return true;
    }

    /// <summary>Calls <paramref name="show"/>, on any thread, each time the program is started again.</summary>
    public async Task ListenAsync(Action show)
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                await using var server = new NamedPipeServerStream(_pipe, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await server.WaitForConnectionAsync(_stop.Token);
                show();
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // The caller left at once, or the pipe is not available: the next start opens a window of its own.
                await Task.Delay(500);
            }
        }
    }

    public void Dispose()
    {
        _stop.Cancel();
        _lock.Dispose();
    }

    private static bool Show(string pipe)
    {
        try
        {
            using var client = new NamedPipeClientStream(".", pipe, PipeDirection.Out, PipeOptions.CurrentUserOnly);
            client.Connect(5000);
            return true;
        }
        catch (Exception exception) when (exception is IOException or TimeoutException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // Short: a pipe is a file in the temporary folder of macOS, whose full name is limited to 104 characters.
    private static string PipeName(string folder)
    {
        var id = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Environment.UserName + "|" + Path.GetFullPath(folder)));
        return "softmaker-" + Convert.ToHexStringLower(id.AsSpan(0, 6));
    }
}
