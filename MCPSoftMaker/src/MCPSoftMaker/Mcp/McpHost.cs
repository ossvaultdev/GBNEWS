using System.Diagnostics;
using MCPSoftMaker.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MCPSoftMaker.Mcp;

public static class McpHost
{
    public static async Task RunAsync()
    {
        var builder = Host.CreateApplicationBuilder(
            new HostApplicationBuilderSettings { ContentRootPath = AppContext.BaseDirectory });
        // The standard output carries the protocol: nothing else may be written to it.
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Services.AddSingleton(_ => new MetadataStore());
        builder.Services.AddSingleton<DesignService>();
        builder.Services.AddSingleton<ProjectService>();
        builder.Services.AddSingleton<PackageService>();
        builder.Services.AddSingleton<ModelService>();
        builder.Services.AddSingleton<FinanceService>();
        builder.Services.AddSingleton<AgentService>();
        builder.Services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithTools<SoftMakerTools>()
            .WithPrompts<SoftMakerPrompts>();
        await builder.Build().RunAsync();
    }

    public static void OpenInterface()
    {
        var program = Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "MCPSoftMaker.exe" : "MCPSoftMaker");
        // Through the shell, so that the window does not hold the standard output of the server.
        var start = OperatingSystem.IsWindows()
            ? new ProcessStartInfo(program) { UseShellExecute = true }
            : new ProcessStartInfo("/bin/sh", ["-c", "\"$0\" </dev/null >/dev/null 2>&1 &", program]);
        start.WorkingDirectory = AppContext.BaseDirectory;
        Process.Start(start)?.Dispose();
    }
}
