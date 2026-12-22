using CurrencyQuotes.Infrastructure.Initialization;

namespace CurrencyQuotes.Api.Migration;

/// <summary>One-shot mode that prepares the databases before any API instance starts.</summary>
public static class DatabaseMigration
{
    public const string CommandLineSwitch = "--migrate";

    public static async Task MigrateDatabasesAsync(this WebApplication app, CancellationToken cancellationToken)
    {
        foreach (var initializer in app.Services.GetServices<IDatabaseInitializer>())
        {
            await initializer.InitializeAsync(cancellationToken);
            app.Logger.LogInformation("Database initializer {Initializer} finished", initializer.GetType().Name);
        }
    }
}
