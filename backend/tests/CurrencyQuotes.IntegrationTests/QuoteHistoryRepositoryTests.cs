using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.History;
using CurrencyQuotes.Domain.Quotes;
using CurrencyQuotes.Infrastructure.Initialization;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

public sealed class QuoteHistoryRepositoryTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

    [Fact]
    public async Task AddIntradayAsync_WhenRepeated_DoesNotDuplicatePoints()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = CreateFactory();
        var repository = await CreateRepositoryAsync(factory);
        var quote = new Quote("USD", 5.665m, 5.667m, 5.68m, 5.64m, 0.4m, Now);

        await repository.AddIntradayAsync([quote], cancellationToken);
        await repository.AddIntradayAsync([quote, quote with { QuotedAt = Now.AddMinutes(1) }], cancellationToken);
        var points = await repository.GetIntradayAsync("USD", Now.AddHours(-1), cancellationToken);

        Assert.Equal([Now, Now.AddMinutes(1)], points.Select(point => point.QuotedAt));
    }

    [Fact]
    public async Task SaveDailyAsync_NeverReplacesANewerPointWithAnOlderOne()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = CreateFactory();
        var repository = await CreateRepositoryAsync(factory);
        var date = DailyQuote.DateOf(Now);
        var newer = new DailyQuote("EUR", date, 6.10m, 6.20m, 6.00m, Now);

        await repository.SaveDailyAsync([newer], cancellationToken);
        await repository.SaveDailyAsync([newer with { Bid = 1m, QuotedAt = Now.AddHours(-1) }], cancellationToken);
        var points = await repository.GetDailyAsync("EUR", date, cancellationToken);

        var point = Assert.Single(points);
        Assert.Equal(6.10m, point.Bid);
        Assert.Equal(6.20m, point.High);
    }

    private ApiFactory CreateFactory() => new(
        databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);

    private static async Task<IQuoteHistoryRepository> CreateRepositoryAsync(ApiFactory factory)
    {
        foreach (var initializer in factory.Services.GetServices<IDatabaseInitializer>())
        {
            await initializer.InitializeAsync(TestContext.Current.CancellationToken);
        }

        return factory.Services.GetRequiredService<IQuoteHistoryRepository>();
    }
}
