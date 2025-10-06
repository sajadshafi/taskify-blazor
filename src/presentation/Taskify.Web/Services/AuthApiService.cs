using System.Net.Http.Json;
using System.Text.Json;
using Taskify.Web.Models;

namespace Taskify.Web.Services;

public class AuthApiService : IAuthApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public AuthApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request, _jsonOptions);
            
            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
                return authResponse != null 
                    ? Result.Success(authResponse)
                    : Result.Failure<AuthResponse>(Error.ServerError("Auth.InvalidResponse", "Invalid Response", "Invalid response from server"));
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            var errorMessage = TryParseErrorMessage(errorContent) ?? "Login failed";
            
            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => Result.Failure<AuthResponse>(Error.Validation("Auth.InvalidCredentials", "Invalid Credentials", errorMessage)),
                System.Net.HttpStatusCode.BadRequest => Result.Failure<AuthResponse>(Error.Validation("Auth.ValidationError", "Validation Error", errorMessage)),
                _ => Result.Failure<AuthResponse>(Error.ServerError("Auth.LoginFailed", "Login Failed", errorMessage))
            };
        }
        catch (HttpRequestException)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.NetworkError", "Network Error", "Network error occurred. Please check your connection."));
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.Timeout", "Request Timeout", "Request timed out. Please try again."));
        }
        catch (Exception)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.UnexpectedError", "Unexpected Error", "An unexpected error occurred."));
        }
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request, _jsonOptions);
            
            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
                return authResponse != null 
                    ? Result.Success(authResponse)
                    : Result.Failure<AuthResponse>(Error.ServerError("Auth.InvalidResponse", "Invalid Response", "Invalid response from server"));
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            var errorMessage = TryParseErrorMessage(errorContent) ?? "Registration failed";
            
            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Conflict => Result.Failure<AuthResponse>(Error.Conflict("Auth.UserExists", "User Exists", errorMessage)),
                System.Net.HttpStatusCode.BadRequest => Result.Failure<AuthResponse>(Error.Validation("Auth.ValidationError", "Validation Error", errorMessage)),
                _ => Result.Failure<AuthResponse>(Error.ServerError("Auth.RegisterFailed", "Registration Failed", errorMessage))
            };
        }
        catch (HttpRequestException)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.NetworkError", "Network Error", "Network error occurred. Please check your connection."));
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.Timeout", "Request Timeout", "Request timed out. Please try again."));
        }
        catch (Exception)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.UnexpectedError", "Unexpected Error", "An unexpected error occurred."));
        }
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/refresh", request, _jsonOptions);
            
            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
                return authResponse != null 
                    ? Result.Success(authResponse)
                    : Result.Failure<AuthResponse>(Error.ServerError("Auth.InvalidResponse", "Invalid Response", "Invalid response from server"));
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            var errorMessage = TryParseErrorMessage(errorContent) ?? "Token refresh failed";
            
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.RefreshFailed", "Token Refresh Failed", errorMessage));
        }
        catch (Exception)
        {
            return Result.Failure<AuthResponse>(Error.ServerError("Auth.UnexpectedError", "Unexpected Error", "An unexpected error occurred."));
        }
    }

    public async Task<Result> LogoutAsync()
    {
        try
        {
            var response = await _httpClient.PostAsync("api/auth/logout", null);
            
            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            var errorMessage = TryParseErrorMessage(errorContent) ?? "Logout failed";
            
            return Result.Failure(Error.ServerError("Auth.LogoutFailed", "Logout Failed", errorMessage));
        }
        catch (Exception)
        {
            return Result.Failure(Error.ServerError("Auth.UnexpectedError", "Unexpected Error", "An unexpected error occurred."));
        }
    }

    public async Task<Result<UserDto>> GetCurrentUserAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/auth/me");
            
            if (response.IsSuccessStatusCode)
            {
                var user = await response.Content.ReadFromJsonAsync<UserDto>(_jsonOptions);
                return user != null 
                    ? Result.Success(user)
                    : Result.Failure<UserDto>(Error.ServerError("Auth.InvalidResponse", "Invalid Response", "Invalid response from server"));
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            var errorMessage = TryParseErrorMessage(errorContent) ?? "Failed to get user information";
            
            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => Result.Failure<UserDto>(Error.Unauthorized("Auth.Unauthorized", "Unauthorized", "You are not authorized")),
                System.Net.HttpStatusCode.NotFound => Result.Failure<UserDto>(Error.NotFound("Auth.UserNotFound", "User Not Found", "User not found")),
                _ => Result.Failure<UserDto>(Error.ServerError("Auth.GetUserFailed", "Get User Failed", errorMessage))
            };
        }
        catch (Exception)
        {
            return Result.Failure<UserDto>(Error.ServerError("Auth.UnexpectedError", "Unexpected Error", "An unexpected error occurred."));
        }
    }

    public async Task<Result> ChangePasswordAsync(ChangePasswordRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/change-password", request, _jsonOptions);
            
            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            var errorMessage = TryParseErrorMessage(errorContent) ?? "Password change failed";
            
            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.BadRequest => Result.Failure(Error.Validation("Auth.ValidationError", "Validation Error", errorMessage)),
                System.Net.HttpStatusCode.Unauthorized => Result.Failure(Error.Unauthorized("Auth.Unauthorized", "Unauthorized", "You are not authorized")),
                _ => Result.Failure(Error.ServerError("Auth.ChangePasswordFailed", "Change Password Failed", errorMessage))
            };
        }
        catch (Exception)
        {
            return Result.Failure(Error.ServerError("Auth.UnexpectedError", "Unexpected Error", "An unexpected error occurred."));
        }
    }

    private static string? TryParseErrorMessage(string content)
    {
        try
        {
            using var document = JsonDocument.Parse(content);
            if (document.RootElement.TryGetProperty("message", out var messageProperty))
            {
                return messageProperty.GetString();
            }
        }
        catch
        {
            // Ignore parsing errors
        }
        return null;
    }
}