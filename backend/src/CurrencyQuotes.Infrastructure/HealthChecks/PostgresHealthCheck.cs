using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace CurrencyQuotes.Infrastructure.HealthChecks;

internal sealed class PostgresHealthCheck(NpgsqlDataSource dataSource) : IHealthCheck
{
    // Failures propagate as exceptions: the health check service logs them and reports Unhealthy.
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await using var command = dataSource.CreateCommand("SELECT 1");
        await command.ExecuteScalarAsync(cancellationToken);

        return HealthCheckResult.Healthy();
    }
}
