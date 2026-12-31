using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;

namespace OmniAI.Engines.Services;

public sealed class HttpModelDownloader(HttpClient httpClient) : IModelDownloader
{
    private const int BufferSize = 128 * 1024;

    // HttpClient.Timeout does not cover the body, so a stalled server would block the download forever.
    private static readonly TimeSpan StallTimeout = TimeSpan.FromSeconds(60);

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
            throw new ArgumentException(UiText.T("The address must use HTTP or HTTPS."), nameof(source));
        }

        if (string.IsNullOrWhiteSpace(fileName)
            || Path.GetFileName(fileName) != fileName
            || fileName is "." or ".."
            || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException(UiText.T("The file name must be a simple name."), nameof(fileName));
        }

        expectedSha256 = expectedSha256?.Trim();
        if (expectedSha256 is not null
            && (expectedSha256.Length != 64 || !expectedSha256.All(char.IsAsciiHexDigit)))
        {
            throw new ArgumentException(
                UiText.T("The expected SHA-256 must have 64 hexadecimal characters."),
                nameof(expectedSha256));
        }

        Directory.CreateDirectory(destinationDirectory);
        var destinationPath = Path.Combine(destinationDirectory, fileName);
        var partial = new PartialDownload(destinationPath + ".partial", source);

        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var response = await SendAsync(source, partial, cancellationToken);
        try
        {
            if (response.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable
                && response.Content.Headers.ContentRange?.Length != partial.Length)
            {
                // The saved part does not match the file on the server.
                response.Dispose();
                partial.Delete();
                response = await SendAsync(source, partial, cancellationToken);
            }

            if (response.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable && partial.Length > 0)
            {
                // Everything had already been received.
                await AppendFileAsync(hash, partial.Path, cancellationToken);
            }
            else
            {
                response.EnsureSuccessStatusCode();
                await ReceiveAsync(response, partial, hash, progress, cancellationToken);
            }
        }
        finally
        {
            response.Dispose();
        }

        var sha256 = Convert.ToHexStringLower(hash.GetHashAndReset());
        if (expectedSha256 is not null
            && !string.Equals(sha256, expectedSha256, StringComparison.OrdinalIgnoreCase))
        {
            partial.Delete();
            throw new InvalidDataException(UiText.T("The SHA-256 of the received file is not the expected one: the file was deleted."));
        }

        File.Move(partial.Path, destinationPath, overwrite: true);
        partial.Delete();
        progress?.Report(1);
        return new ModelDownloadResult(
            destinationPath,
            new FileInfo(destinationPath).Length,
            sha256);
    }

    private async Task<HttpResponseMessage> SendAsync(
        Uri source,
        PartialDownload partial,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, source);
        if (partial.Length > 0)
        {
            request.Headers.Range = new RangeHeaderValue(partial.Length, null);
            if (EntityTagHeaderValue.TryParse(partial.EntityTag, out var tag) && !tag.IsWeak)
            {
                // The server sends the whole file again if it has changed.
                request.Headers.IfRange = new RangeConditionHeaderValue(tag);
            }
        }

        return await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
    }

    private static async Task ReceiveAsync(
        HttpResponseMessage response,
        PartialDownload partial,
        IncrementalHash hash,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        var append = partial.Length > 0 && response.StatusCode == HttpStatusCode.PartialContent;
        if (append && response.Content.Headers.ContentRange?.From != partial.Length)
        {
            throw new InvalidDataException(UiText.T("The server sent another part of the file than the one requested."));
        }

        var downloaded = append ? partial.Length : 0;
        var totalLength = response.Content.Headers.ContentRange?.Length
            ?? downloaded + response.Content.Headers.ContentLength;

        if (append)
        {
            await AppendFileAsync(hash, partial.Path, cancellationToken);
        }
        else
        {
            await partial.StartAsync(response.Headers.ETag?.ToString(), cancellationToken);
        }

        await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var output = new FileStream(
            partial.Path,
            append ? FileMode.Append : FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 0,
            useAsync: true);
        using var stall = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var buffer = new byte[BufferSize];
        var reported = 0d;
        while (true)
        {
            int bytesRead;
            stall.CancelAfter(StallTimeout);
            try
            {
                bytesRead = await input.ReadAsync(buffer, stall.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new IOException(UiText.T("The server sends no more data. Start the download again to resume it."));
            }

            if (bytesRead == 0)
            {
                break;
            }

            // The hash is computed on the way: a model of several GB is not read a second time.
            hash.AppendData(buffer, 0, bytesRead);
            await output.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
            downloaded += bytesRead;
            if (totalLength is > 0 && (double)downloaded / totalLength.Value is var ratio && ratio - reported >= 0.002)
            {
                reported = ratio;
                progress?.Report(ratio);
            }
        }

        if (totalLength is not null && downloaded != totalLength)
        {
            throw new IOException(UiText.T("The download is incomplete. Start it again to resume it."));
        }
    }

    private static async Task AppendFileAsync(
        IncrementalHash hash,
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 0, useAsync: true);
        var buffer = new byte[BufferSize];
        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            hash.AppendData(buffer, 0, bytesRead);
        }
    }

    /// <summary>
    /// The received part of a file, with a small companion file telling where it comes from.
    /// A part received from another address is never resumed.
    /// </summary>
    private sealed class PartialDownload
    {
        private readonly string _originPath;
        private readonly string _sourceId;

        public PartialDownload(string path, Uri source)
        {
            Path = path;
            _originPath = path + ".origin";
            // Hashed because a download address can contain an access token.
            _sourceId = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(source.AbsoluteUri)));
            if (File.Exists(path)
                && File.Exists(_originPath)
                && File.ReadAllLines(_originPath) is [var savedSource, .. var rest]
                && savedSource == _sourceId)
            {
                Length = new FileInfo(path).Length;
                EntityTag = rest.FirstOrDefault();
            }
        }

        public string Path { get; }

        public long Length { get; private set; }

        public string? EntityTag { get; private set; }

        public Task StartAsync(string? entityTag, CancellationToken cancellationToken)
        {
            // The old part goes first: it must never be associated with the new origin.
            File.Delete(Path);
            return File.WriteAllLinesAsync(_originPath, [_sourceId, entityTag ?? string.Empty], cancellationToken);
        }

        public void Delete()
        {
            File.Delete(Path);
            File.Delete(_originPath);
            Length = 0;
            EntityTag = null;
        }
    }
}
