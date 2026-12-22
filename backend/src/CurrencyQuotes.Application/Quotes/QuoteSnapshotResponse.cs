namespace CurrencyQuotes.Application.Quotes;

public sealed record QuoteSnapshotResponse(DateTimeOffset FetchedAt, bool IsStale, IReadOnlyList<QuoteResponse> Quotes);

public sealed record QuoteResponse(
    string CurrencyCode,
    string Name,
    decimal Bid,
    decimal Ask,
    decimal High,
    decimal Low,
    decimal ChangePercentage,
    DateTimeOffset QuotedAt);
