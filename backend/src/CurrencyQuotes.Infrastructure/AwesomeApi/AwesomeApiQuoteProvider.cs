using System.Net.Http.Json;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.Quotes;
using Microsoft.Extensions.Logging;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

internal sealed class AwesomeApiQuoteProvider(HttpClient httpClient, ILogger<AwesomeApiQuoteProvider> logger) : IQuoteProvider
{
    public async Task<IReadOnlyList<Quote>> GetLatestAsync(
        IReadOnlyCollection<string> currencyCodes,
        CancellationToken cancellationToken)
    {
        var pairs = string.Join(',', currencyCodes.Select(code => $"{code}-{SupportedCurrencies.BaseCurrencyCode}"));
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
}
