using Microsoft.AspNetCore.Http.Connections;

namespace CurrencyQuotes.Api.Realtime;

public static class RealtimeExtensions
{
    private const string HubPath = "/hubs/quotes";

    public static IServiceCollection AddQuoteRealtime(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddHostedService<QuoteUpdateRelay>();

        return services;
    }

    // WebSockets only: without the negotiation request, no sticky session is needed between instances.
    public static void MapQuotesHub(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapHub<QuotesHub>(HubPath, options => options.Transports = HttpTransportType.WebSockets);
}
