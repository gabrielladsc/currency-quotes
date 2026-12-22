namespace CurrencyQuotes.Api.ErrorHandling;

public static class ProblemDetailsExtensions
{
    private const string CodeKey = "code";

    /// <summary>Every error response carries a stable code that clients can translate.</summary>
    public static IServiceCollection AddApiProblemDetails(this IServiceCollection services) =>
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Extensions.TryAdd(CodeKey, GetDefaultCode(context.ProblemDetails.Status)));

    private static string GetDefaultCode(int? statusCode) => statusCode switch
    {
        StatusCodes.Status401Unauthorized => "unauthorized",
        StatusCodes.Status404NotFound => "not_found",
        >= StatusCodes.Status500InternalServerError => "unexpected_error",
        _ => "request_failed",
    };
}
