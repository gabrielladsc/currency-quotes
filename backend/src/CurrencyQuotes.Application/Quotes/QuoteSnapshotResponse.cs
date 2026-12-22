using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

public sealed record QuoteSnapshotResponse(DateTimeOffset FetchedAt, bool IsStale, IReadOnlyList<QuoteResponse> Quotes)
{
    public static QuoteSnapshotResponse From(QuoteSnapshot snapshot, DateTimeOffset now) => new(
        snapshot.FetchedAt,
        snapshot.IsStale(now),
        snapshot.Quotes.Select(QuoteResponse.From).ToList());
}

public sealed record QuoteResponse(
    string CurrencyCode,
    string Name,
    decimal Bid,
    decimal Ask,
    decimal High,
    decimal Low,
    decimal ChangePercentage,
    DateTimeOffset QuotedAt)
{
    public static QuoteResponse From(Quote quote) => new(
        quote.CurrencyCode,
        SupportedCurrencies.Find(quote.CurrencyCode)?.Name ?? quote.CurrencyCode,
        quote.Bid,
        quote.Ask,
        quote.High,
        quote.Low,
        quote.ChangePercentage,
        quote.QuotedAt);
}
