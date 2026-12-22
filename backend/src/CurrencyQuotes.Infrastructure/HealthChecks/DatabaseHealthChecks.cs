using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CurrencyQuotes.Infrastructure.HealthChecks;

public static class DatabaseHealthChecks
{
    public const string ReadinessTag = "ready";

    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(3);

    internal static void AddDatabaseHealthCheck<THealthCheck>(this IServiceCollection services, string name)
        where THealthCheck : class, IHealthCheck =>
        services.AddHealthChecks()
            .AddCheck<THealthCheck>(name, HealthStatus.Unhealthy, [ReadinessTag], CheckTimeout);
}
