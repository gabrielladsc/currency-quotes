using System.Net;

namespace CurrencyQuotes.IntegrationTests;

public sealed class ApiDocumentationTests
{
    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task Get_WhenDocumentationIsRequested_Succeeds(string path)
    {
        using var factory = ApiFactory.WithoutDatabases();

        var response = await factory.CreateClient().GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
