using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.Currencies;
using Microsoft.Extensions.Options;

namespace CurrencyQuotes.Worker.History;

/// <summary>Backfills every currency once per start, one request at a time, beside the collection loop.</summary>
public sealed class HistoryBackfillWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<HistoryBackfillOptions> options,
    TimeProvider timeProvider,
    ILogger<HistoryBackfillWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        IReadOnlyList<string> pendingCodes = SupportedCurrencies.All.Select(currency => currency.Code).ToList();

        for (var attempt = 1; attempt <= options.Value.MaxAttempts && pendingCodes.Count > 0; attempt++)
        {
            if (attempt > 1)
            {
                await DelayAsync(options.Value.RetryDelaySeconds, stoppingToken);
            }

            pendingCodes = await BackfillAsync(pendingCodes, stoppingToken);
        }

        if (pendingCodes.Count > 0)
        {
            logger.LogError("History backfill gave up on {CurrencyCodes}", string.Join(", ", pendingCodes));
        }
    }

    /// <returns>The currencies that failed.</returns>
    private async Task<IReadOnlyList<string>> BackfillAsync(
        IReadOnlyList<string> currencyCodes, CancellationToken cancellationToken)
    {
        var failedCodes = new List<string>();

        foreach (var currencyCode in currencyCodes)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<BackfillHistoryUseCase>()
                    .BackfillAsync(currencyCode, cancellationToken);
                logger.LogInformation("History backfill of {CurrencyCode} succeeded", currencyCode);
            }
            // One currency failing must not stop the others.
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "History backfill of {CurrencyCode} failed", currencyCode);
                failedCodes.Add(currencyCode);
            }

            await DelayAsync(options.Value.PauseSeconds, cancellationToken);
        }

        return failedCodes;
    }

    private Task DelayAsync(int seconds, CancellationToken cancellationToken) =>
        Task.Delay(TimeSpan.FromSeconds(seconds), timeProvider, cancellationToken);
}
