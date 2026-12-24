using Avalonia;
using System.IO;
using System;

namespace LMMarketPulse;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception exception)
        {
            WriteCrashLog(exception);
            throw;
        }
    }
    
    private static void WriteCrashLog(Exception exception)
    {
        try
        {
            // The installation folder can be read-only, unlike the user data folder.
            var directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LMMarketPulse");
            Directory.CreateDirectory(directory);
            File.WriteAllText(
                Path.Combine(directory, "LMMarketPulse-crash.log"),
                $"{DateTimeOffset.Now:O}{Environment.NewLine}{exception}");
        }
        catch (Exception logException) when (logException is IOException or UnauthorizedAccessException)
        {
            // Never hide the original error.
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new Win32PlatformOptions
            {
                RenderingMode = [Win32RenderingMode.Software]
            })
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
