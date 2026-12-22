using CurrencyQuotes.Application;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.Quotes;
using CurrencyQuotes.Worker.History;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Worker;

public sealed class HistoryBackfillWorkerTests
{
    [Fact]
    public async Task ExecuteAsync_WhenOneCurrencyFails_BackfillsTheOthersAndRetriesIt()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var historyProvider = Substitute.For<IQuoteHistoryProvider>();
        historyProvider.GetDailyAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<Quote>());
        historyProvider.GetRecentAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<Quote>());
        historyProvider.GetDailyAsync("USD", Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(
                _ => Task.FromException<IReadOnlyList<Quote>>(new HttpRequestException()),
                _ => Task.FromResult<IReadOnlyList<Quote>>([]));
        await using var services = new ServiceCollection()
            .AddSingleton(historyProvider)
            .AddSingleton(Substitute.For<IQuoteHistoryRepository>())
            .AddQuoteCollection()
            .BuildServiceProvider();
        using var worker = new HistoryBackfillWorker(
            services.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new HistoryBackfillOptions { PauseSeconds = 0, RetryDelaySeconds = 0 }),
            TimeProvider.System,
            NullLogger<HistoryBackfillWorker>.Instance);

        await worker.StartAsync(cancellationToken);
        await worker.ExecuteTask!.WaitAsync(cancellationToken);

        await historyProvider.Received(2).GetDailyAsync("USD", 90, Arg.Any<CancellationToken>());
        await historyProvider.Received(SupportedCurrencies.All.Count)
            .GetRecentAsync(Arg.Any<string>(), 100, Arg.Any<CancellationToken>());
    }
}
