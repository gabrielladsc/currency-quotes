using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CurrencyQuotes.IntegrationTests;

public sealed class HealthEndpointTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    [Fact]
    public async Task Ready_WhenDatabasesAreAvailable_ReportsAllThreeHealthy()
    {
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);

        var response = await factory.CreateClient().GetAsync("/health/ready", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Healthy", "Healthy", "Healthy"], await ReadStatusesAsync(response));
    }

    [Fact]
    public async Task Ready_WhenDatabasesAreUnavailable_ReportsAllThreeUnhealthy()
    {
        using var factory = ApiFactory.WithoutDatabases();

        var response = await factory.CreateClient().GetAsync("/health/ready", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(["Unhealthy", "Unhealthy", "Unhealthy"], await ReadStatusesAsync(response));
    }

    [Fact]
    public async Task Live_WhenDatabasesAreUnavailable_StillSucceeds()
    {
        using var factory = ApiFactory.WithoutDatabases();

        var response = await factory.CreateClient().GetAsync("/health/live", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<string[]> ReadStatusesAsync(HttpResponseMessage response)
    {
        var report = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        var checks = report.GetProperty("checks");

        return
        [
            checks.GetProperty("postgres").GetString()!,
            checks.GetProperty("mongo").GetString()!,
            checks.GetProperty("redis").GetString()!,
        ];
    }
}
