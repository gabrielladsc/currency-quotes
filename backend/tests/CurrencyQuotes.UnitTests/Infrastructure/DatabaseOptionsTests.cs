using CurrencyQuotes.Infrastructure;
using CurrencyQuotes.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CurrencyQuotes.UnitTests.Infrastructure;

public sealed class DatabaseOptionsTests
{
    [Fact]
    public void AddRedis_WhenConnectionStringIsMissing_FailsValidation()
    {
        var configuration = new ConfigurationBuilder().Build();
        using var provider = new ServiceCollection().AddRedis(configuration).BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<DatabaseOptions>>().Value);

        Assert.Contains(nameof(DatabaseOptions.Redis), exception.Message);
    }
}
