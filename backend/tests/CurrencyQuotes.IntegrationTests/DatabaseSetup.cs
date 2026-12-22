using CurrencyQuotes.Infrastructure.Initialization;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyQuotes.IntegrationTests;

internal static class DatabaseSetup
{
    /// <summary>Does what the migrator does before any instance starts.</summary>
    public static async Task InitializeAsync(ApiFactory factory, CancellationToken cancellationToken)
    {
        foreach (var initializer in factory.Services.GetServices<IDatabaseInitializer>())
        {
            await initializer.InitializeAsync(cancellationToken);
        }
    }
}
