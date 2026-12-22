using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Authentication;

public sealed record SignInRequest(string? Email, string? Password);

/// <summary>A null session without validation errors means wrong credentials.</summary>
public sealed record SignInResult(SessionResponse? Session = null, IDictionary<string, string[]>? ValidationErrors = null);

public sealed class SignInUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer tokenIssuer)
{
    private static string? _decoyPasswordHash;

    public async Task<SignInResult> SignInAsync(SignInRequest request, CancellationToken cancellationToken)
    {
        var errors = CredentialRules.Validate(request.Email, request.Password);
        if (errors.Count > 0)
        {
            return new SignInResult(ValidationErrors: errors);
        }

        var user = await userRepository.FindByEmailAsync(User.NormalizeEmail(request.Email!), cancellationToken);

        // An unknown email costs the same verification as a wrong password, so timing does not reveal accounts.
        var passwordHash = user?.PasswordHash
            ?? (_decoyPasswordHash ??= passwordHasher.Hash(Guid.NewGuid().ToString()));
        var isPasswordValid = passwordHasher.Verify(passwordHash, request.Password!);

        return user is not null && isPasswordValid
            ? new SignInResult(SessionResponse.From(user, tokenIssuer.Issue(user)))
            : new SignInResult();
    }
}
