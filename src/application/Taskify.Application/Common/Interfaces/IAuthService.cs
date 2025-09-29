using Taskify.Application.Common.Models;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Common.Interfaces;

public interface IAuthService
{
  Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
  Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
  Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
  Task<Result> LogoutAsync(string userId, CancellationToken cancellationToken = default);
  Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
  Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
  Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
  Task<Result<UserDto>> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default);
}
