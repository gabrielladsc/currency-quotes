using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace CurrencyQuotes.Infrastructure.Persistence;

internal sealed class FavoriteRepository(AppDbContext context) : IFavoriteRepository
{
    public async Task<IReadOnlyList<string>> GetCurrencyCodesAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.FavoriteCurrencies
            .Where(favorite => favorite.UserId == userId)
            .OrderBy(favorite => favorite.CreatedAt)
            .Select(favorite => favorite.CurrencyCode)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(FavoriteCurrency favorite, CancellationToken cancellationToken)
    {
        context.FavoriteCurrencies.Add(favorite);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (UniqueViolation.IsCauseOf(exception))
        {
            // Already a favorite.
        }
        finally
        {
            // A later add of the same currency in this scope must not collide with the tracked instance.
            context.Entry(favorite).State = EntityState.Detached;
        }
    }

    public Task RemoveAsync(Guid userId, string currencyCode, CancellationToken cancellationToken) =>
        context.FavoriteCurrencies
            .Where(favorite => favorite.UserId == userId && favorite.CurrencyCode == currencyCode)
            .ExecuteDeleteAsync(cancellationToken);
}
