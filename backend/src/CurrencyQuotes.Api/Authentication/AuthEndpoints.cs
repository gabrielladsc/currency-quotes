using CurrencyQuotes.Api.ErrorHandling;
using CurrencyQuotes.Application.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CurrencyQuotes.Api.Authentication;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/register", RegisterAsync)
            .WithSummary("Creates an account and signs it in.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/login", SignInAsync)
            .WithSummary("Signs in with email and password.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<Ok<SessionResponse>, ProblemHttpResult>> SignInAsync(
        SignInRequest request, SignInUseCase useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.SignInAsync(request, cancellationToken);

        if (result.ValidationErrors is not null)
        {
            return ApiProblems.ValidationFailed(result.ValidationErrors);
        }

        return result.Session is null
            ? ApiProblems.Create(StatusCodes.Status401Unauthorized, "invalid_credentials", "Email or password is incorrect.")
            : TypedResults.Ok(result.Session);
    }

    private static async Task<Results<Created<SessionResponse>, ProblemHttpResult>> RegisterAsync(
        RegisterUserRequest request, RegisterUserUseCase useCase, CancellationToken cancellationToken)
    {
        var result = await useCase.RegisterAsync(request, cancellationToken);

        if (result.ValidationErrors is not null)
        {
            return ApiProblems.ValidationFailed(result.ValidationErrors);
        }

        return result.IsEmailTaken
            ? ApiProblems.Create(StatusCodes.Status409Conflict, "email_already_registered", "The email is already registered.")
            : TypedResults.Created((string?)null, result.Session);
    }
}
