using CurrencyQuotes.Api.ErrorHandling;
using CurrencyQuotes.Api.HealthChecks;
using CurrencyQuotes.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiProblemDetails();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapHealthEndpoints();

await app.RunAsync();
