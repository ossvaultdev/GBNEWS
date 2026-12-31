using System;
using Avalonia;
using Avalonia.Markup.Xaml;

namespace LMMarketPulse;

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
