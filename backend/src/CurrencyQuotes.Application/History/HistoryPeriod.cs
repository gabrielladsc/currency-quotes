namespace CurrencyQuotes.Application.History;

/// <summary>A chart period. Intraday periods read per-minute points; the others read daily ones.</summary>
public sealed record HistoryPeriod(string Code, int Days, bool IsIntraday)
{
    public const string DefaultCode = "30d";

    private static readonly HistoryPeriod[] All =
    [
        new("24h", 1, true),
        new("7d", 7, false),
        new(DefaultCode, 30, false),
        new("90d", 90, false),
    ];

    public static HistoryPeriod? Find(string code) => Array.Find(All, period => period.Code == code);
}
