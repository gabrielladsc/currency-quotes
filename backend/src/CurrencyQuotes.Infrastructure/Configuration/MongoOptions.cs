using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Infrastructure.Configuration;

public sealed class MongoOptions
{
    public const string SectionName = "Mongo";

    [Required]
    public string Database { get; init; } = string.Empty;
}
