using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Engines.Clients;

public sealed class ComfyUiClient(HttpClient httpClient, StudioSettings settings) : IComfyUiClient
{
    private Uri Address(string path) => new(StudioSettings.ServerUri(settings.ComfyAddress), path);

    public async Task<ComfyServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default)
    {
        var stats = await GetAsync("system_stats", cancellationToken);
        return new ComfyServerInfo(
            stats["system"]?["comfyui_version"]?.ToString() ?? "?",
            (stats["devices"] as JsonArray)?.FirstOrDefault()?["name"]?.ToString() ?? "?");
    }

    public async Task<IReadOnlyList<string>> GetCheckpointsAsync(CancellationToken cancellationToken = default)
    {
        var info = await GetAsync("object_info/CheckpointLoaderSimple", cancellationToken);
        var setting = info["CheckpointLoaderSimple"]?["input"]?["required"]?["ckpt_name"] as JsonArray;
        // Older versions send [[names]], the recent ones ["COMBO", {"options": [names]}].
        var names = setting?.FirstOrDefault() as JsonArray ?? setting?.ElementAtOrDefault(1)?["options"] as JsonArray;
        return names?.Select(name => name!.ToString()).ToArray() ?? [];
    }

    public async Task<ComfyPromptResult> QueuePromptAsync(
        ComfyPromptRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            Address("prompt"),
            new { prompt = request.Workflow },
            cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ComfyPromptResponse>(
            cancellationToken);
        if (result is null || string.IsNullOrWhiteSpace(result.PromptId))
        {
            throw new InvalidDataException(UiText.T("ComfyUI did not send the number of the task."));
        }

        return new ComfyPromptResult(result.PromptId);
    }

    public async Task<ComfyOutcome?> GetOutcomeAsync(string promptId, CancellationToken cancellationToken = default)
    {
        var history = await GetAsync("history/" + Uri.EscapeDataString(promptId), cancellationToken);
        if (history[promptId] is not JsonObject task)
        {
            return null;
        }

        if (task["status"]?["status_str"]?.ToString() == "error")
        {
            var reason = (task["status"]?["messages"] as JsonArray)?
                .Select(message => message?[1]?["exception_message"]?.ToString())
                .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text));
            return new ComfyOutcome([], reason?.Trim() ?? UiText.T("The task was stopped or failed in ComfyUI."));
        }

        var images = (task["outputs"] as JsonObject ?? [])
            .SelectMany(output => output.Value?["images"] as JsonArray ?? [])
            .Where(image => image?["filename"] is not null)
            .Select(image => new ComfyImage(
                image!["filename"]!.ToString(),
                image["subfolder"]?.ToString() ?? string.Empty,
                image["type"]?.ToString() ?? "output"))
            // The previews are only useful inside ComfyUI.
            .OrderBy(image => image.Type == "output" ? 0 : 1)
            .ToArray();
        return new ComfyOutcome(images.Any(image => image.Type == "output")
            ? images.Where(image => image.Type == "output").ToArray()
            : images);
    }

    public async Task<byte[]> DownloadImageAsync(ComfyImage image, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            Address($"view?filename={Uri.EscapeDataString(image.FileName)}&subfolder={Uri.EscapeDataString(image.Subfolder)}&type={Uri.EscapeDataString(image.Type)}"),
            cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    public async Task CancelAsync(string promptId, CancellationToken cancellationToken = default)
    {
        // The task may still wait, or already run. The task of another program is not touched.
        using var removed = await httpClient.PostAsJsonAsync(
            Address("queue"), new { delete = new[] { promptId } }, cancellationToken);
        using var stopped = await httpClient.PostAsJsonAsync(
            Address("interrupt"), new { prompt_id = promptId }, cancellationToken);
        await HttpErrors.EnsureSuccessAsync(stopped, cancellationToken);
    }

    private async Task<JsonObject> GetAsync(string path, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(Address(path), cancellationToken);
        await HttpErrors.EnsureSuccessAsync(response, cancellationToken);
        try
        {
            return await response.Content.ReadFromJsonAsync<JsonObject>(cancellationToken) ?? [];
        }
        catch (JsonException)
        {
            throw new InvalidDataException(UiText.T("The answer does not come from ComfyUI. Check the address."));
        }
    }

    private sealed record ComfyPromptResponse(
        [property: JsonPropertyName("prompt_id")] string PromptId);
}
