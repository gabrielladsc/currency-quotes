using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Domain.History;

/// <summary>Summary of one currency on one calendar day in São Paulo.</summary>
public sealed record DailyQuote(
    string CurrencyCode,
    DateOnly Date,
    decimal Bid,
    decimal High,
    decimal Low,
    DateTimeOffset QuotedAt)
{
    private static readonly TimeZoneInfo MarketTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static DailyQuote From(Quote quote) => new(
        quote.CurrencyCode,
        DateOf(quote.QuotedAt),
        quote.Bid,
        quote.High,
        quote.Low,
        quote.QuotedAt);

    public static DateOnly DateOf(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, MarketTimeZone).DateTime);
}
