using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.Users;

namespace CurrencyQuotes.Application.Authentication;

/// <summary>Creates a known account for evaluating the project. It must stay disabled in production.</summary>
public sealed class SeedDemoUserUseCase(
    IUserRepository userRepository,
    RegisterUserUseCase registerUser,
    FavoriteCurrenciesUseCase favorites)
{
    public const string Email = "avaliador@teste.com";
    public const string Password = "Teste@123";

    private const string Name = "Avaliador";

    private static readonly string[] FavoriteCurrencyCodes = ["USD", "EUR", "BTC"];

    // Does nothing when the account exists, so that favorites changed by its user are not restored.
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var registration = await registerUser.RegisterAsync(new(Name, Email, Password), cancellationToken);
        if (registration.Session is null)
        {
            return;
        }

        var user = await userRepository.FindByEmailAsync(Email, cancellationToken);
        foreach (var currencyCode in FavoriteCurrencyCodes)
        {
            await favorites.TryAddAsync(user!.Id, currencyCode, cancellationToken);
        }
    }
}
