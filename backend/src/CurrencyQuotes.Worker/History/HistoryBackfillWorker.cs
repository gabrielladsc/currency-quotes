using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.Currencies;

namespace CurrencyQuotes.Worker.History;

/// <summary>Backfills every currency once per start, one request at a time, beside the collection loop.</summary>
public sealed class HistoryBackfillWorker(IServiceScopeFactory scopeFactory, ILogger<HistoryBackfillWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        foreach (var currency in SupportedCurrencies.All)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<BackfillHistoryUseCase>()
                    .BackfillAsync(currency.Code, stoppingToken);
                logger.LogInformation("History backfill of {CurrencyCode} succeeded", currency.Code);
            }
            // One currency failing must not stop the others.
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "History backfill of {CurrencyCode} failed", currency.Code);
            }
        }
    }
}
