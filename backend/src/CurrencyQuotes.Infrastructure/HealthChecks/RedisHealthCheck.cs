using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace CurrencyQuotes.Infrastructure.HealthChecks;

internal sealed class RedisHealthCheck(IConnectionMultiplexer connection) : IHealthCheck
{
    // Failures propagate as exceptions: the health check service logs them and reports Unhealthy.
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await connection.GetDatabase().PingAsync().WaitAsync(cancellationToken);

        return HealthCheckResult.Healthy();
    }
}
