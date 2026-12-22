using CurrencyQuotes.Api.ErrorHandling;
using CurrencyQuotes.Api.HealthChecks;
using CurrencyQuotes.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiProblemDetails();
builder.Services.AddOpenApi();
builder.Services
    .AddPostgres(builder.Configuration)
    .AddMongo(builder.Configuration)
    .AddRedis(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// The documentation is public on purpose: it is one of the deliverables of the project.
app.MapOpenApi();
app.MapScalarApiReference();
app.MapHealthEndpoints();

await app.RunAsync();
