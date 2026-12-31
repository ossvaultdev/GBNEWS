using OmniAI.Core.Creation;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;

namespace OmniAI.Engines.Creation;

/// <summary>Asks any created model, whatever its kind.</summary>
public sealed class CreationRunner(IOllamaClient ollama, IOnnxInferenceEngine onnx)
{
    private readonly Lock _lock = new();
    private (string Path, DateTime Written, CreatedModel Model)? _last;

    public IOnnxInferenceEngine Onnx => onnx;

    /// <param name="explain">The details for a person, instead of the short answer for a program.</param>
    /// <param name="progress">Receives the answer of each box of a combined model.</param>
    public async Task<string> AskAsync(
        CreationStore store,
        CreationCard card,
        string question,
        byte[]? image = null,
        bool explain = false,
        IProgress<(string Box, string Answer)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new InvalidDataException(UiText.T("Write a question first."));
        }

        switch (card.Kind)
        {
            case CreationKind.Combined:
                return await new CombinedModel(card.Boxes, card.Links).RunAsync(
                    question,
                    (name, text, token) => name.Equals(card.Name, StringComparison.OrdinalIgnoreCase)
                        ? throw new InvalidDataException(UiText.F("{0} would ask itself: remove it from the drawing.", card.Name))
                        : AskAsync(store, store.Find(name), text, image, cancellationToken: token),
                    progress,
                    cancellationToken);
            case CreationKind.Specialist:
                var answer = await ollama.GenerateAsync(
                    new OllamaGenerationRequest(
                        card.Engine,
                        question,
                        image is null ? null : [Convert.ToBase64String(image)],
                        Messages(card.Examples),
                        new ChatOptions(card.Role, Temperature: 0.3)),
                    cancellationToken);
                return answer.Response;
            case CreationKind.Onnx:
                return await onnx.AskAsync(store.OnnxPath(card.Name), question, cancellationToken);
            default:
                return await Task.Run(() =>
                {
                    var model = Load(store, card);
                    return explain ? model.Explain(question) : model.Ask(question);
                }, cancellationToken);
        }
    }

    /// <summary>The examples, as a conversation that the model imitates.</summary>
    public static OllamaChatMessage[] Messages(IEnumerable<Labeled> examples) => examples
        .SelectMany(e => new[] { new OllamaChatMessage("user", e.Text), new OllamaChatMessage("assistant", e.Label) }).ToArray();

    private CreatedModel Load(CreationStore store, CreationCard card)
    {
        var path = store.ModelPath(card.Name);
        var written = File.GetLastWriteTimeUtc(path);
        lock (_lock)
        {
            if (_last is { } last && last.Path == path && last.Written == written)
            {
                return last.Model;
            }

            var model = store.Load(card);
            _last = (path, written, model);
            return model;
        }
    }
}
