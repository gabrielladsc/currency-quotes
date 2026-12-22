using CurrencyQuotes.Infrastructure.Initialization;
using MongoDB.Driver;

namespace CurrencyQuotes.Infrastructure.History;

internal sealed class HistoryIndexInitializer(HistoryCollections collections) : IDatabaseInitializer
{
    private static readonly TimeSpan IntradayRetention = TimeSpan.FromDays(7);

    // Creating an index that already exists does nothing.
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var intraday = Builders<IntradayQuoteDocument>.IndexKeys;
        await collections.Intraday.Indexes.CreateManyAsync(
            [
                new(intraday.Ascending(document => document.CurrencyCode).Ascending(document => document.QuotedAt),
                    new CreateIndexOptions { Unique = true }),
                new(intraday.Ascending(document => document.QuotedAt),
                    new CreateIndexOptions { ExpireAfter = IntradayRetention }),
            ],
            cancellationToken);

        var daily = Builders<DailyQuoteDocument>.IndexKeys;
        await collections.Daily.Indexes.CreateOneAsync(
            new CreateIndexModel<DailyQuoteDocument>(
                daily.Ascending(document => document.CurrencyCode).Ascending(document => document.Date),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);
    }
}
