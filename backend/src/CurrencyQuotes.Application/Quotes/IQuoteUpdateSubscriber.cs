using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

public interface IQuoteUpdateSubscriber
{
    /// <summary>Calls the handler for every published snapshot, including after a lost connection returns.</summary>
    Task SubscribeAsync(Func<QuoteSnapshot, Task> handleAsync, CancellationToken cancellationToken);
}
