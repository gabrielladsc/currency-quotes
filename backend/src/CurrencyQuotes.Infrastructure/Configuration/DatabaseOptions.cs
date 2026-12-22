using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Infrastructure.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required]
    public string Postgres { get; init; } = string.Empty;

    [Required]
    public string Mongo { get; init; } = string.Empty;

    [Required]
    public string Redis { get; init; } = string.Empty;
}
