using System.Net.Mail;
using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Authentication;

/// <summary>Input rules. Errors are keyed by request field.</summary>
public static class CredentialRules
{
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 128;

    public static Dictionary<string, string[]> Validate(string? email, string? password)
    {
        var errors = new Dictionary<string, string[]>();
        var trimmedEmail = email?.Trim() ?? string.Empty;

        if (trimmedEmail.Length > User.EmailMaxLength
            || !MailAddress.TryCreate(trimmedEmail, out var address)
            || address.Address != trimmedEmail)
        {
            errors["email"] = ["A valid email address is required."];
        }

        if (password is null || password.Length is < PasswordMinLength or > PasswordMaxLength)
        {
            errors["password"] = [$"The password needs {PasswordMinLength} to {PasswordMaxLength} characters."];
        }

        return errors;
    }
}
