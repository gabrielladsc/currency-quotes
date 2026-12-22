namespace CurrencyQuotes.Domain.History;

/// <summary>One point of a chart. High and low exist only for daily points.</summary>
public sealed record HistoryPoint(DateTimeOffset QuotedAt, decimal Bid, decimal? High, decimal? Low);
