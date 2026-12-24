using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using OmniAI.Engines.Services;

namespace OmniAI.Data.Tests;

public sealed class HttpModelDownloaderTests : IDisposable
{
    private static readonly Uri Source = new("https://example.test/model.gguf");
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"omniai-tests-{Guid.NewGuid():N}");
    private readonly byte[] _content = RandomNumberGenerator.GetBytes(500_000);

    [Fact]
    public async Task Download_ResumesAnInterruptedDownload()
    {
        var server = new FileServer(_content) { FailAfter = 200_000 };
        var downloader = new HttpModelDownloader(new HttpClient(server));
        await Assert.ThrowsAnyAsync<Exception>(() => downloader.DownloadAsync(Source, _folder, "model.gguf"));
        server.FailAfter = null;

        var result = await downloader.DownloadAsync(Source, _folder, "model.gguf", Hash(_content));

        Assert.True(server.LastOffset > 0);
        Assert.Equal(_content, await File.ReadAllBytesAsync(result.FilePath));
        Assert.Equal(Hash(_content), result.Sha256);
        Assert.Single(Directory.GetFiles(_folder));
    }

    [Fact]
    public async Task Download_DoesNotMixTwoSourcesWithTheSameFileName()
    {
        var first = new FileServer(_content) { FailAfter = 200_000 };
        await Assert.ThrowsAnyAsync<Exception>(
            () => new HttpModelDownloader(new HttpClient(first)).DownloadAsync(Source, _folder, "model.gguf"));
        var other = RandomNumberGenerator.GetBytes(600_000);

        var result = await new HttpModelDownloader(new HttpClient(new FileServer(other)))
            .DownloadAsync(new Uri("https://example.test/other.gguf"), _folder, "model.gguf");

        Assert.Equal(other, await File.ReadAllBytesAsync(result.FilePath));
    }

    [Fact]
    public async Task Download_RestartsWhenTheFileChangedOnTheServer()
    {
        var server = new FileServer(_content) { FailAfter = 200_000 };
        var downloader = new HttpModelDownloader(new HttpClient(server));
        await Assert.ThrowsAnyAsync<Exception>(() => downloader.DownloadAsync(Source, _folder, "model.gguf"));
        server.FailAfter = null;
        server.Replace(RandomNumberGenerator.GetBytes(500_000));

        var result = await downloader.DownloadAsync(Source, _folder, "model.gguf");

        Assert.Equal(server.Content, await File.ReadAllBytesAsync(result.FilePath));
    }

    [Fact]
    public async Task Download_FinishesWhenThePartialFileIsAlreadyComplete()
    {
        var server = new FileServer(_content) { FailAfter = _content.Length };
        var downloader = new HttpModelDownloader(new HttpClient(server));
        await Assert.ThrowsAnyAsync<Exception>(() => downloader.DownloadAsync(Source, _folder, "model.gguf"));
        server.FailAfter = null;

        var result = await downloader.DownloadAsync(Source, _folder, "model.gguf");

        Assert.Equal(_content, await File.ReadAllBytesAsync(result.FilePath));
    }

    [Fact]
    public async Task Download_RejectsAWrongHashAndKeepsTheExistingModel()
    {
        Directory.CreateDirectory(_folder);
        var existing = Path.Combine(_folder, "model.gguf");
        await File.WriteAllTextAsync(existing, "existing");

        await Assert.ThrowsAsync<InvalidDataException>(() => new HttpModelDownloader(new HttpClient(new FileServer(_content)))
            .DownloadAsync(Source, _folder, "model.gguf", new string('0', 64)));

        Assert.Equal("existing", await File.ReadAllTextAsync(existing));
        Assert.Single(Directory.GetFiles(_folder));
    }

    [Theory]
    [InlineData("..", null)]
    [InlineData("a:b.gguf", null)]
    [InlineData("model.gguf", "not-a-hash")]
    public async Task Download_RejectsInvalidInputBeforeConnecting(string fileName, string? hash)
    {
        var server = new FileServer(_content);

        await Assert.ThrowsAsync<ArgumentException>(
            () => new HttpModelDownloader(new HttpClient(server)).DownloadAsync(Source, _folder, fileName, hash));

        Assert.Equal(0, server.Requests);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private static string Hash(byte[] content) => Convert.ToHexStringLower(SHA256.HashData(content));

    /// <summary>Minimal file server supporting Range, If-Range and interrupted transfers.</summary>
    private sealed class FileServer(byte[] content) : HttpMessageHandler
    {
        public byte[] Content { get; private set; } = content;

        public int? FailAfter { get; set; }

        public long LastOffset { get; private set; }

        public int Requests { get; private set; }

        public void Replace(byte[] value) => Content = value;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            var tag = new EntityTagHeaderValue($"\"{Hash(Content)}\"");
            var from = request.Headers.Range?.Ranges.Single().From ?? 0;
            if (request.Headers.IfRange is { } condition && !Equals(condition.EntityTag, tag))
            {
                from = 0;
            }

            LastOffset = from;
            HttpResponseMessage response;
            if (from >= Content.Length)
            {
                response = new HttpResponseMessage(HttpStatusCode.RequestedRangeNotSatisfiable)
                {
                    Content = new ByteArrayContent([])
                };
                response.Content.Headers.ContentRange = new ContentRangeHeaderValue(Content.Length);
                return Task.FromResult(response);
            }

            var body = new MemoryStream(Content, (int)from, Content.Length - (int)from);
            response = new HttpResponseMessage(from > 0 ? HttpStatusCode.PartialContent : HttpStatusCode.OK)
            {
                Content = new StreamContent(FailAfter is { } limit ? new BrokenStream(body, limit) : body)
            };
            response.Headers.ETag = tag;
            if (from > 0)
            {
                response.Content.Headers.ContentRange = new ContentRangeHeaderValue(from, Content.Length - 1, Content.Length);
            }
            return Task.FromResult(response);
        }
    }

    private sealed class BrokenStream(Stream inner, int limit) : Stream
    {
        private int _remaining = limit;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_remaining == 0)
            {
                throw new IOException("Connection lost.");
            }
            var read = inner.Read(buffer, offset, Math.Min(count, _remaining));
            _remaining -= read;
            return read;
        }

        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
