using System.Net.Http.Json;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.Logging;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

internal sealed class AwesomeApiQuoteProvider(HttpClient httpClient, ILogger<AwesomeApiQuoteProvider> logger)
    : IQuoteProvider, IQuoteHistoryProvider
{
    public async Task<IReadOnlyList<Quote>> GetLatestAsync(
        IReadOnlyCollection<string> currencyCodes,
        CancellationToken cancellationToken)
    {
        var pairs = string.Join(',', currencyCodes.Select(ToPair));
        var responses = await httpClient.GetFromJsonAsync<Dictionary<string, AwesomeApiQuote>>(
            $"json/last/{pairs}", cancellationToken) ?? [];

        var quotes = new List<Quote>(currencyCodes.Count);
        foreach (var currencyCode in currencyCodes)
        {
            if (responses.TryGetValue(currencyCode + SupportedCurrencies.BaseCurrencyCode, out var response))
            {
                quotes.Add(AwesomeApiMapper.ToQuote(currencyCode, response));
            }
            else
            {
                logger.LogWarning("AwesomeAPI did not return a quote for {CurrencyCode}", currencyCode);
            }
        }

        return quotes.Count > 0 ? quotes : throw new InvalidOperationException("AwesomeAPI returned no quotes.");
    }

    public Task<IReadOnlyList<Quote>> GetDailyAsync(string currencyCode, int days, CancellationToken cancellationToken) =>
        GetSeriesAsync(currencyCode, $"json/daily/{ToPair(currencyCode)}/{days}", cancellationToken);

    public Task<IReadOnlyList<Quote>> GetRecentAsync(string currencyCode, int count, CancellationToken cancellationToken) =>
        GetSeriesAsync(currencyCode, $"json/{ToPair(currencyCode)}/{count}", cancellationToken);

    private static string ToPair(string currencyCode) => $"{currencyCode}-{SupportedCurrencies.BaseCurrencyCode}";

    // Later items of a series omit the currency fields, so the currency comes from the request.
    private async Task<IReadOnlyList<Quote>> GetSeriesAsync(
        string currencyCode, string path, CancellationToken cancellationToken)
    {
        var responses = await httpClient.GetFromJsonAsync<List<AwesomeApiQuote>>(path, cancellationToken) ?? [];

        return responses.Select(response => AwesomeApiMapper.ToQuote(currencyCode, response)).ToList();
    }
}
