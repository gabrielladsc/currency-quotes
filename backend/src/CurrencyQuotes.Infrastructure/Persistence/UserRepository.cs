using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace CurrencyQuotes.Infrastructure.Persistence;

internal sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<bool> TryAddAsync(User user, CancellationToken cancellationToken)
    {
        context.Users.Add(user);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (UniqueViolation.IsCauseOf(exception))
        {
            context.Entry(user).State = EntityState.Detached;
            return false;
        }
    }

    public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        context.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);
}
