using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

public sealed class UserPersistenceTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    [Fact]
    public async Task Repositories_EnforceUniqueEmailsAndKeepFavoritesIdempotent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        await DatabaseSetup.InitializeAsync(factory, cancellationToken);
        await DatabaseSetup.InitializeAsync(factory, cancellationToken);
        await using var scope = factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var favorites = scope.ServiceProvider.GetRequiredService<IFavoriteRepository>();
        var user = User.Create("Ana", "ana@example.com", "hash", DateTimeOffset.UtcNow);

        Assert.True(await users.TryAddAsync(user, cancellationToken));
        Assert.False(await users.TryAddAsync(
            User.Create("Other", "ANA@example.com", "hash", DateTimeOffset.UtcNow), cancellationToken));
        var favorite = new FavoriteCurrency(user.Id, "USD", DateTimeOffset.UtcNow);
        await favorites.AddAsync(favorite, cancellationToken);
        await favorites.AddAsync(favorite with { }, cancellationToken);
        var stored = await favorites.GetCurrencyCodesAsync(user.Id, cancellationToken);
        await favorites.RemoveAsync(user.Id, "USD", cancellationToken);
        await favorites.RemoveAsync(user.Id, "USD", cancellationToken);

        Assert.Equal(["USD"], stored);
        Assert.Empty(await favorites.GetCurrencyCodesAsync(user.Id, cancellationToken));
    }
}
