using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.History;
using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

/// <summary>One collection cycle: asks the provider for every supported currency and stores the result.</summary>
public sealed class CollectQuotesUseCase(
    IQuoteProvider quoteProvider,
    IQuoteHistoryRepository historyRepository,
    IQuoteCache quoteCache,
    TimeProvider timeProvider)
{
    // A provider failure propagates before anything is written, so the last snapshot is kept.
    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        var currencyCodes = SupportedCurrencies.All.Select(currency => currency.Code).ToList();
        var quotes = await quoteProvider.GetLatestAsync(currencyCodes, cancellationToken);

        await historyRepository.AddIntradayAsync(quotes, cancellationToken);
        await historyRepository.SaveDailyAsync(quotes.Select(DailyQuote.From).ToList(), cancellationToken);
        await quoteCache.SaveLatestAsync(new QuoteSnapshot(timeProvider.GetUtcNow(), quotes), cancellationToken);
    }
}
