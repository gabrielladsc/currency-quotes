using CurrencyQuotes.Application.History;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class GetQuoteHistoryUseCaseTests
{
    // 01:00 UTC is still the previous day in São Paulo.
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 12, 22, 1, 0, 0, TimeSpan.Zero));
    private readonly IQuoteHistoryRepository _historyRepository = Substitute.For<IQuoteHistoryRepository>();

    [Fact]
    public async Task GetAsync_ForDailyPeriod_CountsTodayInSaoPauloAsOneDay()
    {
        await GetAsync("7d");

        await _historyRepository.Received(1)
            .GetDailyAsync("USD", new DateOnly(2026, 12, 15), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAsync_ForTheLastDay_ReadsIntradayPoints()
    {
        await GetAsync("24h");

        await _historyRepository.Received(1)
            .GetIntradayAsync("USD", _timeProvider.GetUtcNow().AddDays(-1), Arg.Any<CancellationToken>());
    }

    private Task<QuoteHistoryResponse> GetAsync(string period) =>
        new GetQuoteHistoryUseCase(_historyRepository, _timeProvider)
            .GetAsync("USD", HistoryPeriod.Find(period)!, TestContext.Current.CancellationToken);
}
