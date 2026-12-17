using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;

namespace OmniAI.Engines.Services;

public sealed class HttpModelDownloader(HttpClient httpClient) : IModelDownloader
{
    public async Task<ModelDownloadResult> DownloadAsync(
        Uri source,
        string destinationDirectory,
        string fileName,
        string? expectedSha256 = null,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.IsAbsoluteUri || source.Scheme is not ("http" or "https"))
        {
            throw new ArgumentException("L'URL doit utiliser HTTP ou HTTPS.", nameof(source));
        }

        if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
        {
            throw new ArgumentException("Le nom de fichier doit être un nom simple.", nameof(fileName));
        }

        Directory.CreateDirectory(destinationDirectory);
        var destinationPath = Path.Combine(destinationDirectory, fileName);
        var partialPath = destinationPath + ".partial";
        var existingLength = File.Exists(partialPath) ? new FileInfo(partialPath).Length : 0;

        using var request = new HttpRequestMessage(HttpMethod.Get, source);
        if (existingLength > 0)
        {
            request.Headers.Range = new RangeHeaderValue(existingLength, null);
        }

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var append = existingLength > 0 && response.StatusCode == HttpStatusCode.PartialContent;
        if (append && response.Content.Headers.ContentRange?.From != existingLength)
        {
            throw new InvalidDataException("Le serveur a renvoyé une plage de données inattendue.");
        }

        long? totalLength = response.Content.Headers.ContentRange?.Length;
        if (totalLength is null && response.Content.Headers.ContentLength is long contentLength)
        {
            totalLength = (append ? existingLength : 0) + contentLength;
        }

        await using (var input = await response.Content.ReadAsStreamAsync(cancellationToken))
        await using (var output = new FileStream(
            partialPath,
            append ? FileMode.Append : FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true))
        {
            var buffer = new byte[81920];
            long downloaded = append ? existingLength : 0;
            int bytesRead;
            while ((bytesRead = await input.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                downloaded += bytesRead;
                if (totalLength is > 0)
                {
                    progress?.Report((double)downloaded / totalLength.Value);
                }
            }
        }

        var sha256 = await ComputeSha256Async(partialPath, cancellationToken);
        if (expectedSha256 is not null &&
            !string.Equals(sha256, expectedSha256.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(partialPath);
            throw new InvalidDataException("La somme SHA-256 du fichier téléchargé ne correspond pas à la valeur attendue.");
        }

        File.Move(partialPath, destinationPath, overwrite: true);
        progress?.Report(1);
        return new ModelDownloadResult(
            destinationPath,
            new FileInfo(destinationPath).Length,
            sha256);
    }

    private static async Task<string> ComputeSha256Async(
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexStringLower(hash);
    }
}
