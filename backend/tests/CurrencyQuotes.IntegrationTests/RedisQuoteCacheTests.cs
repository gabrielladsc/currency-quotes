using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

public sealed class RedisQuoteCacheTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    [Fact]
    public async Task SaveLatestAsync_StoresTheSnapshotThatIsReadBack()
    {
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        var cache = factory.Services.GetRequiredService<IQuoteCache>();
        var fetchedAt = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);
        var quote = new Quote("USD", 5.665m, 5.667m, 5.6797m, 5.6419m, 0.409435m, fetchedAt.AddSeconds(-2));

        await cache.SaveLatestAsync(new QuoteSnapshot(fetchedAt, [quote]), TestContext.Current.CancellationToken);
        var stored = await cache.GetLatestAsync(TestContext.Current.CancellationToken);

        Assert.NotNull(stored);
        Assert.Equal(fetchedAt, stored.FetchedAt);
        Assert.Equal(quote, Assert.Single(stored.Quotes));
    }
}
