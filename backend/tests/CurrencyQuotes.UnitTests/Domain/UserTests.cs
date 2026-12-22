using CurrencyQuotes.Domain.Users;

namespace CurrencyQuotes.UnitTests.Domain;

public sealed class UserTests
{
    [Fact]
    public void Create_TrimsTheNameAndNormalizesTheEmail()
    {
        var user = User.Create("  Ana  ", "  Ana@Example.COM ", "hash", DateTimeOffset.UnixEpoch);

        Assert.Equal("Ana", user.Name);
        Assert.Equal("ana@example.com", user.Email);
    }
}
