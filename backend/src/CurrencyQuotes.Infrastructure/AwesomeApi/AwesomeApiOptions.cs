using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

public sealed class AwesomeApiOptions
{
    public const string SectionName = "AwesomeApi";

    [Required]
    public Uri BaseUrl { get; init; } = new("https://economia.awesomeapi.com.br/");

    /// <summary>Optional: the application works without it, with responses cached for one minute.</summary>
    public string? ApiKey { get; init; }
}
