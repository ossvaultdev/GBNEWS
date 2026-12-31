using System.Text.Json;
using System.Text.Json.Nodes;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Images;

/// <summary>The settings of a picture. A null setting is not in the workflow, or keeps its value.</summary>
public sealed record ComfySettings
{
    public string? Checkpoint { get; init; }
    public string? Prompt { get; init; }
    public string? NegativePrompt { get; init; }
    public long? Seed { get; init; }
    public int? Steps { get; init; }
    public double? Guidance { get; init; }
    public string? Sampler { get; init; }
    public string? Scheduler { get; init; }
    public double? Denoise { get; init; }
    public int? Width { get; init; }
    public int? Height { get; init; }
    public int? Count { get; init; }
}

/// <summary>Reads and changes the settings of a ComfyUI workflow exported in the API format.</summary>
public static class ComfyWorkflow
{
    /// <summary>The text to image workflow of the program, for the users who have no workflow.</summary>
    public static JsonObject CreateDefault() => JsonNode.Parse("""
        {
          "3": {"class_type": "KSampler", "inputs": {"seed": 0, "steps": 20, "cfg": 7.0, "sampler_name": "euler", "scheduler": "normal", "denoise": 1.0,
                "model": ["4", 0], "positive": ["6", 0], "negative": ["7", 0], "latent_image": ["5", 0]}},
          "4": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": ""}},
          "5": {"class_type": "EmptyLatentImage", "inputs": {"width": 512, "height": 512, "batch_size": 1}},
          "6": {"class_type": "CLIPTextEncode", "inputs": {"text": "", "clip": ["4", 1]}},
          "7": {"class_type": "CLIPTextEncode", "inputs": {"text": "", "clip": ["4", 1]}},
          "8": {"class_type": "VAEDecode", "inputs": {"samples": ["3", 0], "vae": ["4", 2]}},
          "9": {"class_type": "SaveImage", "inputs": {"filename_prefix": "OmniAIStudio", "images": ["8", 0]}}
        }
        """)!.AsObject();

    public static JsonObject Parse(string json)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(json);
        }
        catch (JsonException)
        {
            node = null;
        }

        if (node is JsonObject workflow)
        {
            if (workflow["nodes"] is JsonArray)
            {
                throw new InvalidDataException(UiText.T(
                    "This workflow is in the format of the ComfyUI interface. In ComfyUI, use “Export (API)” and choose that file."));
            }

            // Some tools save {"prompt": {...}}.
            if (workflow["prompt"] is JsonObject inner && !IsNode(inner))
            {
                workflow = inner.DeepClone().AsObject();
            }

            if (workflow.Count > 0 && workflow.All(item => IsNode(item.Value)))
            {
                return workflow;
            }
        }

        throw new InvalidDataException(UiText.T("This file is not a ComfyUI workflow in the API format."));
    }

    public static ComfySettings Read(JsonObject workflow)
    {
        var sampler = Sampler(workflow);
        var size = Size(workflow);
        return new ComfySettings
        {
            Checkpoint = Text(With(workflow, "ckpt_name")?["ckpt_name"]),
            Prompt = Text(Prompt(workflow, sampler, "positive")?["text"]),
            NegativePrompt = Text(Prompt(workflow, sampler, "negative")?["text"]),
            Seed = (long?)Number(sampler?["seed"] ?? sampler?["noise_seed"]),
            Steps = (int?)Number(sampler?["steps"]),
            Guidance = Number(sampler?["cfg"]),
            Sampler = Text(sampler?["sampler_name"]),
            Scheduler = Text(sampler?["scheduler"]),
            Denoise = Number(sampler?["denoise"]),
            Width = (int?)Number(size?["width"]),
            Height = (int?)Number(size?["height"]),
            Count = (int?)Number(size?["batch_size"])
        };
    }

    /// <summary>Writes the settings that the workflow already has as plain values; the links are kept.</summary>
    public static void Apply(JsonObject workflow, ComfySettings settings)
    {
        var sampler = Sampler(workflow);
        var size = Size(workflow);
        var positive = Prompt(workflow, sampler, "positive");
        var negative = Prompt(workflow, sampler, "negative");
        Set(With(workflow, "ckpt_name"), "ckpt_name", string.IsNullOrWhiteSpace(settings.Checkpoint) ? null : settings.Checkpoint);
        Set(positive, "text", settings.Prompt);
        if (!ReferenceEquals(positive, negative))
        {
            Set(negative, "text", settings.NegativePrompt);
        }

        Set(sampler, "seed", settings.Seed);
        Set(sampler, "noise_seed", settings.Seed);
        Set(sampler, "steps", settings.Steps);
        Set(sampler, "cfg", settings.Guidance);
        Set(sampler, "sampler_name", settings.Sampler);
        Set(sampler, "scheduler", settings.Scheduler);
        Set(sampler, "denoise", settings.Denoise);
        Set(size, "width", settings.Width);
        Set(size, "height", settings.Height);
        Set(size, "batch_size", settings.Count);
    }

    private static bool IsNode(JsonNode? node) =>
        node is JsonObject item && item["class_type"] is JsonValue && item["inputs"] is JsonObject;

    private static IEnumerable<JsonObject> Inputs(JsonObject workflow) =>
        workflow.Select(item => item.Value!["inputs"]!.AsObject());

    private static JsonObject? With(JsonObject workflow, string input) =>
        Inputs(workflow).FirstOrDefault(inputs => inputs[input] is JsonValue);

    private static JsonObject? Sampler(JsonObject workflow) =>
        Inputs(workflow).FirstOrDefault(inputs => inputs.ContainsKey("positive") && inputs.ContainsKey("steps"));

    private static JsonObject? Size(JsonObject workflow) => workflow
        .Where(item => Text(item.Value!["class_type"]) is { } type && type.StartsWith("Empty", StringComparison.Ordinal) && type.Contains("Latent"))
        .Select(item => item.Value!["inputs"]!.AsObject())
        .FirstOrDefault();

    /// <summary>Follows the links from the sampler to the node that holds the text.</summary>
    private static JsonObject? Prompt(JsonObject workflow, JsonObject? sampler, string input)
    {
        var link = sampler?[input];
        for (var step = 0; step < 10 && link is JsonArray { Count: > 0 } target; step++)
        {
            if (workflow[target[0]!.ToString()]?["inputs"] is not JsonObject inputs)
            {
                return null;
            }

            if (inputs["text"] is JsonValue)
            {
                return inputs;
            }

            link = inputs[input] ?? inputs["conditioning"] ?? inputs["text"];
        }

        return null;
    }

    private static void Set<T>(JsonObject? inputs, string name, T? value)
    {
        if (value is not null && inputs?[name] is JsonValue)
        {
            inputs[name] = JsonValue.Create(value);
        }
    }

    private static string? Text(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static double? Number(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.Number ? value.GetValue<double>() : null;
}
