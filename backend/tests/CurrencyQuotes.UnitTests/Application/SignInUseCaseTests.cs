using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class SignInUseCaseTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IAccessTokenIssuer _tokenIssuer = Substitute.For<IAccessTokenIssuer>();

    [Fact]
    public async Task SignInAsync_FindsTheUserByNormalizedEmail()
    {
        var user = User.Create("Ana", "ana@example.com", "hashed", DateTimeOffset.UnixEpoch);
        _userRepository.FindByEmailAsync("ana@example.com", Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.Verify("hashed", "secret-password").Returns(true);
        _tokenIssuer.Issue(user).Returns(new AccessToken("token", DateTimeOffset.UnixEpoch));

        var result = await SignInAsync(" ANA@example.com ");

        Assert.Equal("token", result.Session?.AccessToken);
    }

    [Fact]
    public async Task SignInAsync_WhenEmailIsUnknown_StillVerifiesAPassword()
    {
        _passwordHasher.Hash(Arg.Any<string>()).Returns("decoy");

        var result = await SignInAsync("unknown@example.com");

        Assert.Null(result.Session);
        Assert.Null(result.ValidationErrors);
        _passwordHasher.Received(1).Verify(Arg.Any<string>(), "secret-password");
    }

    private Task<SignInResult> SignInAsync(string email) =>
        new SignInUseCase(_userRepository, _passwordHasher, _tokenIssuer)
            .SignInAsync(new(email, "secret-password"), TestContext.Current.CancellationToken);
}
