using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CurrencyQuotes.IntegrationTests;

public sealed class ProblemDetailsTests
{
    [Fact]
    public async Task Get_WhenRouteDoesNotExist_ReturnsProblemDetailsWithCode()
    {
        using var factory = ApiFactory.WithoutDatabases();

        var response = await factory.CreateClient().GetAsync("/api/unknown", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal("not_found", problem.GetProperty("code").GetString());
    }
}
