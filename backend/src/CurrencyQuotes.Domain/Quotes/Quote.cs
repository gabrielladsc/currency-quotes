namespace CurrencyQuotes.Domain.Quotes;

/// <summary>Price of one unit of a currency in Brazilian reais.</summary>
public sealed record Quote(
    string CurrencyCode,
    decimal Bid,
    decimal Ask,
    decimal High,
    decimal Low,
    decimal ChangePercentage,
    DateTimeOffset QuotedAt);
