using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

/// <summary>A server that runs language models.</summary>
public interface IChatClient
{
    Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(
        CancellationToken cancellationToken = default);

    Task<OllamaGenerationResult> GenerateAsync(
        OllamaGenerationRequest request,
        CancellationToken cancellationToken = default);
}

/// <summary>Any server that speaks the OpenAI protocol: LM Studio, Jan, llama.cpp or an online service.</summary>
public interface ICompatibleChatClient : IChatClient;

public interface IOllamaClient : IChatClient
{
    Task<bool> IsRunningAsync(CancellationToken cancellationToken = default);

    Task PullModelAsync(
        string modelName,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a GGUF file to Ollama under the given name.</summary>
    Task ImportModelAsync(
        string modelName,
        string filePath,
        string sha256,
        CancellationToken cancellationToken = default);

    /// <summary>Adds to Ollama a model with its own role and examples, on top of an installed one.</summary>
    Task CreateSpecialistAsync(
        string modelName,
        string from,
        string role,
        IReadOnlyList<OllamaChatMessage> examples,
        CancellationToken cancellationToken = default);
}

/// <summary>Starts the Ollama installed on this computer.</summary>
public interface IOllamaLauncher
{
    /// <summary>The program of Ollama, or null when it is not installed.</summary>
    string? FindProgram();

    /// <summary>Starts Ollama and waits for its answer.</summary>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>True when this program started the Ollama that is running.</summary>
    bool CanStop { get; }

    void Stop();
}
