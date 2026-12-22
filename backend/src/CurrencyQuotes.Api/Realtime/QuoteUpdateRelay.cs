using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.AspNetCore.SignalR;

namespace CurrencyQuotes.Api.Realtime;

/// <summary>Forwards published snapshots to the clients connected to this instance only.</summary>
public sealed class QuoteUpdateRelay(
    IQuoteUpdateSubscriber subscriber,
    IHubContext<QuotesHub, IQuotesClient> hub,
    TimeProvider timeProvider,
    ILogger<QuoteUpdateRelay> logger) : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await subscriber.SubscribeAsync(SendAsync, stoppingToken);
                return;
            }
            // Redis may still be unavailable when the instance starts.
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Subscribing to quote updates failed; retrying");
                await Task.Delay(RetryDelay, timeProvider, stoppingToken);
            }
        }
    }

    private Task SendAsync(QuoteSnapshot snapshot) =>
        hub.Clients.All.QuotesUpdated(QuoteSnapshotResponse.From(snapshot, timeProvider.GetUtcNow()));
}
