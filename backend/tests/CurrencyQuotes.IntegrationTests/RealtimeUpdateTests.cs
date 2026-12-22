using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CurrencyQuotes.IntegrationTests;

public sealed class RealtimeUpdateTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    [Fact]
    public async Task Publish_ReachesTheClientsOfEveryInstanceExactlyOnce()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        using var firstInstance = CreateInstance();
        using var secondInstance = CreateInstance();
        var first = await HubConnections.ConnectAsync(firstInstance, timeout.Token);
        var second = await HubConnections.ConnectAsync(secondInstance, timeout.Token);
        await WaitForSubscribersAsync(firstInstance, 2, timeout.Token);
        var quote = new Quote("USD", 5.665m, 5.667m, 5.68m, 5.64m, 0.4m, DateTimeOffset.UtcNow);

        await firstInstance.Services.GetRequiredService<IQuoteUpdatePublisher>()
            .PublishAsync(new QuoteSnapshot(DateTimeOffset.UtcNow, [quote]), timeout.Token);
        await Polling.UntilAsync(
            () => Task.FromResult(first.Received.Count > 0 && second.Received.Count > 0), timeout.Token);

        await Task.Delay(500, timeout.Token);
        Assert.Equal(5.665m, Assert.Single(Assert.Single(first.Received).Quotes).Bid);
        Assert.Equal("Dólar americano", Assert.Single(Assert.Single(second.Received).Quotes).Name);
        await first.Connection.DisposeAsync();
        await second.Connection.DisposeAsync();
    }

    private ApiFactory CreateInstance() => new(
        databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);

    // Each instance subscribes in the background, so publishing has to wait for both.
    private static Task WaitForSubscribersAsync(ApiFactory factory, long expected, CancellationToken cancellationToken)
    {
        var redis = factory.Services.GetRequiredService<IConnectionMultiplexer>();
        var server = redis.GetServer(redis.GetEndPoints()[0]);
        var channel = RedisChannel.Literal("quotes:updated");

        return Polling.UntilAsync(
            async () => await server.SubscriptionSubscriberCountAsync(channel) >= expected, cancellationToken);
    }
}
