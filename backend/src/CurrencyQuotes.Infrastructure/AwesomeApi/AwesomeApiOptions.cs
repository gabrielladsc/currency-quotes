using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

public sealed class AwesomeApiOptions
{
    public const string SectionName = "AwesomeApi";

    /// <summary>Where the provider answers. Has no default: it comes from the environment.</summary>
    [Required]
    public Uri? BaseUrl { get; init; }

    /// <summary>Optional: the application works without it, with responses cached for one minute.</summary>
    public string? ApiKey { get; init; }
}
