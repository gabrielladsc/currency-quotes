using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Domain.Users;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace CurrencyQuotes.UnitTests.Application;

public sealed class RegisterUserUseCaseTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IAccessTokenIssuer _tokenIssuer = Substitute.For<IAccessTokenIssuer>();

    [Fact]
    public async Task RegisterAsync_StoresOnlyTheHashAndReturnsASession()
    {
        _passwordHasher.Hash("secret-password").Returns("hashed");
        _tokenIssuer.Issue(Arg.Any<User>()).Returns(new AccessToken("token", DateTimeOffset.UnixEpoch));
        _userRepository.TryAddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>()).Returns(true);

        var result = await RegisterAsync(new("Ana", "Ana@Example.com", "secret-password"));

        Assert.Equal("ana@example.com", result.Session?.User.Email);
        await _userRepository.Received(1).TryAddAsync(
            Arg.Is<User>(user => user!.PasswordHash == "hashed"), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("", "ana@example.com", "secret-password", "name")]
    [InlineData("Ana", "not-an-email", "secret-password", "email")]
    [InlineData("Ana", "Ana <ana@example.com>", "secret-password", "email")]
    [InlineData("Ana", "ana@example.com", "short", "password")]
    public async Task RegisterAsync_WhenInputIsInvalid_ReportsTheField(
        string name, string email, string password, string expectedField)
    {
        var result = await RegisterAsync(new(name, email, password));

        Assert.Equal(expectedField, Assert.Single(result.ValidationErrors!).Key);
        await _userRepository.DidNotReceive().TryAddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailIsTaken_DoesNotIssueASession()
    {
        _passwordHasher.Hash(Arg.Any<string>()).Returns("hashed");

        var result = await RegisterAsync(new("Ana", "ana@example.com", "secret-password"));

        Assert.True(result.IsEmailTaken);
        Assert.Null(result.Session);
    }

    private Task<RegisterUserResult> RegisterAsync(RegisterUserRequest request) =>
        new RegisterUserUseCase(_userRepository, _passwordHasher, _tokenIssuer, new FakeTimeProvider())
            .RegisterAsync(request, TestContext.Current.CancellationToken);
}
