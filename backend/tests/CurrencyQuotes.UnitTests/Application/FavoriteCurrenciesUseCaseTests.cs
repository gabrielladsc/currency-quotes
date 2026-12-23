using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Domain.Users;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class FavoriteCurrenciesUseCaseTests
{
    private static readonly Guid UserId = Guid.NewGuid();

    private readonly IFavoriteRepository _favoriteRepository = Substitute.For<IFavoriteRepository>();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task TryAddAsync_StoresTheCodeAsTheCatalogWritesIt()
    {
        var isAdded = await CreateUseCase().TryAddAsync(UserId, "usd", TestContext.Current.CancellationToken);

        Assert.True(isAdded);
        await _favoriteRepository.Received(1).AddAsync(
            new FavoriteCurrency(UserId, "USD", _timeProvider.GetUtcNow()), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TryAddAsync_WhenCurrencyIsNotSupported_StoresNothing()
    {
        var isAdded = await CreateUseCase().TryAddAsync(UserId, "XXX", TestContext.Current.CancellationToken);

        Assert.False(isAdded);
        await _favoriteRepository.DidNotReceive().AddAsync(Arg.Any<FavoriteCurrency>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveAsync_AcceptsTheCodeInAnyLetterCase()
    {
        await CreateUseCase().RemoveAsync(UserId, "usd", TestContext.Current.CancellationToken);

        await _favoriteRepository.Received(1).RemoveAsync(UserId, "USD", Arg.Any<CancellationToken>());
    }

    private FavoriteCurrenciesUseCase CreateUseCase() => new(_favoriteRepository, _timeProvider);
}
