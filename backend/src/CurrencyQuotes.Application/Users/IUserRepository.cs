using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Users;

public interface IUserRepository
{
    /// <returns>False when the email is already registered, even by a simultaneous request.</returns>
    Task<bool> TryAddAsync(User user, CancellationToken cancellationToken);

    Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);
}
