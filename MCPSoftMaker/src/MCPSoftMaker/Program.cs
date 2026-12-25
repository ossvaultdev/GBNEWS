using Avalonia;
using MCPSoftMaker.Core;
using MCPSoftMaker.Mcp;

namespace MCPSoftMaker;

public static class Program
{
    /// <summary>Told of a second start of the interface: the first window then comes to the front.</summary>
    public static SingleInterface? Interface { get; private set; }

    [STAThread]
    public static int Main(string[] args)
    {
        Computer.Prepare();
        if (args.Contains("--mcp"))
        {
            McpHost.RunAsync().GetAwaiter().GetResult();
            return 0;
        }

        if (!SingleInterface.TryOpen(Path.GetDirectoryName(Path.GetFullPath(MetadataStore.DefaultPath))!, out var opened)) return 0;
        using (Interface = opened) return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
