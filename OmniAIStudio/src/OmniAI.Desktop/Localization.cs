using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop;

/// <summary>A text of a view in the chosen language: the English text is its argument. It changes with the language.</summary>
public sealed class TExtension(string text) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider) => new Source(text).ToBinding();

    private sealed class Source(string text) : IObservable<string>
    {
        public IDisposable Subscribe(IObserver<string> observer)
        {
            void Send() => observer.OnNext(UiText.T(text));
            Send();
            UiText.LanguageChanged += Send;
            return new Subscription(() => UiText.LanguageChanged -= Send);
        }
    }

    private sealed class Subscription(Action end) : IDisposable
    {
        public void Dispose() => end();
    }
}

public static class Converters
{
    /// <summary>The author of a message: the servers call them "user" and "assistant".</summary>
    public static IValueConverter Role { get; } = new FuncValueConverter<string?, string>(
        role => role == "user" ? UiText.T("You") : UiText.T("Assistant"));

    /// <summary>A small picture of a file, or nothing when it cannot be read.</summary>
    public static IValueConverter Picture { get; } = new FuncValueConverter<string?, Bitmap?>(path =>
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            using var stream = System.IO.File.OpenRead(path);
            return Bitmap.DecodeToWidth(stream, 640);
        }
        catch (Exception)
        {
            // The decoder has its own exceptions for a damaged file.
            return null;
        }
    });

    public static IValueConverter Percent { get; } = new FuncValueConverter<double, string>(
        value => value > 0 ? (value / 100).ToString("P0", UiText.Culture) : string.Empty);
}
