using Egirsafe.Models;

namespace Egirsafe.Services;

public interface IAuthService
{
    Task<User?> GetCurrentUser();
    Task<bool> Login(string email, string password);
    Task Logout();
    bool IsLoggedIn { get; }
}
