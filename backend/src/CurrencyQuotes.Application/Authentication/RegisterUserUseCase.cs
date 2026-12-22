using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Authentication;

public sealed record RegisterUserRequest(string? Name, string? Email, string? Password);

/// <summary>Exactly one of the three outcomes is set.</summary>
public sealed record RegisterUserResult(
    SessionResponse? Session = null,
    IDictionary<string, string[]>? ValidationErrors = null,
    bool IsEmailTaken = false);

public sealed class RegisterUserUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer tokenIssuer,
    TimeProvider timeProvider)
{
    public async Task<RegisterUserResult> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var errors = CredentialRules.Validate(request.Email, request.Password);
        var name = request.Name?.Trim() ?? string.Empty;
        if (name.Length is 0 or > User.NameMaxLength)
        {
            errors["name"] = [$"The name needs 1 to {User.NameMaxLength} characters."];
        }

        if (errors.Count > 0)
        {
            return new RegisterUserResult(ValidationErrors: errors);
        }

        var user = User.Create(name, request.Email!, passwordHasher.Hash(request.Password!), timeProvider.GetUtcNow());

        return await userRepository.TryAddAsync(user, cancellationToken)
            ? new RegisterUserResult(SessionResponse.From(user, tokenIssuer.Issue(user)))
            : new RegisterUserResult(IsEmailTaken: true);
    }
}
