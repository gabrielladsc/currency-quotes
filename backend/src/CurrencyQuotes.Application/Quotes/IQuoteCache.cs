using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

/// <summary>Holds the latest snapshot, shared by every process.</summary>
public interface IQuoteCache
{
    Task<QuoteSnapshot?> GetLatestAsync(CancellationToken cancellationToken);

    Task SaveLatestAsync(QuoteSnapshot snapshot, CancellationToken cancellationToken);
}
