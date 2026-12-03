namespace CasinoApi.Models;

public record Bet(int Id, string Username, int GameId, decimal Amount, DateTimeOffset PlacedAt);
