using System.Text.Json.Serialization;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

/// <summary>Shape returned by the provider, where every number is a string.</summary>
internal sealed record AwesomeApiQuote(
    [property: JsonPropertyName("code")] string? Code,
    [property: JsonPropertyName("bid")] string? Bid,
    [property: JsonPropertyName("ask")] string? Ask,
    [property: JsonPropertyName("high")] string? High,
    [property: JsonPropertyName("low")] string? Low,
    [property: JsonPropertyName("pctChange")] string? PercentageChange,
    [property: JsonPropertyName("timestamp")] string? Timestamp);
