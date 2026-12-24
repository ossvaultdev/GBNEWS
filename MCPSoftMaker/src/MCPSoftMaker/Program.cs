using Avalonia;
using MCPSoftMaker.Mcp;

namespace MCPSoftMaker;

public static class Program
{
    private const string OpenSignal = "MCPSoftMaker.Open";

    /// <summary>Set by a second start of the interface: the first window then comes to the front.</summary>
    public static EventWaitHandle? Reopened { get; private set; }

    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Contains("--mcp"))
        {
            McpHost.RunAsync().GetAwaiter().GetResult();
            return 0;
        }

        if (OperatingSystem.IsWindows())
        {
            Reopened = new EventWaitHandle(false, EventResetMode.AutoReset, OpenSignal, out var first);
            if (!first)
            {
                Reopened.Set();
                return 0;
            }
        }
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
