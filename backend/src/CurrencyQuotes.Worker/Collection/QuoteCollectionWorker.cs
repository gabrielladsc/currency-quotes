using CurrencyQuotes.Application.Quotes;
using Microsoft.Extensions.Options;

namespace CurrencyQuotes.Worker.Collection;

/// <summary>Runs a collection at startup and then once per interval.</summary>
public sealed class QuoteCollectionWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<QuoteCollectionOptions> options,
    TimeProvider timeProvider,
    ILogger<QuoteCollectionWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.IntervalSeconds), timeProvider);

        do
        {
            await CollectAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CollectAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<CollectQuotesUseCase>().CollectAsync(cancellationToken);
            logger.LogInformation("Quote collection succeeded");
        }
        // One failed cycle must not stop the next ones; only a shutdown ends the loop.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Quote collection failed; the last snapshot is kept");
        }
    }
}
