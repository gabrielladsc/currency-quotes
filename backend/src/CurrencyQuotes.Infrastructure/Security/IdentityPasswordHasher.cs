using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace CurrencyQuotes.Infrastructure.Security;

/// <summary>Salted PBKDF2 from ASP.NET Core Identity, without the rest of the framework.</summary>
internal sealed class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    // The default hasher does not use the user argument.
    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
}
