using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using OmniAI.Core;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Localization;

namespace OmniAI.Data.Services;

/// <summary>Copies files into a collection of the project, without duplicates, and prepares them for an AI.</summary>
internal sealed class DatasetImporter(string datasetsPath, DatasetImportOptions options)
{
    private const string DetailsFile = "dataset.json";
    private const string ChunksFile = "chunks.jsonl";
    private const long LargestText = 200_000_000;

    private static readonly HashSet<string> TextExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".md", ".csv", ".tsv", ".json", ".jsonl", ".xml", ".html", ".htm", ".log", ".srt", ".vtt", ".yaml", ".yml"
    };

    private static readonly JsonSerializerOptions Readable = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly JsonSerializerOptions OneLine = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private sealed record Source(FileInfo File, string Hash);

    public async Task<DatasetImportResult> RunAsync(IProgress<double>? progress, CancellationToken cancellationToken)
    {
        if (options.ValidationPercent < 0 || options.TestPercent < 0 || options.ValidationPercent + options.TestPercent > 90)
        {
            throw new InvalidDataException(UiText.T("Validation and test can take 90% of the files at most."));
        }

        if (options.ChunkText && (options.ChunkSize < 50 || options.ChunkOverlap < 0 || options.ChunkOverlap > options.ChunkSize / 2))
        {
            throw new InvalidDataException(UiText.T("A chunk needs at least 50 characters, and the overlap at most half of it."));
        }

        var collection = Path.Combine(datasetsPath, FolderName(options.Collection));
        var files = FindFiles();
        if (files.Count == 0)
        {
            throw new FileNotFoundException(UiText.T("No file matches these settings."));
        }

        var (sources, duplicates) = await ReadSourcesAsync(files, collection, progress, cancellationToken);
        Directory.CreateDirectory(collection);

        // The order of the checksums is arbitrary but always the same: the split can be reproduced.
        var tests = Share(sources.Count, options.TestPercent);
        var validations = Share(sources.Count, options.ValidationPercent);
        var splitByHash = sources
            .OrderBy(source => source.Hash, StringComparer.Ordinal)
            .Select((source, index) => (source.Hash, Split: index < tests ? "test" : index < tests + validations ? "validation" : "train"))
            .GroupBy(item => item.Hash)
            .ToDictionary(group => group.Key, group => group.First().Split);
        var hasSplit = options.TestPercent + options.ValidationPercent > 0;

        var chunks = 0;
        for (var index = 0; index < sources.Count; index++)
        {
            var source = sources[index];
            var split = hasSplit ? splitByHash[source.Hash] : string.Empty;
            var folder = Path.Combine(collection, split);
            Directory.CreateDirectory(folder);
            var copy = await CopyAsync(source.File, folder, cancellationToken);
            if (options.ChunkText && TextExtensions.Contains(source.File.Extension) && source.File.Length <= LargestText)
            {
                chunks += await WriteChunksAsync(copy, collection, split, cancellationToken);
            }

            progress?.Report(0.5 + 0.5 * (index + 1) / sources.Count);
        }

        await WriteDetailsAsync(collection, sources.Count, duplicates, chunks, cancellationToken);
        return new DatasetImportResult(collection, sources.Count, duplicates, chunks);
    }

    private static int Share(int count, int percent) => (int)Math.Round(count * percent / 100d);

    private List<FileInfo> FindFiles()
    {
        var path = Path.GetFullPath(options.SourcePath.Trim());
        if (File.Exists(path))
        {
            return [new FileInfo(path)];
        }

        if (!Directory.Exists(path))
        {
            throw new FileNotFoundException(UiText.T("The file or the folder to import does not exist."), path);
        }

        var extensions = options.Extensions
            .Split([';', ',', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(extension => "." + extension.TrimStart('*').TrimStart('.'))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        // The list is complete before the first copy: a folder that holds the project itself is not copied forever.
        return new DirectoryInfo(path)
            .EnumerateFiles("*", new EnumerationOptions
            {
                RecurseSubdirectories = options.IncludeSubfolders,
                IgnoreInaccessible = true
            })
            .Where(file => extensions.Count == 0 || extensions.Contains(file.Extension))
            .OrderBy(file => file.FullName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private async Task<(List<Source> Sources, int Duplicates)> ReadSourcesAsync(
        List<FileInfo> files, string collection, IProgress<double>? progress, CancellationToken cancellationToken)
    {
        var known = new HashSet<string>();
        if (options.SkipDuplicates && Directory.Exists(collection))
        {
            // Two files of different sizes cannot be the same.
            var sizes = files.Select(file => file.Length).ToHashSet();
            foreach (var existing in new DirectoryInfo(collection).EnumerateFiles("*", SearchOption.AllDirectories))
            {
                if (sizes.Contains(existing.Length))
                {
                    known.Add(await HashAsync(existing, cancellationToken));
                }
            }
        }

        var sources = new List<Source>();
        var duplicates = 0;
        for (var index = 0; index < files.Count; index++)
        {
            var hash = await HashAsync(files[index], cancellationToken);
            if (options.SkipDuplicates && !known.Add(hash))
            {
                duplicates++;
            }
            else
            {
                sources.Add(new Source(files[index], hash));
            }

            progress?.Report(0.5 * (index + 1) / files.Count);
        }

        return (sources, duplicates);
    }

    private static async Task<string> HashAsync(FileInfo file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenRead();
        return Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, cancellationToken));
    }

    private static async Task<FileInfo> CopyAsync(FileInfo source, string folder, CancellationToken cancellationToken)
    {
        var name = Path.GetFileNameWithoutExtension(source.Name);
        var destination = Path.Combine(folder, source.Name);
        for (var number = 2; File.Exists(destination) || IsReserved(destination); number++)
        {
            destination = Path.Combine(folder, $"{name} ({number}){source.Extension}");
        }

        try
        {
            await using var input = source.OpenRead();
            await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await input.CopyToAsync(output, cancellationToken);
        }
        catch
        {
            // An incomplete copy would look like a valid file.
            File.Delete(destination);
            throw;
        }

        return new FileInfo(destination);
    }

    private static bool IsReserved(string path) =>
        Path.GetFileName(path).ToLowerInvariant() is DetailsFile or ChunksFile;

    private async Task<int> WriteChunksAsync(
        FileInfo file, string collection, string split, CancellationToken cancellationToken)
    {
        var text = await File.ReadAllTextAsync(file.FullName, cancellationToken);
        var lines = TextChunker.Split(text, options.ChunkSize, options.ChunkOverlap)
            .Select((chunk, index) => JsonSerializer.Serialize(new { source = file.Name, split, index, text = chunk }, OneLine))
            .ToList();
        await File.AppendAllLinesAsync(Path.Combine(collection, ChunksFile), lines, new UTF8Encoding(false), cancellationToken);
        return lines.Count;
    }

    /// <summary>Keeps the description and the history of the collection beside its files.</summary>
    private async Task WriteDetailsAsync(
        string collection, int imported, int duplicates, int chunks, CancellationToken cancellationToken)
    {
        var path = Path.Combine(collection, DetailsFile);
        JsonObject details;
        try
        {
            details = JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken)) as JsonObject ?? [];
        }
        catch (Exception exception) when (exception is FileNotFoundException or JsonException)
        {
            details = [];
        }

        if (!string.IsNullOrWhiteSpace(options.Description))
        {
            details["description"] = options.Description.Trim();
        }

        if (details["imports"] is not JsonArray imports)
        {
            details["imports"] = imports = [];
        }

        imports.Add(new JsonObject
        {
            ["date"] = DateTimeOffset.Now.ToString("O"),
            ["source"] = Path.GetFileName(options.SourcePath.Trim().TrimEnd('/', '\\')),
            ["files"] = imported,
            ["duplicates"] = duplicates,
            ["chunks"] = chunks,
            ["chunkSize"] = options.ChunkText ? options.ChunkSize : null,
            ["chunkOverlap"] = options.ChunkText ? options.ChunkOverlap : null,
            ["validationPercent"] = options.ValidationPercent,
            ["testPercent"] = options.TestPercent
        });
        await File.WriteAllTextAsync(path, details.ToJsonString(Readable), cancellationToken);
    }

    private static string FolderName(string name)
    {
        var invalid = PortableFile.InvalidNameChars;
        var clean = new string(name.Trim().Select(character => invalid.Contains(character) ? '-' : character).ToArray());
        return clean.Trim('.', ' ');
    }
}
