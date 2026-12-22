using CurrencyQuotes.Domain.Currencies;
using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Favorites;

/// <summary>The favorites of one user. The user id always comes from the access token.</summary>
public sealed class FavoriteCurrenciesUseCase(IFavoriteRepository favoriteRepository, TimeProvider timeProvider)
{
    public Task<IReadOnlyList<string>> GetAsync(Guid userId, CancellationToken cancellationToken) =>
        favoriteRepository.GetCurrencyCodesAsync(userId, cancellationToken);

    /// <returns>False when the currency is not supported.</returns>
    public async Task<bool> TryAddAsync(Guid userId, string currencyCode, CancellationToken cancellationToken)
    {
        var currency = SupportedCurrencies.Find(currencyCode);
        if (currency is null)
        {
            return false;
        }

        var favorite = new FavoriteCurrency(userId, currency.Code, timeProvider.GetUtcNow());
        await favoriteRepository.AddAsync(favorite, cancellationToken);
        return true;
    }

    public Task RemoveAsync(Guid userId, string currencyCode, CancellationToken cancellationToken) =>
        favoriteRepository.RemoveAsync(userId, currencyCode.ToUpperInvariant(), cancellationToken);
}
