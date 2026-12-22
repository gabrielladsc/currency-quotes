using CurrencyQuotes.Application;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Worker.Collection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace CurrencyQuotes.UnitTests.Worker;

public sealed class QuoteCollectionWorkerTests
{
    [Fact]
    public async Task ExecuteAsync_RunsImmediatelyAndKeepsRunningAfterAFailure()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var calls = new SemaphoreSlim(0);
        var quoteProvider = Substitute.For<IQuoteProvider>();
        quoteProvider.GetLatestAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException())
            .AndDoes(_ => calls.Release());
        var timeProvider = new FakeTimeProvider();
        await using var services = new ServiceCollection()
            .AddSingleton<TimeProvider>(timeProvider)
            .AddSingleton(quoteProvider)
            .AddSingleton(Substitute.For<IQuoteCache>())
            .AddSingleton(Substitute.For<IQuoteUpdatePublisher>())
            .AddSingleton(Substitute.For<IQuoteHistoryRepository>())
            .AddQuoteCollection()
            .BuildServiceProvider();
        using var worker = new QuoteCollectionWorker(
            services.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new QuoteCollectionOptions { IntervalSeconds = 60 }),
            timeProvider,
            NullLogger<QuoteCollectionWorker>.Instance);

        await worker.StartAsync(cancellationToken);
        Assert.True(await calls.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken));
        timeProvider.Advance(TimeSpan.FromSeconds(60));
        Assert.True(await calls.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken));
        await worker.StopAsync(cancellationToken);
    }
}
