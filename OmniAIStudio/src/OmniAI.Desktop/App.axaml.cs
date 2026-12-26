using System;
using System.Threading;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using OmniAI.Core.Interfaces;
using OmniAI.Data.Services;
using OmniAI.Desktop.ViewModels;
using OmniAI.Desktop.Views;
using OmniAI.Engines.Clients;
using OmniAI.Engines.Services;

namespace OmniAI.Desktop;

public partial class App : Application
{
    private ServiceProvider? _services;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection();
            services.AddSingleton<IProjectWorkspaceService, ProjectWorkspaceService>();
            services.AddHttpClient<IModelDownloader, HttpModelDownloader>();
            // Both servers listen on IPv4 only by default. "localhost" tries IPv6 first,
            // which costs two seconds for every new connection on Windows.
            services.AddHttpClient<IOllamaClient, OllamaClient>(client =>
            {
                client.BaseAddress = new Uri("http://127.0.0.1:11434/");
                client.Timeout = Timeout.InfiniteTimeSpan;
            });
            services.AddHttpClient<IComfyUiClient, ComfyUiClient>(client =>
                client.BaseAddress = new Uri("http://127.0.0.1:8188/"));
            services.AddSingleton<ISpeechTranscriptionEngine, WhisperTranscriptionEngine>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();

            _services = services.BuildServiceProvider();
            var mainWindow = _services.GetRequiredService<MainWindow>();
            desktop.MainWindow = mainWindow;
            _services.GetRequiredService<MainViewModel>().LoadProjectsCommand.Execute(null);
            desktop.Exit += (_, _) => _services.Dispose();

            // À la première utilisation (ou après un changement de l'avis), l'avis légal
            // doit être accepté avant toute chose. Refuser ferme le programme.
            if (!LegalGate.Accepted)
            {
                mainWindow.Opened += async (_, _) =>
                {
                    var accepted = await new LegalWindow().ShowDialog<bool>(mainWindow);
                    if (accepted) LegalGate.Accept();
                    else mainWindow.Close();
                };
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}