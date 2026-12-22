namespace CurrencyQuotes.Application.Quotes;

/// <summary>Reads only the cache: a request never reaches the external provider.</summary>
public sealed class GetLatestQuotesUseCase(IQuoteCache quoteCache, TimeProvider timeProvider)
{
    /// <returns>Null while no collection has succeeded yet.</returns>
    public async Task<QuoteSnapshotResponse?> GetAsync(CancellationToken cancellationToken)
    {
        var snapshot = await quoteCache.GetLatestAsync(cancellationToken);

        return snapshot is null ? null : QuoteSnapshotResponse.From(snapshot, timeProvider.GetUtcNow());
    }
}
