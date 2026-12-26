 namespace MalcolmCityCleaners.Services;

public class AuthService
{
    public string? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser != null;

    public void Login(string username) => CurrentUser = username;
    public void Logout() => CurrentUser = null;
}