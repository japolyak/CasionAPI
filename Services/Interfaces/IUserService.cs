using CasinoApi.Models;

namespace CasinoApi.Services.Interfaces;

public interface IUserService
{
    /// <summary>Validates a username/password pair. Returns a user if valid; otherwise null.</summary>
    User? ValidateCredentials(string username, string password);
}
