using CurrencyQuotes.Application;
using CurrencyQuotes.Infrastructure;
using CurrencyQuotes.Infrastructure.AwesomeApi;
using CurrencyQuotes.Worker.Collection;
using CurrencyQuotes.Worker.History;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddMongo(builder.Configuration)
    .AddRedis(builder.Configuration)
    .AddAwesomeApiQuoteProvider(builder.Configuration)
    .AddQuoteCollection();

builder.Services.AddOptions<QuoteCollectionOptions>()
    .Bind(builder.Configuration.GetSection(QuoteCollectionOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHostedService<QuoteCollectionWorker>();
builder.Services.AddOptions<HistoryBackfillOptions>()
    .Bind(builder.Configuration.GetSection(HistoryBackfillOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHostedService<HistoryBackfillWorker>();

var host = builder.Build();
await host.RunAsync();
