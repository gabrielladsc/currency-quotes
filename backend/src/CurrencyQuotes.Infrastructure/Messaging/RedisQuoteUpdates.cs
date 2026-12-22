using System.Text.Json;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using StackExchange.Redis;

namespace CurrencyQuotes.Infrastructure.Messaging;

internal sealed class RedisQuoteUpdates(IConnectionMultiplexer connection) : IQuoteUpdatePublisher
{
    public const string ChannelName = "quotes:updated";

    private static readonly RedisChannel Channel = RedisChannel.Literal(ChannelName);

    public Task PublishAsync(QuoteSnapshot snapshot, CancellationToken cancellationToken) =>
        connection.GetSubscriber()
            .PublishAsync(Channel, JsonSerializer.Serialize(snapshot, JsonSerializerOptions.Web))
            .WaitAsync(cancellationToken);
}
