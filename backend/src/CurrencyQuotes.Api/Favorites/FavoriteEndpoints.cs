using System.Security.Claims;
using CurrencyQuotes.Api.ErrorHandling;
using CurrencyQuotes.Application.Favorites;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CurrencyQuotes.Api.Favorites;

public static class FavoriteEndpoints
{
    public static void MapFavoriteEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/me/favorites")
            .WithTags("Favorites")
            .RequireAuthorization()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/", GetAsync).WithSummary("Lists the favorite currencies of the signed-in user.");
        group.MapPut("/{currencyCode}", AddAsync)
            .WithSummary("Marks a currency as favorite.")
            .ProducesProblem(StatusCodes.Status404NotFound);
        group.MapDelete("/{currencyCode}", RemoveAsync).WithSummary("Removes a favorite currency.");
    }

    private static async Task<Ok<IReadOnlyList<string>>> GetAsync(
        ClaimsPrincipal user, FavoriteCurrenciesUseCase useCase, CancellationToken cancellationToken) =>
        TypedResults.Ok(await useCase.GetAsync(GetUserId(user), cancellationToken));

    private static async Task<Results<NoContent, ProblemHttpResult>> AddAsync(
        string currencyCode,
        ClaimsPrincipal user,
        FavoriteCurrenciesUseCase useCase,
        CancellationToken cancellationToken) =>
        await useCase.TryAddAsync(GetUserId(user), currencyCode, cancellationToken)
            ? TypedResults.NoContent()
            : ApiProblems.Create(StatusCodes.Status404NotFound, "currency_not_found", "The currency is not supported.");

    private static async Task<NoContent> RemoveAsync(
        string currencyCode,
        ClaimsPrincipal user,
        FavoriteCurrenciesUseCase useCase,
        CancellationToken cancellationToken)
    {
        await useCase.RemoveAsync(GetUserId(user), currencyCode, cancellationToken);
        return TypedResults.NoContent();
    }

    // The token was validated, so the subject is the id this application wrote.
    private static Guid GetUserId(ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
}
