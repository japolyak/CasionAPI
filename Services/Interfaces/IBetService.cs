using CasinoApi.Models;

namespace CasinoApi.Services.Interfaces;

public interface IBetService
{
    /// <summary>Places a bet for a given user.</summary>
    /// <exception cref="BetValidationException">Amount is not positive, game is unknown, or the hourly limit is hit.</exception>
    Bet PlaceBet(string username, BetRequest request);

    /// <summary>Returns all bets for a given user.</summary>
    IEnumerable<Bet> GetBetsForUser(string username);

    /// <summary>Returns all bets placed on a specific game.</summary>
    IEnumerable<Bet> GetBetsForGame(int gameId);
}
