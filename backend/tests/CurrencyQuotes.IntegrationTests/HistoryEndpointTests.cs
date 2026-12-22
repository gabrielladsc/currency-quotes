using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.History;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

public sealed class HistoryEndpointTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    [Fact]
    public async Task GetHistory_ReturnsTheStoredDailyPoints()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        var client = factory.CreateClient();
        var now = DateTimeOffset.UtcNow;
        await factory.Services.GetRequiredService<IQuoteHistoryRepository>()
            .SaveDailyAsync([new DailyQuote("GBP", DailyQuote.DateOf(now), 7.2m, 7.3m, 7.1m, now)], cancellationToken);

        var history = await client.GetFromJsonAsync<QuoteHistoryResponse>("/api/quotes/gbp/history", cancellationToken);

        Assert.NotNull(history);
        Assert.Equal(("GBP", "30d"), (history.CurrencyCode, history.Period));
        Assert.Equal(7.2m, Assert.Single(history.Points).Bid);
    }

    [Theory]
    [InlineData("/api/quotes/XXX/history", HttpStatusCode.NotFound, "currency_not_found")]
    [InlineData("/api/quotes/USD/history?period=1y", HttpStatusCode.BadRequest, "invalid_period")]
    public async Task GetHistory_WhenRequestIsInvalid_ReturnsProblemWithCode(
        string path, HttpStatusCode expectedStatus, string expectedCode)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = ApiFactory.WithoutDatabases();

        var response = await factory.CreateClient().GetAsync(path, cancellationToken);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);

        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(expectedCode, problem.GetProperty("code").GetString());
    }
}
