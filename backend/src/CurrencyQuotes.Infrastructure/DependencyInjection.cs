using CurrencyQuotes.Infrastructure.Configuration;
using CurrencyQuotes.Infrastructure.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Npgsql;
using StackExchange.Redis;

namespace CurrencyQuotes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton(provider => NpgsqlDataSource.Create(GetDatabaseOptions(provider).Postgres));
        services.AddSingleton<IMongoClient>(provider => new MongoClient(GetDatabaseOptions(provider).Mongo));
        services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var redisConfiguration = ConfigurationOptions.Parse(GetDatabaseOptions(provider).Redis);
            // The application must start while Redis is unavailable; the client reconnects by itself.
            redisConfiguration.AbortOnConnectFail = false;

            return ConnectionMultiplexer.Connect(redisConfiguration);
        });

        services.AddDatabaseHealthChecks();

        return services;
    }

    private static DatabaseOptions GetDatabaseOptions(IServiceProvider provider) =>
        provider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
}
