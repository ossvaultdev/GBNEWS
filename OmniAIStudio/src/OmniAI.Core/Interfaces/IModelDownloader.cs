using OmniAI.Core.DTOs;

namespace OmniAI.Core.Interfaces;

public interface IModelDownloader
{
    Task<ModelDownloadResult> DownloadAsync(
        Uri source,
        string destinationDirectory,
        string fileName,
        string? expectedSha256 = null,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}
