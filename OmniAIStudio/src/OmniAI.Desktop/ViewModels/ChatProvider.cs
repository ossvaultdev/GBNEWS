using System;
using System.Collections.Generic;
using System.Linq;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Desktop.ViewModels;

/// <summary>A server that can answer in the chat.</summary>
public sealed record ChatProvider(string Name, bool IsOllama, string Address)
{
    public static IReadOnlyList<ChatProvider> All { get; } =
    [
        new("Ollama", true, StudioSettings.DefaultOllamaAddress),
        new("LM Studio", false, "http://127.0.0.1:1234/v1"),
        new("Jan", false, "http://127.0.0.1:1337/v1"),
        new("GPT4All", false, "http://127.0.0.1:4891/v1"),
        new("llama.cpp server", false, "http://127.0.0.1:8080/v1"),
        new("OpenAI API", false, "https://api.openai.com/v1"),
        new("Mistral API", false, "https://api.mistral.ai/v1")
    ];

    public string Description => IsOllama
        ? UiText.T("Free, runs on this computer. The program starts it, installs its models and uses the files of the Models tab.")
        : Address.StartsWith("https", StringComparison.Ordinal)
            ? UiText.T("Online service: your messages leave this computer, a key is needed and the service may charge you.")
            : UiText.T("Runs on this computer. Load a model in this program and start its local server, then press REFRESH.");

    public static ChatProvider Find(StudioSettings settings) => settings.ChatProvider == StudioSettings.OllamaProvider
        ? All[0]
        : All.FirstOrDefault(provider => !provider.IsOllama && provider.Address == settings.CompatibleAddress) ?? All[1];
}

/// <summary>A model that Ollama can install, as shown in the configuration window.</summary>
public sealed record SuggestionRow(string Name, string Publisher, string Description, bool IsInstalled);
