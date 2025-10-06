using Taskify.Web.Models;

namespace Taskify.Web.Services;

public interface IAuthApiService
{
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
    Task<Result> LogoutAsync();
    Task<Result<UserDto>> GetCurrentUserAsync();
    Task<Result> ChangePasswordAsync(ChangePasswordRequest request);
}