using System.Text.Json;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace CurrencyQuotes.Infrastructure.Messaging;

internal sealed class RedisQuoteUpdates(IConnectionMultiplexer connection, ILogger<RedisQuoteUpdates> logger)
    : IQuoteUpdatePublisher, IQuoteUpdateSubscriber
{
    public const string ChannelName = "quotes:updated";

    private static readonly RedisChannel Channel = RedisChannel.Literal(ChannelName);

    public Task PublishAsync(QuoteSnapshot snapshot, CancellationToken cancellationToken) =>
        connection.GetSubscriber()
            .PublishAsync(Channel, JsonSerializer.Serialize(snapshot, JsonSerializerOptions.Web))
            .WaitAsync(cancellationToken);

    // The Redis client restores subscriptions by itself after reconnecting.
    public async Task SubscribeAsync(Func<QuoteSnapshot, Task> handleAsync, CancellationToken cancellationToken)
    {
        var messages = await connection.GetSubscriber().SubscribeAsync(Channel).WaitAsync(cancellationToken);
        messages.OnMessage(async message =>
        {
            try
            {
                var snapshot = JsonSerializer.Deserialize<QuoteSnapshot>(message.Message.ToString(), JsonSerializerOptions.Web);
                await handleAsync(snapshot!);
            }
            // One message that cannot be handled must not end the subscription.
            catch (Exception exception)
            {
                logger.LogError(exception, "Handling a quote update failed");
            }
        });
    }
}
