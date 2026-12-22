using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CurrencyQuotes.IntegrationTests;

public sealed class AccountTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    private const string Password = "secret-password";

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Register_WhenRequestedSimultaneously_CreatesOneAccountAndRejectsTheOther()
    {
        using var factory = await CreateApiAsync();
        var client = factory.CreateClient();
        var request = new { name = "Ana", email = "simultaneous@example.com", password = Password };

        var responses = await Task.WhenAll(
            client.PostAsJsonAsync("/api/auth/register", request, CancellationToken),
            client.PostAsJsonAsync("/api/auth/register", request, CancellationToken));

        Assert.Equal(
            [HttpStatusCode.Created, HttpStatusCode.Conflict],
            responses.Select(response => response.StatusCode).Order());
        var conflict = responses.Single(response => response.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal("email_already_registered", await ReadCodeAsync(conflict));
    }

    [Fact]
    public async Task Login_AnswersTheSameForUnknownEmailAndWrongPassword()
    {
        using var factory = await CreateApiAsync();
        var client = factory.CreateClient();
        await client.PostAsJsonAsync(
            "/api/auth/register", new { name = "Bia", email = "bia@example.com", password = Password }, CancellationToken);

        var signedIn = await client.PostAsJsonAsync(
            "/api/auth/login", new { email = "BIA@example.com", password = Password }, CancellationToken);
        var wrongPassword = await client.PostAsJsonAsync(
            "/api/auth/login", new { email = "bia@example.com", password = "another-password" }, CancellationToken);
        var unknownEmail = await client.PostAsJsonAsync(
            "/api/auth/login", new { email = "nobody@example.com", password = Password }, CancellationToken);

        Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);
        Assert.Equal("invalid_credentials", await ReadCodeAsync(wrongPassword));
        Assert.Equal("invalid_credentials", await ReadCodeAsync(unknownEmail));
    }

    private async Task<ApiFactory> CreateApiAsync()
    {
        var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        await DatabaseSetup.InitializeAsync(factory, CancellationToken);

        return factory;
    }

    private static async Task<string?> ReadCodeAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>(CancellationToken)).GetProperty("code").GetString();
}
