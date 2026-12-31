using Avalonia;
using Avalonia.Headless;

namespace LMMarketPulse.Tests;

/// <summary>The windows belong to one thread, and follow the language: every test that changes it runs there.</summary>
public sealed class UiThread : IDisposable
{
    private readonly HeadlessUnitTestSession _session = HeadlessUnitTestSession.StartNew(typeof(UiThread));

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseSkia()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
        .WithInterFont();

    public Task Run(Action test) => _session.Dispatch(() =>
    {
        UiText.SetLanguage(UiText.English);
        try
        {
            test();
        }
        finally
        {
            UiText.SetLanguage(UiText.English);
        }
    }, CancellationToken.None);

    public void Dispose() => _session.Dispose();
}

[CollectionDefinition("Language")]
public sealed class LanguageCollection : ICollectionFixture<UiThread>;
