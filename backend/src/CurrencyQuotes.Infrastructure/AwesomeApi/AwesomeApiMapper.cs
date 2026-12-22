using System.Globalization;
using CurrencyQuotes.Domain.Quotes;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

internal static class AwesomeApiMapper
{
    // Unix seconds stay below this value for thousands of years; anything above it is in milliseconds.
    private const long LargestTimestampInSeconds = 100_000_000_000;

    public static Quote ToQuote(string currencyCode, AwesomeApiQuote response) => new(
        currencyCode,
        ParseDecimal(response.Bid, nameof(response.Bid)),
        ParseDecimal(response.Ask, nameof(response.Ask)),
        ParseDecimal(response.High, nameof(response.High)),
        ParseDecimal(response.Low, nameof(response.Low)),
        ParseDecimal(response.PercentageChange, nameof(response.PercentageChange)),
        ParseTimestamp(response.Timestamp));

    private static decimal ParseDecimal(string? text, string fieldName) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number
            : throw new FormatException($"AwesomeAPI returned an invalid {fieldName}: '{text}'.");

    private static DateTimeOffset ParseTimestamp(string? text)
    {
        if (!long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var timestamp))
        {
            throw new FormatException($"AwesomeAPI returned an invalid timestamp: '{text}'.");
        }

        return timestamp > LargestTimestampInSeconds
            ? DateTimeOffset.FromUnixTimeMilliseconds(timestamp)
            : DateTimeOffset.FromUnixTimeSeconds(timestamp);
    }
}
