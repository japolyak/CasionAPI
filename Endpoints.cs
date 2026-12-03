using System.Security.Claims;
using CasinoApi.Models;
using CasinoApi.Services;
using CasinoApi.Services.Interfaces;

namespace CasinoApi;

public static class Endpoints
{
    public static void RegisterEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");
        
        // Public: GET /api/games
        api.MapGet("/games", (IGameService games) => Results.Ok(games.GetAll()))
            .WithName("GetGames")
            .Produces<IEnumerable<Game>>(StatusCodes.Status200OK);

        // Authenticated: POST /api/bets
        api.MapPost("/bets", (ClaimsPrincipal principal, IBetService bets, BetRequest request) =>
            {
                if (principal.Identity?.Name is not { } username)
                    return Results.Unauthorized();

                try
                {
                    return Results.Ok(bets.PlaceBet(username, request));
                }
                catch (BetValidationException ex)
                {
                    return Results.BadRequest(new ErrorResponse(ex.Code, ex.Message));
                }
            })
            .RequireAuthorization()
            .WithName("PlaceBet")
            .Produces<Bet>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        // Authenticated: GET /api/my-bets
        api.MapGet("/my-bets", (ClaimsPrincipal principal, IBetService bets) =>
                principal.Identity?.Name is { } username
                    ? Results.Ok(bets.GetBetsForUser(username))
                    : Results.Unauthorized())
            .RequireAuthorization()
            .WithName("GetMyBets")
            .Produces<IEnumerable<Bet>>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        // Authenticated: GET /api/games/{id}/bets
        api.MapGet("/games/{id:int}/bets", (int id, IBetService bets, IGameService games) =>
                games.Exists(id)
                    ? Results.Ok(bets.GetBetsForGame(id))
                    : Results.NotFound(new ErrorResponse(ErrorCodes.GameNotFound, "Game does not exist.")))
            .RequireAuthorization()
            .WithName("GetBetsForGame")
            .Produces<IEnumerable<Bet>>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);
    }
}