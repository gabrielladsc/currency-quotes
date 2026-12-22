using CurrencyQuotes.Api.Authentication;
using CurrencyQuotes.Api.ErrorHandling;
using CurrencyQuotes.Api.Favorites;
using CurrencyQuotes.Api.HealthChecks;
using CurrencyQuotes.Api.History;
using CurrencyQuotes.Api.Migration;
using CurrencyQuotes.Api.OpenApi;
using CurrencyQuotes.Api.Quotes;
using CurrencyQuotes.Api.Realtime;
using CurrencyQuotes.Application;
using CurrencyQuotes.Infrastructure;
using CurrencyQuotes.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiProblemDetails();
builder.Services.AddOpenApi(options => options.AddBearerSecurity());
builder.Services.AddJwtAuthentication();
builder.Services.AddQuoteRealtime();
builder.Services.AddDatabaseMigration();
builder.Services
    .AddPostgres(builder.Configuration)
    .AddMongo(builder.Configuration)
    .AddRedis(builder.Configuration)
    .AddSecurity(builder.Configuration)
    .AddUserAccounts()
    .AddQuoteQueries();

var app = builder.Build();

if (args.Contains(DatabaseMigration.CommandLineSwitch))
{
    await app.MigrateDatabasesAsync(app.Lifetime.ApplicationStopping);
    return;
}

app.UseExceptionHandler();
app.UseStatusCodePages();

// The documentation is public on purpose: it is one of the deliverables of the project.
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Currency Quotes API v1"));
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthEndpoints();
app.MapQuoteEndpoints();
app.MapHistoryEndpoints();
app.MapQuotesHub();
app.MapAuthEndpoints();
app.MapFavoriteEndpoints();

await app.RunAsync();
