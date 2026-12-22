using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.Application.Favorites;

/// <summary>Adding and removing are idempotent.</summary>
public interface IFavoriteRepository
{
    Task<IReadOnlyList<string>> GetCurrencyCodesAsync(Guid userId, CancellationToken cancellationToken);

    Task AddAsync(FavoriteCurrency favorite, CancellationToken cancellationToken);

    Task RemoveAsync(Guid userId, string currencyCode, CancellationToken cancellationToken);
}
