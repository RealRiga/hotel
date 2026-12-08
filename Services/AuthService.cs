using System.Net.Http.Headers;
using System.Net.Http.Json;
using hotel.Models;

namespace hotel.Services;

public class AuthService(HttpClient http, ApiFeedbackService feedback)
{
    public bool IsLoggedIn { get; private set; }
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public string UserRole { get; private set; } = "";
    public bool IsAdmin => IsLoggedIn && string.Equals(UserRole, "Admin", StringComparison.OrdinalIgnoreCase);
    public string? Token { get; private set; }

    public event Action? OnChange;

    public async Task<string?> RegisterAsync(string name, string email, string password)
    {
        feedback.BeginRequest();
        try
        {
            var response = await http.PostAsJsonAsync("api/auth/register",
                new RegisterRequestDto(name, email, password));
            if (!response.IsSuccessStatusCode)
            {
                var error = await GetErrorAsync(response);
                feedback.ShowError(error);
                return error;
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result is null)
            {
                feedback.ShowError("The registration response was invalid.");
                return "The registration response was invalid.";
            }

            SignIn(result);
            feedback.ShowSuccess("Your account was created successfully.");
            return null;
        }
        catch (HttpRequestException)
        {
            const string error = "Could not connect to the account service.";
            feedback.ShowError(error);
            return error;
        }
        finally
        {
            feedback.EndRequest();
        }
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        feedback.BeginRequest();
        try
        {
            var response = await http.PostAsJsonAsync("api/auth/login",
                new LoginRequestDto(email, password));
            if (!response.IsSuccessStatusCode)
            {
                var error = await GetErrorAsync(response);
                feedback.ShowError(error);
                return error;
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result is null)
            {
                feedback.ShowError("The login response was invalid.");
                return "The login response was invalid.";
            }

            SignIn(result);
            feedback.ShowSuccess($"Welcome back, {result.User.Name}.");
            return null;
        }
        catch (HttpRequestException)
        {
            const string error = "Could not connect to the account service.";
            feedback.ShowError(error);
            return error;
        }
        finally
        {
            feedback.EndRequest();
        }
    }

    private void SignIn(AuthResponseDto result)
    {
        Token = result.Token;
        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.Token);
        UserName = result.User.Name;
        UserEmail = result.User.Email;
        UserRole = result.User.Role;
        IsLoggedIn = true;
        OnChange?.Invoke();
    }

    public void SignOut()
    {
        Token = null;
        http.DefaultRequestHeaders.Authorization = null;
        UserName = "";
        UserEmail = "";
        UserRole = "";
        IsLoggedIn = false;
        OnChange?.Invoke();
    }

    private static async Task<string> GetErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetailsDto>();
            if (!string.IsNullOrWhiteSpace(problem?.Detail))
                return problem.Detail;
        }
        catch
        {
        }

        var body = await response.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(body))
            return body;

        return $"Request failed ({(int)response.StatusCode}).";
    }

    private sealed record ProblemDetailsDto(string? Detail);
}
