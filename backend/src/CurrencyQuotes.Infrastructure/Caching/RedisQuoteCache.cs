using System.Text.Json;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using StackExchange.Redis;

namespace CurrencyQuotes.Infrastructure.Caching;

internal sealed class RedisQuoteCache(IConnectionMultiplexer connection) : IQuoteCache
{
    private const string LatestSnapshotKey = "quotes:latest";

    public async Task<QuoteSnapshot?> GetLatestAsync(CancellationToken cancellationToken)
    {
        var json = await connection.GetDatabase().StringGetAsync(LatestSnapshotKey).WaitAsync(cancellationToken);

        return json.HasValue ? JsonSerializer.Deserialize<QuoteSnapshot>(json.ToString(), JsonSerializerOptions.Web) : null;
    }

    // No expiration: an old quote shown with its time is better than an empty screen.
    public Task SaveLatestAsync(QuoteSnapshot snapshot, CancellationToken cancellationToken) =>
        connection.GetDatabase()
            .StringSetAsync(LatestSnapshotKey, JsonSerializer.Serialize(snapshot, JsonSerializerOptions.Web))
            .WaitAsync(cancellationToken);
}
