using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Infrastructure.Initialization;
using Microsoft.Extensions.Options;

namespace CurrencyQuotes.Api.Migration;

/// <summary>One-shot mode that prepares the databases before any API instance starts.</summary>
public static class DatabaseMigration
{
    public const string CommandLineSwitch = "--migrate";

    private const string SeedDemoUserKey = "Seed:DemoUser";

    // Not validated on start: only the migrator receives these values.
    public static IServiceCollection AddDatabaseMigration(this IServiceCollection services)
    {
        services.AddOptions<DemoUserOptions>()
            .BindConfiguration(DemoUserOptions.SectionName)
            .ValidateDataAnnotations();

        return services;
    }

    public static async Task MigrateDatabasesAsync(this WebApplication app, CancellationToken cancellationToken)
    {
        foreach (var initializer in app.Services.GetServices<IDatabaseInitializer>())
        {
            await initializer.InitializeAsync(cancellationToken);
            app.Logger.LogInformation("Database initializer {Initializer} finished", initializer.GetType().Name);
        }

        if (app.Configuration.GetValue<bool>(SeedDemoUserKey))
        {
            await using var scope = app.Services.CreateAsyncScope();
            var demoUser = scope.ServiceProvider.GetRequiredService<IOptions<DemoUserOptions>>().Value;
            await scope.ServiceProvider.GetRequiredService<SeedDemoUserUseCase>()
                .SeedAsync(new(demoUser.Name, demoUser.Email, demoUser.Password), cancellationToken);
            app.Logger.LogInformation("Demo user is available");
        }
    }
}
