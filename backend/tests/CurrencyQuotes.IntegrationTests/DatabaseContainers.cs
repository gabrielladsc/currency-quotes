using Testcontainers.MongoDb;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace CurrencyQuotes.IntegrationTests;

public sealed class DatabaseContainers : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();
    private readonly MongoDbContainer _mongo = new MongoDbBuilder("mongo:8").Build();
    private readonly RedisContainer _redis = new RedisBuilder("redis:8").Build();

    public string PostgresConnectionString => _postgres.GetConnectionString();

    public string MongoConnectionString => _mongo.GetConnectionString();

    public string RedisConnectionString => _redis.GetConnectionString();

    public async ValueTask InitializeAsync() =>
        await Task.WhenAll(_postgres.StartAsync(), _mongo.StartAsync(), _redis.StartAsync());

    public async ValueTask DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await _mongo.DisposeAsync();
        await _redis.DisposeAsync();
    }
}
