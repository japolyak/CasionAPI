using CasinoApi.Models;

namespace CasinoApi.MockData;

public static class CasinoData
{
    public static readonly List<User> Users = new()
    {
        new("artem1", "artem1"),
        new("artem2", "artem2"),
    };

    public static readonly List<Game> Games = new()
    {
        new(1, "Roulette", "Bet on numbers and colors"),
        new(2, "Blackjack", "Beat the dealer by getting 21"),
    };
}
