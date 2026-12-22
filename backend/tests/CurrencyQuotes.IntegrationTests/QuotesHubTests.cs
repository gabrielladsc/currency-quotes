using Microsoft.AspNetCore.SignalR.Client;

namespace CurrencyQuotes.IntegrationTests;

public sealed class QuotesHubTests
{
    [Fact]
    public async Task Connect_WithoutSigningInOrNegotiating_Succeeds()
    {
        using var factory = ApiFactory.WithoutDatabases();

        var (connection, _) = await HubConnections.ConnectAsync(factory, TestContext.Current.CancellationToken);

        Assert.Equal(HubConnectionState.Connected, connection.State);
        await connection.DisposeAsync();
    }
}
