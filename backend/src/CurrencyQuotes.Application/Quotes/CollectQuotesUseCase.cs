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
    IQuoteUpdatePublisher updatePublisher,
    TimeProvider timeProvider)
{
    // A provider failure propagates before anything is written, so the last snapshot is kept.
    public async Task CollectAsync(CancellationToken cancellationToken)
    {
        var currencyCodes = SupportedCurrencies.All.Select(currency => currency.Code).ToList();
        var quotes = await quoteProvider.GetLatestAsync(currencyCodes, cancellationToken);

        await historyRepository.AddIntradayAsync(quotes, cancellationToken);
        await historyRepository.SaveDailyAsync(quotes.Select(DailyQuote.From).ToList(), cancellationToken);
        var currentQuotes = await CompleteWithPreviousAsync(quotes, cancellationToken);
        var snapshot = new QuoteSnapshot(timeProvider.GetUtcNow(), currentQuotes);
        await quoteCache.SaveLatestAsync(snapshot, cancellationToken);
        // Published last, so that a failure here loses only the notification, never the data.
        await updatePublisher.PublishAsync(snapshot, cancellationToken);
    }

    // A currency the provider leaves out keeps its last quote, which still shows its own time.
    private async Task<IReadOnlyList<Quote>> CompleteWithPreviousAsync(
        IReadOnlyList<Quote> quotes, CancellationToken cancellationToken)
    {
        if (quotes.Count == SupportedCurrencies.All.Count
            || await quoteCache.GetLatestAsync(cancellationToken) is not { } previous)
        {
            return quotes;
        }

        var quotesByCode = previous.Quotes.ToDictionary(quote => quote.CurrencyCode);
        foreach (var quote in quotes)
        {
            quotesByCode[quote.CurrencyCode] = quote;
        }

        return SupportedCurrencies.All
            .Select(currency => quotesByCode.GetValueOrDefault(currency.Code))
            .OfType<Quote>()
            .ToList();
    }
}
