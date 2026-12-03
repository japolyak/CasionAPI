using CasinoApi.Models;
using CasinoApi.Services.Interfaces;

namespace CasinoApi.Services;

public class BetService : IBetService
{
    /// <summary>A user may place only one bet per game within this window.</summary>
    public static readonly TimeSpan BetCooldown = TimeSpan.FromHours(1);

    private static readonly List<Bet> _bets = new();

    private static readonly object _sync = new();

    private readonly IGameService _games;
    private readonly TimeProvider _time;

    public BetService(IGameService games, TimeProvider time)
    {
        _games = games;
        _time = time;
    }

    public Bet PlaceBet(string username, BetRequest request)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(request);

        if (request.Amount <= 0)
            throw new BetValidationException(ErrorCodes.InvalidAmount, "Bet amount must be positive.");

        if (!_games.Exists(request.GameId))
            throw new BetValidationException(ErrorCodes.GameNotFound, "Game does not exist.");

        var now = _time.GetUtcNow();

        lock (_sync)
        {
            var hasRecentBet = _bets.Any(b =>
                b.Username == username &&
                b.GameId == request.GameId &&
                now - b.PlacedAt < BetCooldown);

            if (hasRecentBet)
                throw new BetValidationException(ErrorCodes.BetLimitExceeded,
                    "Only one bet per game per hour is allowed.");

            var bet = new Bet(_bets.Count + 1, username, request.GameId, request.Amount, now);
            _bets.Add(bet);
            return bet;
        }
    }

    public IEnumerable<Bet> GetBetsForUser(string username)
    {
        lock (_sync)
        {
            return _bets.Where(b => b.Username == username).ToList();
        }
    }

    public IEnumerable<Bet> GetBetsForGame(int gameId)
    {
        lock (_sync)
        {
            return _bets.Where(b => b.GameId == gameId).ToList();
        }
    }
}
