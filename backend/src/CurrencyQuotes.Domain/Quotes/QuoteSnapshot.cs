namespace CurrencyQuotes.Domain.Quotes;

/// <summary>The quotes obtained by one successful collection.</summary>
public sealed record QuoteSnapshot(DateTimeOffset FetchedAt, IReadOnlyList<Quote> Quotes)
{
    private static readonly TimeSpan StaleAfter = TimeSpan.FromMinutes(3);

    public bool IsStale(DateTimeOffset now) => now - FetchedAt > StaleAfter;
}
