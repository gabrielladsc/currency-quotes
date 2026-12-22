using System.Globalization;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.History;
using CurrencyQuotes.Domain.Quotes;
using MongoDB.Driver;

namespace CurrencyQuotes.Infrastructure.History;

internal sealed class MongoQuoteHistoryRepository(HistoryCollections collections) : IQuoteHistoryRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    public Task AddIntradayAsync(IReadOnlyCollection<Quote> quotes, CancellationToken cancellationToken)
    {
        var inserts = quotes.Select(quote => new InsertOneModel<IntradayQuoteDocument>(new IntradayQuoteDocument
        {
            CurrencyCode = quote.CurrencyCode,
            Bid = quote.Bid,
            Ask = quote.Ask,
            QuotedAt = quote.QuotedAt.UtcDateTime,
        }));

        return WriteIgnoringDuplicatesAsync(collections.Intraday, inserts.ToList<WriteModel<IntradayQuoteDocument>>(), cancellationToken);
    }

    public Task SaveDailyAsync(IReadOnlyCollection<DailyQuote> dailyQuotes, CancellationToken cancellationToken)
    {
        var upserts = dailyQuotes.Select(ToUpsert).ToList<WriteModel<DailyQuoteDocument>>();

        return WriteIgnoringDuplicatesAsync(collections.Daily, upserts, cancellationToken);
    }

    public async Task<IReadOnlyList<HistoryPoint>> GetIntradayAsync(
        string currencyCode, DateTimeOffset since, CancellationToken cancellationToken)
    {
        var documents = await collections.Intraday
            .Find(document => document.CurrencyCode == currencyCode && document.QuotedAt >= since.UtcDateTime)
            .SortBy(document => document.QuotedAt)
            .ToListAsync(cancellationToken);

        return documents.Select(document => new HistoryPoint(ToInstant(document.QuotedAt), document.Bid, null, null)).ToList();
    }

    public async Task<IReadOnlyList<HistoryPoint>> GetDailyAsync(
        string currencyCode, DateOnly since, CancellationToken cancellationToken)
    {
        var filter = Builders<DailyQuoteDocument>.Filter;
        var documents = await collections.Daily
            .Find(filter.Eq(document => document.CurrencyCode, currencyCode)
                & filter.Gte(document => document.Date, Format(since)))
            .SortBy(document => document.Date)
            .ToListAsync(cancellationToken);

        return documents
            .Select(document => new HistoryPoint(ToInstant(document.QuotedAt), document.Bid, document.High, document.Low))
            .ToList();
    }

    private static ReplaceOneModel<DailyQuoteDocument> ToUpsert(DailyQuote dailyQuote)
    {
        var date = Format(dailyQuote.Date);
        var quotedAt = dailyQuote.QuotedAt.UtcDateTime;
        var filter = Builders<DailyQuoteDocument>.Filter;

        // When a newer point exists the filter does not match, the upsert tries to insert
        // and the unique index rejects it, which keeps the newer point.
        return new ReplaceOneModel<DailyQuoteDocument>(
            filter.Eq(document => document.CurrencyCode, dailyQuote.CurrencyCode)
                & filter.Eq(document => document.Date, date)
                & filter.Lte(document => document.QuotedAt, quotedAt),
            new DailyQuoteDocument
            {
                CurrencyCode = dailyQuote.CurrencyCode,
                Date = date,
                Bid = dailyQuote.Bid,
                High = dailyQuote.High,
                Low = dailyQuote.Low,
                QuotedAt = quotedAt,
            })
        {
            IsUpsert = true,
        };
    }

    private static async Task WriteIgnoringDuplicatesAsync<TDocument>(
        IMongoCollection<TDocument> collection,
        IReadOnlyCollection<WriteModel<TDocument>> writes,
        CancellationToken cancellationToken)
    {
        if (writes.Count == 0)
        {
            return;
        }

        try
        {
            await collection.BulkWriteAsync(writes, new BulkWriteOptions { IsOrdered = false }, cancellationToken);
        }
        catch (MongoBulkWriteException exception) when (
            exception.WriteConcernError is null
            && exception.WriteErrors.All(error => error.Category == ServerErrorCategory.DuplicateKey))
        {
            // Already stored: this is what makes the writes repeatable.
        }
    }

    private static string Format(DateOnly date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static DateTimeOffset ToInstant(DateTime utcDateTime) =>
        new(DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc));
}
