using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.History;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class CollectQuotesUseCaseTests
{
    private readonly IQuoteProvider _quoteProvider = Substitute.For<IQuoteProvider>();
    private readonly IQuoteCache _quoteCache = Substitute.For<IQuoteCache>();
    private readonly IQuoteHistoryRepository _historyRepository = Substitute.For<IQuoteHistoryRepository>();
    private readonly IQuoteUpdatePublisher _updatePublisher = Substitute.For<IQuoteUpdatePublisher>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task CollectAsync_RequestsEveryCurrencyOnceAndStoresTheSnapshot()
    {
        IReadOnlyList<Quote> quotes = [new("USD", 1, 1, 1, 1, 0, _timeProvider.GetUtcNow())];
        _quoteProvider.GetLatestAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>()).Returns(quotes);

        await CreateUseCase().CollectAsync(TestContext.Current.CancellationToken);

        await _quoteProvider.Received(1).GetLatestAsync(
            Arg.Is<IReadOnlyCollection<string>>(codes => codes!.Count == SupportedCurrencies.All.Count),
            Arg.Any<CancellationToken>());
        await _quoteCache.Received(1).SaveLatestAsync(
            Arg.Is<QuoteSnapshot>(snapshot => snapshot!.FetchedAt == _timeProvider.GetUtcNow() && snapshot.Quotes == quotes),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CollectAsync_WhenProviderFails_KeepsLastSnapshot()
    {
        _quoteProvider.GetLatestAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>()).ThrowsAsync(new HttpRequestException());

        await Assert.ThrowsAsync<HttpRequestException>(
            () => CreateUseCase().CollectAsync(TestContext.Current.CancellationToken));

        await _quoteCache.DidNotReceive().SaveLatestAsync(Arg.Any<QuoteSnapshot>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CollectAsync_RecordsIntradayAndDailyHistory()
    {
        IReadOnlyList<Quote> quotes = [new("USD", 1, 1, 2, 1, 0, _timeProvider.GetUtcNow())];
        _quoteProvider.GetLatestAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>()).Returns(quotes);

        await CreateUseCase().CollectAsync(TestContext.Current.CancellationToken);

        await _historyRepository.Received(1).AddIntradayAsync(quotes, Arg.Any<CancellationToken>());
        await _historyRepository.Received(1).SaveDailyAsync(
            Arg.Is<IReadOnlyCollection<DailyQuote>>(daily => daily!.Single().High == 2),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CollectAsync_PublishesTheSnapshotOnlyAfterStoringIt()
    {
        IReadOnlyList<Quote> quotes = [new("USD", 1, 1, 1, 1, 0, _timeProvider.GetUtcNow())];
        _quoteProvider.GetLatestAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>()).Returns(quotes);

        await CreateUseCase().CollectAsync(TestContext.Current.CancellationToken);

        Received.InOrder(() =>
        {
            _quoteCache.SaveLatestAsync(Arg.Any<QuoteSnapshot>(), Arg.Any<CancellationToken>());
            _updatePublisher.PublishAsync(Arg.Any<QuoteSnapshot>(), Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task CollectAsync_WhenACurrencyIsLeftOut_KeepsItsLastQuoteWithoutRecordingItAgain()
    {
        var earlier = _timeProvider.GetUtcNow().AddMinutes(-1);
        _quoteCache.GetLatestAsync(Arg.Any<CancellationToken>()).Returns(
            new QuoteSnapshot(earlier, [new("USD", 1, 1, 1, 1, 0, earlier), new("EUR", 2, 2, 2, 2, 0, earlier)]));
        IReadOnlyList<Quote> quotes = [new("USD", 3, 3, 3, 3, 0, _timeProvider.GetUtcNow())];
        _quoteProvider.GetLatestAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>()).Returns(quotes);

        await CreateUseCase().CollectAsync(TestContext.Current.CancellationToken);

        await _quoteCache.Received(1).SaveLatestAsync(
            Arg.Is<QuoteSnapshot>(snapshot => snapshot!.Quotes.Select(quote => quote.Bid).SequenceEqual(new[] { 3m, 2m })),
            Arg.Any<CancellationToken>());
        await _historyRepository.Received(1).AddIntradayAsync(quotes, Arg.Any<CancellationToken>());
    }

    private CollectQuotesUseCase CreateUseCase() => new(_quoteProvider, _historyRepository, _quoteCache, _updatePublisher, _timeProvider);
}
