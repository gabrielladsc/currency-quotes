using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

/// <summary>External source of current quotes against the Brazilian real.</summary>
public interface IQuoteProvider
{
    Task<IReadOnlyList<Quote>> GetLatestAsync(IReadOnlyCollection<string> currencyCodes, CancellationToken cancellationToken);
}
