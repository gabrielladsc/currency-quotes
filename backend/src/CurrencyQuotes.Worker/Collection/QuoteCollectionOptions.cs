using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Worker.Collection;

public sealed class QuoteCollectionOptions
{
    public const string SectionName = "QuoteCollection";

    /// <summary>Below 30 seconds the monthly request quota of an API key would be exceeded.</summary>
    [Range(30, 3600)]
    public int IntervalSeconds { get; init; } = 60;
}
