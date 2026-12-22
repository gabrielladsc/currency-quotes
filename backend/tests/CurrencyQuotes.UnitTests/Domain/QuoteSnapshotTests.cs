using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.UnitTests.Domain;

public sealed class QuoteSnapshotTests
{
    private static readonly DateTimeOffset FetchedAt = new(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(180, false)]
    [InlineData(181, true)]
    public void IsStale_AfterThreeMinutesWithoutCollection_ReturnsTrue(int elapsedSeconds, bool expected)
    {
        var snapshot = new QuoteSnapshot(FetchedAt, []);

        Assert.Equal(expected, snapshot.IsStale(FetchedAt.AddSeconds(elapsedSeconds)));
    }
}
