using CasinoApi.MockData;
using CasinoApi.Models;
using CasinoApi.Services.Interfaces;

namespace CasinoApi.Services;

public class UserService : IUserService
{
    public User? ValidateCredentials(string username, string password) =>
        CasinoData.Users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.Ordinal) &&
            string.Equals(u.Password, password, StringComparison.Ordinal));
}
