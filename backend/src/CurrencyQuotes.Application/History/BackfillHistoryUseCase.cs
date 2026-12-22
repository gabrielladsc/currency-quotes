using CurrencyQuotes.Domain.History;

namespace CurrencyQuotes.Application.History;

/// <summary>Loads past quotes of one currency, filling charts on first run and gaps left by downtime.</summary>
public sealed class BackfillHistoryUseCase(IQuoteHistoryProvider historyProvider, IQuoteHistoryRepository historyRepository)
{
    private const int DailyDays = 90;
    private const int RecentQuotes = 100;

    public async Task BackfillAsync(string currencyCode, CancellationToken cancellationToken)
    {
        var daily = await historyProvider.GetDailyAsync(currencyCode, DailyDays, cancellationToken);
        await historyRepository.SaveDailyAsync(daily.Select(DailyQuote.From).ToList(), cancellationToken);

        var recent = await historyProvider.GetRecentAsync(currencyCode, RecentQuotes, cancellationToken);
        await historyRepository.AddIntradayAsync(recent, cancellationToken);
    }
}
