using CurrencyQuotes.Domain.History;

namespace CurrencyQuotes.UnitTests.Domain;

public sealed class DailyQuoteTests
{
    [Theory]
    [InlineData("2026-12-22T02:59:59Z", "2026-12-21")]
    [InlineData("2026-12-22T03:00:00Z", "2026-12-22")]
    public void DateOf_UsesTheCalendarDayInSaoPaulo(string instant, string expectedDate) =>
        Assert.Equal(DateOnly.Parse(expectedDate), DailyQuote.DateOf(DateTimeOffset.Parse(instant)));
}
