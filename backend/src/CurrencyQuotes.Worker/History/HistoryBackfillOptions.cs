using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Worker.History;

/// <summary>Pacing of the backfill, because the provider rejects bursts of requests without an API key.</summary>
public sealed class HistoryBackfillOptions
{
    public const string SectionName = "HistoryBackfill";

    [Range(0, 600)]
    public int PauseSeconds { get; init; } = 5;

    [Range(0, 3600)]
    public int RetryDelaySeconds { get; init; } = 120;

    [Range(1, 20)]
    public int MaxAttempts { get; init; } = 5;
}
