using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, AuthResponse>
{
  private readonly UserManager<User> _userManager;
  private readonly IJwtService _jwtService;
  private readonly ILogger<RefreshTokenCommandHandler> _logger;

  public RefreshTokenCommandHandler(
      UserManager<User> userManager,
      IJwtService jwtService,
      ILogger<RefreshTokenCommandHandler> logger)
  {
    _userManager = userManager;
    _jwtService = jwtService;
    _logger = logger;
  }

  public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Processing refresh token request");

      var userId = _jwtService.GetUserIdFromToken(request.Token);
      if (userId == null)
      {
        _logger.LogWarning("Invalid token provided for refresh");
        return Result.Failure<AuthResponse>(
            Error.Unauthorized("Auth.InvalidToken", "Invalid Token", "Invalid or expired token"));
      }

      var user = await _userManager.FindByIdAsync(userId.ToString()!);
      if (user == null || !user.IsActive)
      {
        _logger.LogWarning("User not found or inactive for refresh token: {UserId}", userId);
        return Result.Failure<AuthResponse>(
            Error.Unauthorized("Auth.UserNotFound", "User Not Found", "User not found or inactive"));
      }

      var token = _jwtService.GenerateAccessToken(user.Id, user.Email!, user.UserName!, user.Role.ToString());
      var refreshToken = _jwtService.GenerateRefreshToken();

      var userDto = MapToUserDto(user);
      var authResponse = new AuthResponse(token, refreshToken, DateTime.UtcNow.AddHours(1), userDto);

      _logger.LogInformation("Token refreshed successfully for user: {UserId}", userId);
      return Result.Success(authResponse);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during token refresh");
      return Result.Failure<AuthResponse>(
          Error.ServerError("Auth.RefreshError", "Refresh Error", "An error occurred during token refresh"));
    }
  }

  private static UserDto MapToUserDto(User user)
  {
    return new UserDto(
        user.Id,
        user.UserName!,
        user.Email!,
        user.FirstName,
        user.LastName,
        user.FullName,
        user.PhoneNumber,
        user.IsActive,
        user.Role,
        user.CreatedAt);
  }
}
