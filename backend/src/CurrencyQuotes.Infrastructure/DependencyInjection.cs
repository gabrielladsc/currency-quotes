using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Application.Users;
using CurrencyQuotes.Infrastructure.Caching;
using CurrencyQuotes.Infrastructure.Configuration;
using CurrencyQuotes.Infrastructure.HealthChecks;
using CurrencyQuotes.Infrastructure.History;
using CurrencyQuotes.Infrastructure.Initialization;
using CurrencyQuotes.Infrastructure.Messaging;
using CurrencyQuotes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Npgsql;
using StackExchange.Redis;

namespace CurrencyQuotes.Infrastructure;

/// <summary>Each process registers only the infrastructure it uses.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        services.RequireConnectionString(configuration, nameof(DatabaseOptions.Postgres), options => options.Postgres);
        services.AddSingleton(provider => NpgsqlDataSource.Create(GetDatabaseOptions(provider).Postgres));
        services.AddDbContext<AppDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>()));
        services.AddSingleton<IDatabaseInitializer, RelationalMigrationInitializer>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddDatabaseHealthCheck<PostgresHealthCheck>("postgres");

        return services;
    }

    public static IServiceCollection AddMongo(this IServiceCollection services, IConfiguration configuration)
    {
        services.RequireConnectionString(configuration, nameof(DatabaseOptions.Mongo), options => options.Mongo);
        services.AddSingleton<IMongoClient>(provider => new MongoClient(GetDatabaseOptions(provider).Mongo));
        services.AddOptions<MongoOptions>()
            .Bind(configuration.GetSection(MongoOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<HistoryCollections>();
        services.AddSingleton<IQuoteHistoryRepository, MongoQuoteHistoryRepository>();
        services.AddSingleton<IDatabaseInitializer, HistoryIndexInitializer>();
        services.AddDatabaseHealthCheck<MongoHealthCheck>("mongo");

        return services;
    }

    public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
    {
        services.RequireConnectionString(configuration, nameof(DatabaseOptions.Redis), options => options.Redis);
        services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var redisConfiguration = ConfigurationOptions.Parse(GetDatabaseOptions(provider).Redis);
            // The application must start while Redis is unavailable; the client reconnects by itself.
            redisConfiguration.AbortOnConnectFail = false;

            return ConnectionMultiplexer.Connect(redisConfiguration);
        });
        services.AddSingleton<IQuoteCache, RedisQuoteCache>();
        services.AddLogging();
        services.AddSingleton<RedisQuoteUpdates>();
        services.AddSingleton<IQuoteUpdatePublisher>(provider => provider.GetRequiredService<RedisQuoteUpdates>());
        services.AddSingleton<IQuoteUpdateSubscriber>(provider => provider.GetRequiredService<RedisQuoteUpdates>());
        services.AddDatabaseHealthCheck<RedisHealthCheck>("redis");

        return services;
    }

    private static void RequireConnectionString(
        this IServiceCollection services,
        IConfiguration configuration,
        string name,
        Func<DatabaseOptions, string> connectionString) =>
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(connectionString(options)),
                $"{DatabaseOptions.SectionName}:{name} is required.")
            .ValidateOnStart();

    private static DatabaseOptions GetDatabaseOptions(IServiceProvider provider) =>
        provider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
}
