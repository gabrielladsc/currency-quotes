using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

public sealed class DemoUserSeedTests(DatabaseContainers databases) : IClassFixture<DatabaseContainers>
{
    [Fact]
    public async Task SeedAsync_WhenRunTwice_KeepsTheChangesOfTheDemoUser()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var factory = new ApiFactory(
            databases.PostgresConnectionString, databases.MongoConnectionString, databases.RedisConnectionString);
        await DatabaseSetup.InitializeAsync(factory, cancellationToken);
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = scope.ServiceProvider.GetRequiredService<SeedDemoUserUseCase>();
        var favorites = scope.ServiceProvider.GetRequiredService<FavoriteCurrenciesUseCase>();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var account = new DemoAccount("Demo", "Demo@Example.com", "secret-password");

        await seed.SeedAsync(account, cancellationToken);
        var user = await users.FindByEmailAsync("demo@example.com", cancellationToken);
        await favorites.RemoveAsync(user!.Id, "BTC", cancellationToken);
        await seed.SeedAsync(account, cancellationToken);

        Assert.Equal(["USD", "EUR"], await favorites.GetAsync(user.Id, cancellationToken));
    }
}
