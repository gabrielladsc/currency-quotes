namespace CurrencyQuotes.Infrastructure.Configuration;

/// <summary>Connection strings. Each registration validates only the one it needs.</summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    public string Postgres { get; init; } = string.Empty;

    public string Mongo { get; init; } = string.Empty;

    public string Redis { get; init; } = string.Empty;
}
