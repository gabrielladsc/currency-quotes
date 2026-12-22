using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

/// <summary>Reads only the cache: a request never reaches the external provider.</summary>
public sealed class GetLatestQuotesUseCase(IQuoteCache quoteCache, TimeProvider timeProvider)
{
    /// <returns>Null while no collection has succeeded yet.</returns>
    public async Task<QuoteSnapshotResponse?> GetAsync(CancellationToken cancellationToken)
    {
        var snapshot = await quoteCache.GetLatestAsync(cancellationToken);

        return snapshot is null
            ? null
            : new QuoteSnapshotResponse(
                snapshot.FetchedAt,
                snapshot.IsStale(timeProvider.GetUtcNow()),
                snapshot.Quotes.Select(ToResponse).ToList());
    }

    private static QuoteResponse ToResponse(Quote quote) => new(
        quote.CurrencyCode,
        SupportedCurrencies.Find(quote.CurrencyCode)?.Name ?? quote.CurrencyCode,
        quote.Bid,
        quote.Ask,
        quote.High,
        quote.Low,
        quote.ChangePercentage,
        quote.QuotedAt);
}
