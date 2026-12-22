using CurrencyQuotes.Application.Quotes;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

namespace CurrencyQuotes.IntegrationTests;

internal static class HubConnections
{
    /// <summary>Connects through the in-memory server, the way the browser does: WebSockets without negotiation.</summary>
    public static async Task<(HubConnection Connection, List<QuoteSnapshotResponse> Received)> ConnectAsync(
        ApiFactory factory, CancellationToken cancellationToken)
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, "hubs/quotes"), options =>
            {
                options.Transports = HttpTransportType.WebSockets;
                options.SkipNegotiation = true;
                options.WebSocketFactory = async (context, token) =>
                    await factory.Server.CreateWebSocketClient().ConnectAsync(context.Uri, token);
            })
            .Build();
        var received = new List<QuoteSnapshotResponse>();
        connection.On<QuoteSnapshotResponse>("QuotesUpdated", received.Add);
        await connection.StartAsync(cancellationToken);

        return (connection, received);
    }
}
