using Egirsafe.Models;

namespace Egirsafe.Services;

public class AuthService : IAuthService
{
    private User? _currentUser;

    public bool IsLoggedIn => _currentUser != null;

    public AuthService()
    {
        _currentUser = MockDataService.GetMockUser();
    }

    public Task<User?> GetCurrentUser()
        => Task.FromResult(_currentUser);

    public Task<bool> Login(string email, string password)
    {
        _currentUser = MockDataService.GetMockUser();
        _currentUser.Email = email;
        return Task.FromResult(true);
    }

    public Task Logout()
    {
        _currentUser = null;
        return Task.CompletedTask;
    }
}
