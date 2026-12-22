using CurrencyQuotes.Application.Authentication;
using CurrencyQuotes.Application.Favorites;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CurrencyQuotes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddQuoteQueries(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<GetLatestQuotesUseCase>();
        services.AddScoped<GetQuoteHistoryUseCase>();

        return services;
    }

    public static IServiceCollection AddUserAccounts(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<RegisterUserUseCase>();
        services.AddScoped<SignInUseCase>();
        services.AddScoped<FavoriteCurrenciesUseCase>();
        services.AddScoped<SeedDemoUserUseCase>();

        return services;
    }

    public static IServiceCollection AddQuoteCollection(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<CollectQuotesUseCase>();
        services.AddScoped<BackfillHistoryUseCase>();

        return services;
    }
}
