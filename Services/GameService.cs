using CasinoApi.MockData;
using CasinoApi.Models;
using CasinoApi.Services.Interfaces;

namespace CasinoApi.Services;

public class GameService : IGameService
{
    public IEnumerable<Game> GetAll() => CasinoData.Games.AsReadOnly();

    public bool Exists(int gameId) => CasinoData.Games.Any(g => g.Id == gameId);
}
