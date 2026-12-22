using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Application.Quotes;

/// <summary>Announces a new snapshot to every process that is listening.</summary>
public interface IQuoteUpdatePublisher
{
    Task PublishAsync(QuoteSnapshot snapshot, CancellationToken cancellationToken);
}
