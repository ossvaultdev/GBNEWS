using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LMMarketPulse.MarketData;

/// <summary>
/// Serves a price history from the local database and downloads only what is missing.
/// The covered period is stored per instrument and is always contiguous, so holidays are
/// never mistaken for missing data and a short history is never served as a complete one.
/// </summary>
internal static class MarketHistoryLoader
{
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(10);

    // The last days are downloaded again so that a bar saved during trading gets its final values.
    private static readonly TimeSpan RefreshOverlap = TimeSpan.FromDays(5);

    public static Task<IReadOnlyList<MarketBar>> LoadAsync(
        MarketDataRepository repository,
        string provider,
        string symbol,
        string range,
        DateTimeOffset earliestStart,
        Func<DateTimeOffset, DateTimeOffset, CancellationToken, Task<IReadOnlyList<MarketBar>>> download,
        CancellationToken cancellationToken) =>
        // Database work stays off the UI thread.
        Task.Run(
            () => LoadCoreAsync(repository, provider, symbol, range, earliestStart, download, cancellationToken),
            cancellationToken);

    private static async Task<IReadOnlyList<MarketBar>> LoadCoreAsync(
        MarketDataRepository repository,
        string provider,
        string symbol,
        string range,
        DateTimeOffset earliestStart,
        Func<DateTimeOffset, DateTimeOffset, CancellationToken, Task<IReadOnlyList<MarketBar>>> download,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var start = StartOfDay(range switch
        {
            "1mo" => now.AddMonths(-1),
            "3mo" => now.AddMonths(-3),
            "6mo" => now.AddMonths(-6),
            "1y" => now.AddYears(-1),
            "all" => earliestStart,
            _ => throw new InvalidOperationException("La période d’historique sélectionnée n’est pas prise en charge.")
        });

        var coverage = repository.GetCoverage(provider, symbol);
        DateTimeOffset? downloadStart = null;
        if (coverage is null || start < coverage.Value.Start)
        {
            downloadStart = start;
        }
        else if (now - coverage.Value.End > RefreshInterval)
        {
            downloadStart = StartOfDay(coverage.Value.End - RefreshOverlap);
        }

        if (downloadStart.HasValue)
        {
            try
            {
                var downloaded = await download(downloadStart.Value, now, cancellationToken);
                if (downloaded.Count == 0)
                {
                    throw new InvalidOperationException("Aucune donnée historique n’a été trouvée pour ce symbole.");
                }

                var coverageStart = coverage is { } known && known.Start < downloadStart.Value
                    ? known.Start
                    : downloadStart.Value;
                repository.ReplaceBars(provider, symbol, downloadStart.Value, coverageStart, now, downloaded);
            }
            catch (Exception exception) when (
                IsProviderFailure(exception, cancellationToken)
                && repository.GetBars(provider, symbol, start, now).Count >= 2)
            {
                // The provider is unavailable: use the local history. The UI shows its latest date.
            }
        }

        var bars = repository.GetBars(provider, symbol, start, now);
        if (bars.Count < 2)
        {
            throw new InvalidOperationException("Il faut au moins deux cours quotidiens pour effectuer une prévision.");
        }

        return bars;
    }

    internal static bool IsProviderFailure(Exception exception, CancellationToken cancellationToken) =>
        exception is HttpRequestException or JsonException or InvalidOperationException or KeyNotFoundException
        || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    private static DateTimeOffset StartOfDay(DateTimeOffset value) =>
        new(value.UtcDateTime.Date, TimeSpan.Zero);
}
