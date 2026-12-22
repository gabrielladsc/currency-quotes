using CurrencyQuotes.Infrastructure;
using CurrencyQuotes.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CurrencyQuotes.UnitTests.Infrastructure;

public sealed class DatabaseOptionsTests
{
    [Fact]
    public void AddInfrastructure_WhenConnectionStringIsMissing_FailsValidation()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = "Host=localhost",
                ["ConnectionStrings:Mongo"] = "mongodb://localhost",
            })
            .Build();
        using var provider = new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<DatabaseOptions>>().Value);

        Assert.Contains(nameof(DatabaseOptions.Redis), exception.Message);
    }
}
