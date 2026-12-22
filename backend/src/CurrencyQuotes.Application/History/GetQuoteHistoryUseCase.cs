using CurrencyQuotes.Domain.History;

namespace CurrencyQuotes.Application.History;

public sealed class GetQuoteHistoryUseCase(IQuoteHistoryRepository historyRepository, TimeProvider timeProvider)
{
    public async Task<QuoteHistoryResponse> GetAsync(
        string currencyCode, HistoryPeriod period, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var points = period.IsIntraday
            ? await historyRepository.GetIntradayAsync(currencyCode, now.AddDays(-period.Days), cancellationToken)
            // Today counts as one of the days of the period.
            : await historyRepository.GetDailyAsync(
                currencyCode, DailyQuote.DateOf(now).AddDays(1 - period.Days), cancellationToken);

        return new QuoteHistoryResponse(currencyCode, period.Code, points);
    }
}
