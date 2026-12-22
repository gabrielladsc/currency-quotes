using CurrencyQuotes.Domain.History;

namespace CurrencyQuotes.Application.History;

public sealed record QuoteHistoryResponse(string CurrencyCode, string Period, IReadOnlyList<HistoryPoint> Points);
