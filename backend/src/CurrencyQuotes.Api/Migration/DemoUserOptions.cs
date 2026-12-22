using System.ComponentModel.DataAnnotations;

namespace CurrencyQuotes.Api.Migration;

/// <summary>The account seeded for evaluation. Read only when seeding is enabled.</summary>
public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUser";

    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
