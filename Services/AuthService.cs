namespace hotel.Services;

public class AuthService
{
    public bool IsLoggedIn { get; private set; }
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";

    public event Action? OnChange;

    public void SignIn(string name, string email)
    {
        UserName = name;
        UserEmail = email;
        IsLoggedIn = true;
        OnChange?.Invoke();
    }

    public void SignOut()
    {
        UserName = "";
        UserEmail = "";
        IsLoggedIn = false;
        OnChange?.Invoke();
    }
}
