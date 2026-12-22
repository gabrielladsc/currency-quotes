using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Authentication;

public sealed record SessionResponse(string AccessToken, DateTimeOffset ExpiresAt, SessionUser User)
{
    public static SessionResponse From(User user, AccessToken token) =>
        new(token.Value, token.ExpiresAt, new SessionUser(user.Name, user.Email));
}

public sealed record SessionUser(string Name, string Email);
