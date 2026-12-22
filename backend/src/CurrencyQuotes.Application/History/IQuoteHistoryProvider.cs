using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.History;

/// <summary>External source of past quotes against the Brazilian real.</summary>
public interface IQuoteHistoryProvider
{
    /// <summary>One quote per day, for the most recent days.</summary>
    Task<IReadOnlyList<Quote>> GetDailyAsync(string currencyCode, int days, CancellationToken cancellationToken);

    /// <summary>The most recent quotes, about one minute apart.</summary>
    Task<IReadOnlyList<Quote>> GetRecentAsync(string currencyCode, int count, CancellationToken cancellationToken);
}
