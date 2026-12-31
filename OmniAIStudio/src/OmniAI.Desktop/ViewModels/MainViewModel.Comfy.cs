using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmniAI.Core.DTOs;
using OmniAI.Core.Images;
using OmniAI.Core.Localization;

namespace OmniAI.Desktop.ViewModels;

public partial class MainViewModel
{
    public ObservableCollection<string> ComfyCheckpoints { get; } = [];

    /// <summary>The files of the pictures of the last generation.</summary>
    public ObservableCollection<string> ComfyImages { get; } = [];

    public ObservableCollection<string> ComfySamplers { get; } =
        ["euler", "euler_ancestral", "heun", "dpmpp_2m", "dpmpp_2m_sde", "dpmpp_sde", "dpmpp_3m_sde", "ddim", "uni_pc", "lcm"];

    public ObservableCollection<string> ComfySchedulers { get; } =
        ["normal", "karras", "exponential", "sgm_uniform", "simple", "ddim_uniform", "beta"];

    /// <summary>The time between two questions to ComfyUI. The tests make it shorter.</summary>
    public TimeSpan ComfyPollInterval { get; set; } = TimeSpan.FromSeconds(1);

    [ObservableProperty]
    private string comfyServerDetails = string.Empty;

    [ObservableProperty]
    private string comfyWorkflowPath = string.Empty;

    [ObservableProperty]
    private string? comfyCheckpoint;

    [ObservableProperty]
    private string comfyPrompt = string.Empty;

    [ObservableProperty]
    private string comfyNegativePrompt = string.Empty;

    [ObservableProperty]
    private bool comfyRandomSeed = true;

    [ObservableProperty]
    private decimal comfySeed;

    [ObservableProperty]
    private decimal comfySteps = 20;

    [ObservableProperty]
    private decimal comfyGuidance = 7;

    [ObservableProperty]
    private string? comfySampler = "euler";

    [ObservableProperty]
    private string? comfyScheduler = "normal";

    [ObservableProperty]
    private decimal comfyDenoise = 1;

    [ObservableProperty]
    private decimal comfyWidth = 512;

    [ObservableProperty]
    private decimal comfyHeight = 512;

    [ObservableProperty]
    private decimal comfyCount = 1;

    [RelayCommand]
    private Task CheckComfyAsync() => RunAsync(UiText.F("ComfyUI does not answer at {0}", Settings.ComfyAddress), async () =>
    {
        ComfyServerDetails = string.Empty;
        var server = await _comfyUiClient.GetServerInfoAsync();
        ComfyServerDetails = UiText.F("ComfyUI {0} is running on {1}", server.Version, server.Device);
        await LoadCheckpointsAsync();
        StatusMessage = UiText.F("{0} image model(s) available in ComfyUI.", ComfyCheckpoints.Count);
        SaveSettings();
    });

    private async Task LoadCheckpointsAsync()
    {
        var names = await _comfyUiClient.GetCheckpointsAsync();
        var chosen = ComfyCheckpoint;
        Replace(ComfyCheckpoints, names);
        ComfyCheckpoint = names.Contains(chosen) ? chosen : names.FirstOrDefault();
    }

    /// <summary>Shows the settings of the chosen workflow, so that they can be changed before the generation.</summary>
    [RelayCommand]
    private Task LoadWorkflowAsync() => string.IsNullOrWhiteSpace(ComfyWorkflowPath)
        ? ShowErrorAsync(UiText.T("Choose a ComfyUI workflow file."))
        : RunAsync(UiText.T("The workflow cannot be read"), async () =>
        {
            var settings = ComfyWorkflow.Read(ComfyWorkflow.Parse(await File.ReadAllTextAsync(CleanPath(ComfyWorkflowPath))));
            if (settings.Checkpoint is { Length: > 0 } checkpoint)
            {
                AddChoice(ComfyCheckpoints, checkpoint);
                ComfyCheckpoint = checkpoint;
            }

            if (settings.Sampler is { } sampler)
            {
                AddChoice(ComfySamplers, sampler);
                ComfySampler = sampler;
            }

            if (settings.Scheduler is { } scheduler)
            {
                AddChoice(ComfySchedulers, scheduler);
                ComfyScheduler = scheduler;
            }

            ComfyPrompt = settings.Prompt ?? string.Empty;
            ComfyNegativePrompt = settings.NegativePrompt ?? string.Empty;
            ComfySeed = settings.Seed ?? ComfySeed;
            ComfySteps = settings.Steps ?? ComfySteps;
            ComfyGuidance = (decimal?)settings.Guidance ?? ComfyGuidance;
            ComfyDenoise = (decimal?)settings.Denoise ?? ComfyDenoise;
            ComfyWidth = settings.Width ?? ComfyWidth;
            ComfyHeight = settings.Height ?? ComfyHeight;
            ComfyCount = settings.Count ?? ComfyCount;
            StatusMessage = UiText.T("The settings of the workflow are shown below: change what you want.");
        });

    private static void AddChoice(ObservableCollection<string> choices, string value)
    {
        if (!choices.Contains(value))
        {
            choices.Add(value);
        }
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private Task QueueComfyWorkflowAsync(CancellationToken cancellationToken)
    {
        if (SelectedProject is not { } project)
        {
            return ShowErrorAsync(UiText.T("Open a project first: the pictures are saved in it."));
        }

        var isDefault = string.IsNullOrWhiteSpace(ComfyWorkflowPath);
        if (isDefault && string.IsNullOrWhiteSpace(ComfyPrompt))
        {
            return ShowErrorAsync(UiText.T("Describe the picture that you want."));
        }

        return RunAsync(UiText.F("ComfyUI ({0}) could not make the picture", Settings.ComfyAddress), async () =>
        {
            var workflow = isDefault
                ? ComfyWorkflow.CreateDefault()
                : ComfyWorkflow.Parse(await File.ReadAllTextAsync(CleanPath(ComfyWorkflowPath), cancellationToken));
            if (isDefault && string.IsNullOrWhiteSpace(ComfyCheckpoint))
            {
                await LoadCheckpointsAsync();
                if (string.IsNullOrWhiteSpace(ComfyCheckpoint))
                {
                    throw new InvalidOperationException(
                        UiText.T("no image model is installed. Put one in the models/checkpoints folder of ComfyUI."));
                }
            }

            if (ComfyRandomSeed)
            {
                // The number stays visible: the same picture can be made again.
                ComfySeed = Random.Shared.NextInt64(1, 1L << 48);
            }

            ComfyWorkflow.Apply(workflow, ReadComfySettings(isDefault));
            ComfyImages.Clear();
            StatusMessage = UiText.T("Workflow sent to ComfyUI…");
            using var document = JsonDocument.Parse(workflow.ToJsonString());
            var task = await _comfyUiClient.QueuePromptAsync(
                new ComfyPromptRequest(document.RootElement.Clone()), cancellationToken);
            var outcome = await WaitForPicturesAsync(task.PromptId, cancellationToken);
            if (outcome.Error is not null)
            {
                throw new InvalidOperationException(outcome.Error);
            }

            var folder = Path.Combine(project.DataLake.OutputsPath, "images");
            Directory.CreateDirectory(folder);
            foreach (var image in outcome.Images)
            {
                var content = await _comfyUiClient.DownloadImageAsync(image, cancellationToken);
                // The name comes from the server: only its last part is kept.
                var name = Path.GetFileName(image.FileName.Replace('\\', '/'));
                var path = Path.Combine(folder, $"{DateTime.Now:yyyyMMdd-HHmmss}-{name}");
                await File.WriteAllBytesAsync(path, content, cancellationToken);
                ComfyImages.Add(path);
            }

            StatusMessage = ComfyImages.Count == 0
                ? UiText.T("The workflow is finished, without any picture.")
                : UiText.F("{0} picture(s) saved in {1}", ComfyImages.Count, folder);
        }, cancellationToken);
    }

    private ComfySettings ReadComfySettings(bool isDefault) => new()
    {
        Checkpoint = ComfyCheckpoint,
        Prompt = ComfyPrompt,
        NegativePrompt = ComfyNegativePrompt,
        Seed = (long)ComfySeed,
        Steps = Whole(ComfySteps),
        Guidance = (double)ComfyGuidance,
        Sampler = ComfySampler,
        Scheduler = ComfyScheduler,
        Denoise = isDefault ? 1 : (double)ComfyDenoise,
        // The image models work with blocks of eight points.
        Width = Whole(ComfyWidth) / 8 * 8,
        Height = Whole(ComfyHeight) / 8 * 8,
        Count = Whole(ComfyCount)
    };

    private async Task<ComfyOutcome> WaitForPicturesAsync(string promptId, CancellationToken cancellationToken)
    {
        StatusMessage = UiText.T("ComfyUI is drawing…");
        try
        {
            while (true)
            {
                if (await _comfyUiClient.GetOutcomeAsync(promptId, cancellationToken) is { } outcome)
                {
                    return outcome;
                }

                await Task.Delay(ComfyPollInterval, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            await _comfyUiClient.CancelAsync(promptId, CancellationToken.None);
            throw;
        }
    }
}
