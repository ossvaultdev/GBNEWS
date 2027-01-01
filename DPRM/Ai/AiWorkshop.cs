using System.Text.Json;
using GBNews_PRJ1.Tables;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using OmniAI.Core;
using OmniAI.Core.Catalog;
using OmniAI.Core.Creation;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Settings;
using OmniAI.Engines.Clients;
using OmniAI.Engines.Services;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Ai;

/// <summary>The section "Ai" of appsettings.json.</summary>
public sealed class AiOptions
{
    /// <summary>The models of the users. A relative path starts from the folder of the site.</summary>
    public string Folder { get; set; } = "App_Data/ai";
    public string OllamaAddress { get; set; } = StudioSettings.DefaultOllamaAddress;
}

/// <summary>A server that speaks the OpenAI protocol, chosen by the user. Its key is encrypted.</summary>
public sealed record AiServer(string Address, string ProtectedKey);

/// <summary>The language models that can answer now.</summary>
public sealed record AiEngines(string Ollama, IReadOnlyList<string> OllamaModels, IReadOnlyList<string> ServerModels, string? Problem);

/// <summary>The models of each user: created here, added from a file, or run by Ollama or another server.</summary>
public sealed class AiWorkshop(
    IHttpClientFactory http, IOnnxInferenceEngine onnx, OllamaLauncher launcher, IDataProtectionProvider protection,
    IOptions<AiOptions> options, IWebHostEnvironment environment)
{
    public const string HttpClientName = "DprmAi";
    public const string OwnPrefix = "own:", OllamaPrefix = "ollama:", ServerPrefix = "server:";

    private readonly IDataProtector _protector = protection.CreateProtector("DPRM.Ai.ServerKey");

    public IOnnxInferenceEngine Onnx => onnx;

    private string Folder(string userId)
    {
        if (!PortableFile.IsSimpleName(userId)) throw new ArgumentException("The user is not valid.", nameof(userId));
        return Path.Combine(environment.ContentRootPath, options.Value.Folder, userId);
    }

    public CreationStore Store(string userId) => new(Path.Combine(Folder(userId), "models"));

    /// <summary>A folder for the files on their way, deleted after the work.</summary>
    public string NewTemporaryFolder(string userId) =>
        Directory.CreateDirectory(Path.Combine(Folder(userId), "temporary", Guid.NewGuid().ToString("N"))).FullName;

    // --- The language models ---

    public OllamaClient Ollama() => new(http.CreateClient(HttpClientName), new StudioSettings { OllamaAddress = options.Value.OllamaAddress });

    public bool OllamaIsInstalled => launcher.FindProgram() is not null;

    public Task StartOllamaAsync(CancellationToken token) => launcher.StartAsync(token);

    public AiServer? Server(string userId)
    {
        try
        {
            return JsonSerializer.Deserialize<AiServer>(File.ReadAllText(ServerFile(userId)));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    private string ServerFile(string userId) => Path.Combine(Folder(userId), "server.json");

    /// <param name="key">Empty: the known key stays when the address is the same.</param>
    public void SaveServer(string userId, string? address, string? key)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            File.Delete(ServerFile(userId));
            return;
        }
        var server = StudioSettings.ServerUri(address).AbsoluteUri;
        var known = Server(userId);
        var kept = known?.Address == server ? known.ProtectedKey : string.Empty;
        Directory.CreateDirectory(Folder(userId));
        File.WriteAllText(ServerFile(userId), JsonSerializer.Serialize(
            new AiServer(server, string.IsNullOrWhiteSpace(key) ? kept : _protector.Protect(key.Trim()))));
    }

    public IChatClient? ServerClient(string userId)
    {
        if (Server(userId) is not { } server) return null;
        var key = string.Empty;
        try
        {
            if (server.ProtectedKey.Length > 0) key = _protector.Unprotect(server.ProtectedKey);
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            // The key was written on another computer: it must be entered again.
        }
        return new CompatibleChatClient(http.CreateClient(HttpClientName), new StudioSettings { CompatibleAddress = server.Address, ApiKey = key });
    }

    public async Task<AiEngines> EnginesAsync(string userId, CancellationToken token)
    {
        var ollama = OllamaModelsAsync();
        var server = ServerModelsAsync();
        var (state, models) = await ollama;
        var (others, problem) = await server;
        return new AiEngines(state, models, others, problem);

        async Task<(string, IReadOnlyList<string>)> OllamaModelsAsync()
        {
            try
            {
                var client = Ollama();
                if (!await client.IsRunningAsync(token)) return (OllamaIsInstalled ? "stopped" : "missing", []);
                return ("running", Names(await client.GetModelsAsync(token)));
            }
            catch (Exception exception) when (AiJobs.IsExpected(exception) && !token.IsCancellationRequested)
            {
                return ("stopped", []);
            }
        }

        async Task<(IReadOnlyList<string>, string?)> ServerModelsAsync()
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(token);
            limit.CancelAfter(TimeSpan.FromSeconds(8));
            try
            {
                return ServerClient(userId) is { } client ? (Names(await client.GetModelsAsync(limit.Token)), null) : ([], null);
            }
            catch (Exception exception) when (AiJobs.IsExpected(exception) && !token.IsCancellationRequested)
            {
                return ([], AiJobs.Explain(exception));
            }
        }

        // The models that only calculate vectors write no text.
        static IReadOnlyList<string> Names(IEnumerable<OllamaModelInfo> models) =>
            models.Select(x => x.Name).Where(x => !x.Contains("embed", StringComparison.OrdinalIgnoreCase)).Order(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    // --- Adding models ---

    /// <summary>Downloads models of the catalog, checks them and adds them to Ollama.</summary>
    public async Task<string> InstallAsync(string userId, IReadOnlyList<CatalogModel> chosen, string? libraryName, AiJob job, CancellationToken token)
    {
        var ollama = Ollama();
        if (!await ollama.IsRunningAsync(token)) await StartOllamaAsync(token);
        var count = chosen.Count + (string.IsNullOrWhiteSpace(libraryName) ? 0 : 1);
        var done = 0;
        var names = new List<string>();
        foreach (var model in chosen)
        {
            job.Step = F("Download of {0} ({1} of {2})", model.Name, done + 1, count);
            var folder = NewTemporaryFolder(userId);
            try
            {
                // The file, then the copy that Ollama keeps.
                CheckSpace(folder, model.SizeInBytes * 2);
                var file = await new HttpModelDownloader(http.CreateClient(HttpClientName)).DownloadAsync(
                    model.Source, folder, model.FileName, model.Sha256, Follow(job, done, count), token);
                job.Step = F("{0} is added to Ollama", model.Name);
                await ollama.ImportModelAsync(model.OllamaName, file.FilePath, file.Sha256, token);
                names.Add(model.OllamaName);
            }
            finally
            {
                DeleteFolder(folder);
            }
            done++;
        }
        if (!string.IsNullOrWhiteSpace(libraryName))
        {
            job.Step = F("Download of {0} ({1} of {2})", libraryName.Trim(), done + 1, count);
            await ollama.PullModelAsync(libraryName, Follow(job, done, count), token);
            names.Add(libraryName.Trim());
        }
        return F("Ready to use: {0}", string.Join(", ", names));
    }

    public async Task<string> DownloadAsync(string userId, Uri source, string? sha256, string name, AiJob job, CancellationToken token)
    {
        var folder = NewTemporaryFolder(userId);
        try
        {
            job.Step = T("Download of the file");
            var file = await new HttpModelDownloader(http.CreateClient(HttpClientName)).DownloadAsync(
                source, folder, Path.GetFileName(Uri.UnescapeDataString(source.AbsolutePath)), string.IsNullOrWhiteSpace(sha256) ? null : sha256, Follow(job, 0, 1), token);
            return await AddFileAsync(userId, file.FilePath, name, token);
        }
        finally
        {
            DeleteFolder(folder);
        }
    }

    /// <summary>Adds a .onnx file, a .model file made by OmniAI Studio or DPRM, or a .gguf file for Ollama.</summary>
    public async Task<string> AddFileAsync(string userId, string path, string name, CancellationToken token)
    {
        switch (Path.GetExtension(path).ToLowerInvariant())
        {
            case ".onnx":
                var info = await onnx.DescribeAsync(path, token);
                var description = F("Receives {0}; gives {1}", Show(info.Inputs), Show(info.Outputs));
                Store(userId).SaveOnnx(new CreationCard { Name = name }, path, description);
                return F("Model added: {0}. {1}", name, description);
            case ".model":
                var model = CreatedModel.FromBytes(await File.ReadAllBytesAsync(path, token));
                Store(userId).Save(new CreationCard { Name = name }, new TrainedModel(model, T("Added from a file"), 0, string.Empty), Path.GetFileName(path));
                return F("Model added: {0}. {1}", name, CreationKind.Find(model.Kind).Title);
            case ".gguf":
                var ollama = Ollama();
                if (!await ollama.IsRunningAsync(token)) await StartOllamaAsync(token);
                string hash;
                await using (var stream = File.OpenRead(path))
                {
                    hash = Convert.ToHexStringLower(await System.Security.Cryptography.SHA256.HashDataAsync(stream, token));
                }
                await ollama.ImportModelAsync(name.ToLowerInvariant(), path, hash, token);
                return F("Ready to use: {0}", name.ToLowerInvariant());
            default:
                throw new TableException(T("Choose a .onnx, .gguf or .model file."));
        }

        static string Show(IEnumerable<OnnxValue> values) =>
            string.Join(", ", values.Select(x => $"{x.Name} [{string.Join(" × ", x.Shape.Select(size => size < 0 ? "n" : $"{size}"))}]"));
    }

    private static IProgress<double> Follow(AiJob job, int done, int count) => new Direct(x => job.Progress = (done + x) / count);

    // Progress<T> would send its reports in any order.
    private sealed class Direct(Action<double> report) : IProgress<double>
    {
        public void Report(double value) => report(value);
    }

    private static void CheckSpace(string folder, long needed)
    {
        var free = new DriveInfo(Path.GetFullPath(folder)).AvailableFreeSpace;
        if (free < needed)
        {
            throw new TableException(F("This model needs {0} GB of free disk space and {1} GB are free.", (needed / 1e9).ToString("0.0"), (free / 1e9).ToString("0.0")));
        }
    }

    public static void DeleteFolder(string folder)
    {
        try
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // An antivirus still reads the file: the folder holds only a copy.
        }
    }
}
