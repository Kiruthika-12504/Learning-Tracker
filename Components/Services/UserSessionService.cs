namespace BlazorApp3.Services
{
    public class UserSessionService
{
    public string? CurrentUsername { get; private set; }

    public void SetUser(string username) => CurrentUsername = username;

    public bool IsLoggedIn => !string.IsNullOrEmpty(CurrentUsername);

    public void Logout() => CurrentUsername = null;
}

}
