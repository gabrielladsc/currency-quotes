using CurrencyQuotes.Domain.History;
using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.History;

/// <summary>Stores quote history. Every write can be repeated without creating duplicates.</summary>
public interface IQuoteHistoryRepository
{
    /// <summary>Adds the points whose currency and instant are not stored yet.</summary>
    Task AddIntradayAsync(IReadOnlyCollection<Quote> quotes, CancellationToken cancellationToken);

    /// <summary>Creates or updates daily points. An older quote never replaces a newer one.</summary>
    Task SaveDailyAsync(IReadOnlyCollection<DailyQuote> dailyQuotes, CancellationToken cancellationToken);

    Task<IReadOnlyList<HistoryPoint>> GetIntradayAsync(
        string currencyCode, DateTimeOffset since, CancellationToken cancellationToken);

    Task<IReadOnlyList<HistoryPoint>> GetDailyAsync(
        string currencyCode, DateOnly since, CancellationToken cancellationToken);
}
