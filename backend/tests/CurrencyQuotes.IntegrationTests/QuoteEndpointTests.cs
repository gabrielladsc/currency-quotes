using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

public sealed class QuoteEndpointTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    // A single test keeps the order explicit: the cache starts empty and is then filled.
    [Fact]
    public async Task GetQuotes_AnswersUnavailableUntilACollectionIsCached()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        var client = factory.CreateClient();

        var emptyResponse = await client.GetAsync("/api/quotes", cancellationToken);
        var problem = await emptyResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, emptyResponse.StatusCode);
        Assert.Equal("quotes_unavailable", problem.GetProperty("code").GetString());

        var quote = new Quote("USD", 5.665m, 5.667m, 5.6797m, 5.6419m, 0.409435m, DateTimeOffset.UtcNow);
        await factory.Services.GetRequiredService<IQuoteCache>()
            .SaveLatestAsync(new QuoteSnapshot(DateTimeOffset.UtcNow, [quote]), cancellationToken);

        var snapshot = await client.GetFromJsonAsync<QuoteSnapshotResponse>("/api/quotes", cancellationToken);

        Assert.NotNull(snapshot);
        Assert.False(snapshot.IsStale);
        Assert.Equal("Dólar americano", Assert.Single(snapshot.Quotes).Name);
    }

    [Fact]
    public async Task GetCurrencies_ReturnsTheCatalogWithoutNeedingADatabase()
    {
        using var factory = ApiFactory.WithoutDatabases();

        var currencies = await factory.CreateClient()
            .GetFromJsonAsync<JsonElement>("/api/currencies", TestContext.Current.CancellationToken);

        Assert.Equal(12, currencies.GetArrayLength());
    }
}
