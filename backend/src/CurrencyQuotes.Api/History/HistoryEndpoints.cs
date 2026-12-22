using CurrencyQuotes.Application.History;
using CurrencyQuotes.Domain.Currencies;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CurrencyQuotes.Api.History;

public static class HistoryEndpoints
{
    public static void MapHistoryEndpoints(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/api/quotes/{currencyCode}/history", GetHistoryAsync)
            .WithTags("History")
            .WithSummary("Returns the history of a currency. Periods: 24h, 7d, 30d (default) and 90d.")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<QuoteHistoryResponse>, ProblemHttpResult>> GetHistoryAsync(
        string currencyCode,
        GetQuoteHistoryUseCase useCase,
        CancellationToken cancellationToken,
        string period = HistoryPeriod.DefaultCode)
    {
        var currency = SupportedCurrencies.Find(currencyCode);
        if (currency is null)
        {
            return Problem(StatusCodes.Status404NotFound, "currency_not_found", "The currency is not supported.");
        }

        var historyPeriod = HistoryPeriod.Find(period);
        if (historyPeriod is null)
        {
            return Problem(StatusCodes.Status400BadRequest, "invalid_period", "The period is not supported.");
        }

        return TypedResults.Ok(await useCase.GetAsync(currency.Code, historyPeriod, cancellationToken));
    }

    private static ProblemHttpResult Problem(int statusCode, string code, string title) => TypedResults.Problem(
        statusCode: statusCode,
        title: title,
        extensions: new Dictionary<string, object?> { ["code"] = code });
}
