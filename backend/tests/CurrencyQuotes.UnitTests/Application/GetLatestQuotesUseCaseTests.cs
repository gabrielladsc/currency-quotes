using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class GetLatestQuotesUseCaseTests
{
    private readonly IQuoteCache _quoteCache = Substitute.For<IQuoteCache>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task GetAsync_BeforeTheFirstCollection_ReturnsNull() => Assert.Null(await GetAsync());

    [Fact]
    public async Task GetAsync_WhenTheSnapshotIsOld_MarksItStale()
    {
        _quoteCache.GetLatestAsync(Arg.Any<CancellationToken>())
            .Returns(new QuoteSnapshot(_timeProvider.GetUtcNow().AddMinutes(-4), []));

        var response = await GetAsync();

        Assert.True(response!.IsStale);
    }

    private Task<QuoteSnapshotResponse?> GetAsync() =>
        new GetLatestQuotesUseCase(_quoteCache, _timeProvider).GetAsync(TestContext.Current.CancellationToken);
}
