using CurrencyQuotes.Application.Quotes;
using Microsoft.AspNetCore.SignalR;

namespace CurrencyQuotes.Api.Realtime;

/// <summary>Messages the server sends. Clients never call the server.</summary>
public interface IQuotesClient
{
    Task QuotesUpdated(QuoteSnapshotResponse snapshot);
}

public sealed class QuotesHub : Hub<IQuotesClient>;
