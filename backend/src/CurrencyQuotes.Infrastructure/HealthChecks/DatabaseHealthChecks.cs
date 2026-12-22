using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CurrencyQuotes.Infrastructure.HealthChecks;

public static class DatabaseHealthChecks
{
    public const string ReadinessTag = "ready";

    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(3);

    internal static void AddDatabaseHealthChecks(this IServiceCollection services) =>
        services.AddHealthChecks()
            .AddCheck<PostgresHealthCheck>("postgres", HealthStatus.Unhealthy, [ReadinessTag], CheckTimeout)
            .AddCheck<MongoHealthCheck>("mongo", HealthStatus.Unhealthy, [ReadinessTag], CheckTimeout)
            .AddCheck<RedisHealthCheck>("redis", HealthStatus.Unhealthy, [ReadinessTag], CheckTimeout);
}
