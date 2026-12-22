using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CurrencyQuotes.IntegrationTests;

public sealed class FavoriteEndpointTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Favorites_AreIdempotentAndIsolatedPerUser()
    {
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        await DatabaseSetup.InitializeAsync(factory, CancellationToken);
        var first = await SignUpAsync(factory, "first@example.com");
        var second = await SignUpAsync(factory, "second@example.com");

        var added = await first.PutAsync("/api/me/favorites/usd", null, CancellationToken);
        var addedAgain = await first.PutAsync("/api/me/favorites/USD", null, CancellationToken);
        var unknown = await first.PutAsync("/api/me/favorites/XXX", null, CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, added.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, addedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(["USD"], await GetFavoritesAsync(first));
        Assert.Empty(await GetFavoritesAsync(second));

        await first.DeleteAsync("/api/me/favorites/usd", CancellationToken);

        Assert.Empty(await GetFavoritesAsync(first));
    }

    [Fact]
    public async Task Favorites_WithoutAToken_AnswerUnauthorizedWithCode()
    {
        using var factory = ApiFactory.WithoutDatabases();

        var response = await factory.CreateClient().GetAsync("/api/me/favorites", CancellationToken);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", problem.GetProperty("code").GetString());
    }

    private static async Task<HttpClient> SignUpAsync(ApiFactory factory, string email)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/auth/register", new { name = "Test", email, password = "secret-password" }, CancellationToken);
        var session = await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", session.GetProperty("accessToken").GetString());

        return client;
    }

    private static async Task<string[]> GetFavoritesAsync(HttpClient client) =>
        await client.GetFromJsonAsync<string[]>("/api/me/favorites", CancellationToken) ?? [];
}
