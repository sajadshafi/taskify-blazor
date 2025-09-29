using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : ICommandHandler<LoginCommand, AuthResponse>
{
  private readonly UserManager<User> _userManager;
  private readonly SignInManager<User> _signInManager;
  private readonly IJwtService _jwtService;
  private readonly ILogger<LoginCommandHandler> _logger;

  public LoginCommandHandler(
      UserManager<User> userManager,
      SignInManager<User> signInManager,
      IJwtService jwtService,
      ILogger<LoginCommandHandler> logger)
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _jwtService = jwtService;
    _logger = logger;
  }

  public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Processing login request for email: {Email}", request.Email);

      var user = await _userManager.FindByEmailAsync(request.Email);
      if (user == null)
      {
        _logger.LogWarning("Login attempt with non-existent email: {Email}", request.Email);
        return Result.Failure<AuthResponse>(
            Error.Unauthorized("Auth.InvalidCredentials", "Invalid Credentials", "Invalid email or password"));
      }

      if (!user.IsActive)
      {
        _logger.LogWarning("Login attempt with inactive user: {Email}", request.Email);
        return Result.Failure<AuthResponse>(
            Error.Unauthorized("Auth.UserInactive", "User Inactive", "User account is inactive"));
      }

      var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
      if (!result.Succeeded)
      {
        _logger.LogWarning("Failed login attempt for email: {Email}", request.Email);

        if (result.IsLockedOut)
        {
          return Result.Failure<AuthResponse>(
              Error.Unauthorized("Auth.AccountLocked", "Account Locked", "Account is temporarily locked"));
        }

        return Result.Failure<AuthResponse>(
            Error.Unauthorized("Auth.InvalidCredentials", "Invalid Credentials", "Invalid email or password"));
      }

      var token = _jwtService.GenerateAccessToken(user.Id, user.Email!, user.UserName!, user.Role.ToString());
      var refreshToken = _jwtService.GenerateRefreshToken();

      var userDto = MapToUserDto(user);
      var authResponse = new AuthResponse(token, refreshToken, DateTime.UtcNow.AddHours(1), userDto);

      _logger.LogInformation("User logged in successfully: {Email}", request.Email);
      return Result.Success(authResponse);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error occurred during login for email: {Email}", request.Email);
      return Result.Failure<AuthResponse>(
          Error.ServerError("Auth.LoginError", "Login Error", "An error occurred during login"));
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
