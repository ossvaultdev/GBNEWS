using System;
using System.Threading;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;
using OmniAI.Data.Services;
using OmniAI.Desktop.ViewModels;
using OmniAI.Desktop.Views;
using OmniAI.Engines.Clients;
using OmniAI.Engines.Creation;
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
            var settings = StudioSettings.Load();
            UiText.SetLanguage(settings.Language ?? UiText.DefaultLanguage);
            services.AddSingleton(settings);
            services.AddHttpClient<IModelDownloader, HttpModelDownloader>();
            services.AddHttpClient<IOllamaClient, OllamaClient>(client => client.Timeout = Timeout.InfiniteTimeSpan);
            services.AddHttpClient<ICompatibleChatClient, CompatibleChatClient>(client => client.Timeout = Timeout.InfiniteTimeSpan);
            services.AddHttpClient<IComfyUiClient, ComfyUiClient>();
            services.AddSingleton<IOllamaLauncher, OllamaLauncher>();
            services.AddSingleton<ISpeechTranscriptionEngine, WhisperTranscriptionEngine>();
            services.AddSingleton<IOnnxInferenceEngine, OnnxInferenceEngine>();
            services.AddSingleton<CreationRunner>();
            services.AddSingleton<CreationServer>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();

            _services = services.BuildServiceProvider();
            var mainWindow = _services.GetRequiredService<MainWindow>();
            desktop.MainWindow = mainWindow;
            var viewModel = _services.GetRequiredService<MainViewModel>();
            viewModel.LoadProjectsCommand.Execute(null);
            if (settings.StartOllamaAutomatically && viewModel.IsOllama && !viewModel.IsOllamaMissing)
            {
                viewModel.StartOllamaCommand.Execute(null);
            }

            // Disposing the services also stops the Ollama started by this program.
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