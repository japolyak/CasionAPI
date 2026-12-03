using CasinoApi.Models;

namespace CasinoApi.Services.Interfaces;

public interface IGameService
{
    /// <summary>Returns all available games.</summary>
    IEnumerable<Game> GetAll();

    /// <summary>Returns true if the game exists.</summary>
    bool Exists(int gameId);
}
