using System.Net;
using CurrencyQuotes.Application.History;
using CurrencyQuotes.Application.Quotes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace CurrencyQuotes.Infrastructure.AwesomeApi;

public static class AwesomeApiRegistration
{
    private const string ApiKeyHeader = "x-api-key";
    private const int MaxRetries = 2;

    public static IServiceCollection AddAwesomeApiQuoteProvider(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<AwesomeApiOptions>()
            .Bind(configuration.GetSection(AwesomeApiOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                options => options.BaseUrl is null or { IsAbsoluteUri: true, Scheme: "http" or "https" },
                "AwesomeApi:BaseUrl must be an absolute HTTP address.")
            .ValidateOnStart();

        services.AddHttpClient<AwesomeApiQuoteProvider>((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<AwesomeApiOptions>>().Value;
                client.BaseAddress = WithTrailingSlash(options.BaseUrl!);

                if (!string.IsNullOrWhiteSpace(options.ApiKey))
                {
                    client.DefaultRequestHeaders.Add(ApiKeyHeader, options.ApiKey);
                }
            })
            .AddStandardResilienceHandler(resilience =>
            {
                resilience.Retry.MaxRetryAttempts = MaxRetries;

                // A rate limited request is not retried: the next collection cycle is the retry.
                var defaultShouldHandle = resilience.Retry.ShouldHandle;
                resilience.Retry.ShouldHandle = arguments =>
                    arguments.Outcome.Result?.StatusCode == HttpStatusCode.TooManyRequests
                        ? ValueTask.FromResult(false)
                        : defaultShouldHandle(arguments);
            });

        services.AddTransient<IQuoteProvider>(provider => provider.GetRequiredService<AwesomeApiQuoteProvider>());
        services.AddTransient<IQuoteHistoryProvider>(provider => provider.GetRequiredService<AwesomeApiQuoteProvider>());

        return services;
    }

    // Request paths are relative, so without it the last segment of the address would be replaced.
    private static Uri WithTrailingSlash(Uri address) =>
        address.AbsoluteUri.EndsWith('/') ? address : new Uri(address.AbsoluteUri + "/");
}
