using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.Users;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class SeedDemoUserUseCaseTests
{
    [Fact]
    public async Task SeedAsync_WhenTheConfiguredAccountIsInvalid_Fails()
    {
        var users = Substitute.For<IUserRepository>();
        var timeProvider = new FakeTimeProvider();
        var seed = new SeedDemoUserUseCase(
            users,
            new RegisterUserUseCase(
                users, Substitute.For<IPasswordHasher>(), Substitute.For<IAccessTokenIssuer>(), timeProvider),
            new FavoriteCurrenciesUseCase(Substitute.For<IFavoriteRepository>(), timeProvider));

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(
            () => seed.SeedAsync(new("Demo", "demo@example.com", "short"), TestContext.Current.CancellationToken));

        Assert.Contains("password", failure.Message);
    }
}
