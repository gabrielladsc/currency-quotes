using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyQuotes.Api.ErrorHandling;

/// <summary>Error responses with the stable code that clients translate.</summary>
public static class ApiProblems
{
    public static ProblemHttpResult Create(int statusCode, string code, string title) => TypedResults.Problem(
        statusCode: statusCode,
        title: title,
        extensions: new Dictionary<string, object?> { ["code"] = code });

    public static ProblemHttpResult ValidationFailed(IDictionary<string, string[]> errors) =>
        TypedResults.Problem(new HttpValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Extensions = { ["code"] = "validation_failed" },
        });
}
