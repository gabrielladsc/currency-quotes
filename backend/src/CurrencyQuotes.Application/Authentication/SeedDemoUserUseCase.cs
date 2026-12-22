using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Authentication;

public sealed record DemoAccount(string Name, string Email, string Password);

/// <summary>Creates a known account for evaluating the project. It must stay disabled in production.</summary>
public sealed class SeedDemoUserUseCase(
    IUserRepository userRepository,
    RegisterUserUseCase registerUser,
    FavoriteCurrenciesUseCase favorites)
{
    private static readonly string[] FavoriteCurrencyCodes = ["USD", "EUR", "BTC"];

    // Does nothing when the account exists, so that favorites changed by its user are not restored.
    public async Task SeedAsync(DemoAccount account, CancellationToken cancellationToken)
    {
        var registration = await registerUser.RegisterAsync(
            new(account.Name, account.Email, account.Password), cancellationToken);
        if (registration.ValidationErrors is { } errors)
        {
            throw new InvalidOperationException(
                $"The demo account is invalid: {string.Join(" ", errors.SelectMany(error => error.Value))}");
        }

        if (registration.Session is null)
        {
            return;
        }

        var user = await userRepository.FindByEmailAsync(User.NormalizeEmail(account.Email), cancellationToken);
        foreach (var currencyCode in FavoriteCurrencyCodes)
        {
            await favorites.TryAddAsync(user!.Id, currencyCode, cancellationToken);
        }
    }
}
