using CurrencyQuotes.Api.ErrorHandling;
using CurrencyQuotes.Application.Quotes;
using CurrencyQuotes.Domain.Currencies;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CurrencyQuotes.Api.Quotes;

public static class QuoteEndpoints
{
    private const string QuotesUnavailableCode = "quotes_unavailable";

    public static void MapQuoteEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api").WithTags("Quotes");

        group.MapGet("/currencies", () => SupportedCurrencies.All)
            .WithSummary("Lists the supported currencies.");

        group.MapGet("/quotes", GetLatestQuotesAsync)
            .WithSummary("Returns the latest quotes in Brazilian reais.")
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<Results<Ok<QuoteSnapshotResponse>, ProblemHttpResult>> GetLatestQuotesAsync(
        GetLatestQuotesUseCase useCase,
        CancellationToken cancellationToken)
    {
        var snapshot = await useCase.GetAsync(cancellationToken);

        return snapshot is null
            ? ApiProblems.Create(
                StatusCodes.Status503ServiceUnavailable, QuotesUnavailableCode, "Quotes are not available yet.")
            : TypedResults.Ok(snapshot);
    }
}
