using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CurrencyQuotes.Infrastructure.HealthChecks;

internal sealed class MongoHealthCheck(IMongoClient mongoClient) : IHealthCheck
{
    // Failures propagate as exceptions: the health check service logs them and reports Unhealthy.
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await mongoClient.GetDatabase("admin")
            .RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: cancellationToken);

        return HealthCheckResult.Healthy();
    }
}
