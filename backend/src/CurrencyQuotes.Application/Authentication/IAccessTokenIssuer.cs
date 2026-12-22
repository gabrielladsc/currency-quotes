using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Authentication;

public interface IAccessTokenIssuer
{
    AccessToken Issue(User user);
}

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);
