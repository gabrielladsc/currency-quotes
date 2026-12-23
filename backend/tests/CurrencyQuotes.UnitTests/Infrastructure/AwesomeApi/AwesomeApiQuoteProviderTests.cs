using System.Net;
using System.Text;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Quotes;
using CurrencyQuotes.Infrastructure.AwesomeApi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly.Timeout;

namespace CurrencyQuotes.UnitTests.Infrastructure.AwesomeApi;

public sealed class AwesomeApiQuoteProviderTests
{
    private static readonly string Sample = ReadSample("latest.json");

    [Fact]
    public async Task GetLatestAsync_ParsesStringNumbersAndBothTimestampUnits()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, Sample);

        var quotes = await GetLatestAsync(handler, ["USD", "JPY"]);

        Assert.Equal(5.665m, quotes[0].Bid);
        Assert.Equal(0.409435m, quotes[0].ChangePercentage);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1797945898), quotes[0].QuotedAt);
        Assert.Equal(0.03505597m, quotes[1].Bid);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1797945886), quotes[1].QuotedAt);
    }

    [Fact]
    public async Task GetLatestAsync_RequestsAllCurrenciesAtOnceAndSendsTheApiKey()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, Sample);

        await GetLatestAsync(handler, ["USD", "JPY"], apiKey: "test-key");

        var request = Assert.Single(handler.Requests);
        Assert.Equal("/json/last/USD-BRL,JPY-BRL", request.RequestUri?.AbsolutePath);
        Assert.Equal("test-key", request.Headers.GetValues("x-api-key").Single());
    }

    [Fact]
    public async Task GetLatestAsync_WhenCurrencyIsMissing_ReturnsTheOthers()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, Sample);

        var quotes = await GetLatestAsync(handler, ["USD", "EUR"]);

        Assert.Equal("USD", Assert.Single(quotes).CurrencyCode);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task GetLatestAsync_WhenRequestIsRejected_ThrowsWithoutRetrying(HttpStatusCode statusCode)
    {
        var handler = new FakeHttpMessageHandler(statusCode, "{}");

        await Assert.ThrowsAsync<HttpRequestException>(() => GetLatestAsync(handler, ["USD"]));

        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task GetLatestAsync_WhenRequestsTimeOut_RetriesAndThenFails()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, Sample) { Failure = new TimeoutRejectedException() };
        await using var provider = CreateServices(handler);

        await Assert.ThrowsAsync<TimeoutRejectedException>(() => provider.GetRequiredService<IQuoteProvider>()
            .GetLatestAsync(["USD"], TestContext.Current.CancellationToken));

        Assert.Equal(3, handler.Requests.Count);
    }

    [Fact]
    public async Task GetDailyAsync_WhenLaterItemsOmitTheCurrency_UsesTheRequestedOne()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ReadSample("daily.json"));
        await using var provider = CreateServices(handler);

        var quotes = await provider.GetRequiredService<IQuoteHistoryProvider>()
            .GetDailyAsync("USD", 90, TestContext.Current.CancellationToken);

        Assert.Equal("/json/daily/USD-BRL/90", Assert.Single(handler.Requests).RequestUri?.AbsolutePath);
        Assert.All(quotes, quote => Assert.Equal("USD", quote.CurrencyCode));
        Assert.Equal([5.6673m, 5.6419m], quotes.Select(quote => quote.Bid));
    }

    [Fact]
    public async Task GetLatestAsync_CallsTheConfiguredAddressEvenWithoutATrailingSlash()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, Sample);
        await using var provider = CreateServices(handler, baseUrl: "http://proxy.test/awesome");

        await provider.GetRequiredService<IQuoteProvider>()
            .GetLatestAsync(["USD"], TestContext.Current.CancellationToken);

        Assert.Equal("http://proxy.test/awesome/json/last/USD-BRL", Assert.Single(handler.Requests).RequestUri?.AbsoluteUri);
    }

    [Theory]
    [InlineData("""{"USDBRL":{"bid":"5,66","timestamp":"1797945898"}}""")]
    [InlineData("""{"USDBRL":{"bid":"5.66","ask":"5.67","high":"5.68","low":"5.64","pctChange":"0.4","timestamp":"today"}}""")]
    public async Task GetLatestAsync_WhenAFieldIsUnreadable_Fails(string body)
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, body);

        await Assert.ThrowsAsync<FormatException>(() => GetLatestAsync(handler, ["USD"]));
    }

    private static async Task<IReadOnlyList<Quote>> GetLatestAsync(
        FakeHttpMessageHandler handler,
        string[] currencyCodes,
        string? apiKey = null)
    {
        await using var provider = CreateServices(handler, apiKey);

        return await provider.GetRequiredService<IQuoteProvider>()
            .GetLatestAsync(currencyCodes, TestContext.Current.CancellationToken);
    }

    private static ServiceProvider CreateServices(
        FakeHttpMessageHandler handler,
        string? apiKey = null,
        string baseUrl = "https://provider.test/")
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AwesomeApi:BaseUrl"] = baseUrl,
                ["AwesomeApi:ApiKey"] = apiKey,
            })
            .Build();
        var services = new ServiceCollection().AddLogging().AddAwesomeApiQuoteProvider(configuration);
        // Retries without waiting, so that no test depends on the clock.
        services.ConfigureAll<HttpStandardResilienceOptions>(options => options.Retry.Delay = TimeSpan.Zero);
        services.ConfigureHttpClientDefaults(client => client.ConfigurePrimaryHttpMessageHandler(() => handler));

        return services.BuildServiceProvider();
    }

    private static string ReadSample(string fileName) => File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Infrastructure", "AwesomeApi", "Samples", fileName));

    private sealed class FakeHttpMessageHandler(HttpStatusCode statusCode, string body) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        public Exception? Failure { get; init; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request);
            if (Failure is not null)
            {
                return Task.FromException<HttpResponseMessage>(Failure);
            }

            return Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            });
        }
    }
}
