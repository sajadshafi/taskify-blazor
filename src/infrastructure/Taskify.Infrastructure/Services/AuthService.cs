using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Common.Models;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Infrastructure.Services;

public class AuthService : IAuthService
{
  private readonly UserManager<User> _userManager;
  private readonly SignInManager<User> _signInManager;
  private readonly IJwtService _jwtService;
  private readonly ILogger<AuthService> _logger;

  public AuthService(
      UserManager<User> userManager,
      SignInManager<User> signInManager,
      IJwtService jwtService,
      ILogger<AuthService> logger)
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _jwtService = jwtService;
    _logger = logger;
  }

  public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
  {
    try
    {
      var user = await _userManager.FindByEmailAsync(request.Email);
      if (user == null)
      {
        _logger.LogWarning("Login attempt with non-existent email: {Email}", request.Email);
        return Result.Failure<AuthResponse>(Error.Unauthorized("Auth.InvalidCredentials", "Invalid Credentials", "Invalid email or password"));
      }

      if (!user.IsActive)
      {
        _logger.LogWarning("Login attempt with inactive user: {Email}", request.Email);
        return Result.Failure<AuthResponse>(Error.Unauthorized("Auth.UserInactive", "User Inactive", "User account is inactive"));
      }

      var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
      if (!result.Succeeded)
      {
        _logger.LogWarning("Failed login attempt for email: {Email}", request.Email);

        if (result.IsLockedOut)
        {
          return Result.Failure<AuthResponse>(Error.Unauthorized("Auth.AccountLocked", "Account Locked", "Account is temporarily locked"));
        }

        return Result.Failure<AuthResponse>(Error.Unauthorized("Auth.InvalidCredentials", "Invalid Credentials", "Invalid email or password"));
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
      _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
      return Result.Failure<AuthResponse>(Error.ServerError("Auth.LoginError", "Login Error", "An error occurred during login"));
    }
  }

  public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
  {
    try
    {
      if (request.Password != request.ConfirmPassword)
      {
        return Result.Failure<AuthResponse>(Error.Validation("Auth.PasswordMismatch", "Password Mismatch", "Password and confirm password do not match"));
      }

      var existingUser = await _userManager.FindByEmailAsync(request.Email);
      if (existingUser != null)
      {
        return Result.Failure<AuthResponse>(Error.Conflict("Auth.EmailTaken", "Email Taken", "Email is already registered"));
      }

      existingUser = await _userManager.FindByNameAsync(request.UserName);
      if (existingUser != null)
      {
        return Result.Failure<AuthResponse>(Error.Conflict("Auth.UserNameTaken", "Username Taken", "Username is already taken"));
      }

      var user = new User(
          request.UserName,
          request.Email,
          request.FirstName,
          request.LastName,
          UserRoleType.Member, // Default role for new registrations
          request.PhoneNumber);

      var result = await _userManager.CreateAsync(user, request.Password);
      if (!result.Succeeded)
      {
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        _logger.LogWarning("User registration failed for email: {Email}. Errors: {Errors}", request.Email, errors);
        return Result.Failure<AuthResponse>(Error.Validation("Auth.RegistrationFailed", "Registration Failed", errors));
      }

      var token = _jwtService.GenerateAccessToken(user.Id, user.Email!, user.UserName!, user.Role.ToString());
      var refreshToken = _jwtService.GenerateRefreshToken();

      var userDto = MapToUserDto(user);
      var authResponse = new AuthResponse(token, refreshToken, DateTime.UtcNow.AddHours(1), userDto);

      _logger.LogInformation("User registered successfully: {Email}", request.Email);
      return Result.Success(authResponse);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during registration for email: {Email}", request.Email);
      return Result.Failure<AuthResponse>(Error.ServerError("Auth.RegistrationError", "Registration Error", "An error occurred during registration"));
    }
  }

  public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
  {
    try
    {
      var userId = _jwtService.GetUserIdFromToken(request.Token);
      if (userId == null)
      {
        return Result.Failure<AuthResponse>(Error.Unauthorized("Auth.InvalidToken", "Invalid Token", "Invalid or expired token"));
      }

      var user = await _userManager.FindByIdAsync(userId.ToString()!);
      if (user == null || !user.IsActive)
      {
        return Result.Failure<AuthResponse>(Error.Unauthorized("Auth.UserNotFound", "User Not Found", "User not found or inactive"));
      }

      var token = _jwtService.GenerateAccessToken(user.Id, user.Email!, user.UserName!, user.Role.ToString());
      var refreshToken = _jwtService.GenerateRefreshToken();

      var userDto = MapToUserDto(user);
      var authResponse = new AuthResponse(token, refreshToken, DateTime.UtcNow.AddHours(1), userDto);

      return Result.Success(authResponse);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during token refresh");
      return Result.Failure<AuthResponse>(Error.ServerError("Auth.RefreshError", "Refresh Error", "An error occurred during token refresh"));
    }
  }

  public async Task<Result> LogoutAsync(string userId, CancellationToken cancellationToken = default)
  {
    try
    {
      await _signInManager.SignOutAsync();
      _logger.LogInformation("User logged out: {UserId}", userId);
      return Result.Success();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during logout for user: {UserId}", userId);
      return Result.Failure(Error.ServerError("Auth.LogoutError", "Logout Error", "An error occurred during logout"));
    }
  }

  public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
  {
    try
    {
      if (request.NewPassword != request.ConfirmPassword)
      {
        return Result.Failure(Error.Validation("Auth.PasswordMismatch", "Password Mismatch", "New password and confirm password do not match"));
      }

      var user = await _userManager.FindByIdAsync(userId);
      if (user == null)
      {
        return Result.Failure(Error.NotFound("Auth.UserNotFound", "User Not Found", "User not found"));
      }

      var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
      if (!result.Succeeded)
      {
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        return Result.Failure(Error.Validation("Auth.ChangePasswordFailed", "Change Password Failed", errors));
      }

      _logger.LogInformation("Password changed successfully for user: {UserId}", userId);
      return Result.Success();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password change for user: {UserId}", userId);
      return Result.Failure(Error.ServerError("Auth.ChangePasswordError", "Change Password Error", "An error occurred during password change"));
    }
  }

  public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
  {
    try
    {
      var user = await _userManager.FindByEmailAsync(request.Email);
      if (user == null)
      {
        // For security reasons, don't reveal that user doesn't exist
        _logger.LogInformation("Password reset requested for non-existent email: {Email}", request.Email);
        return Result.Success();
      }

      var token = await _userManager.GeneratePasswordResetTokenAsync(user);

      // TODO: Send email with reset token
      // For now, just log it (in production, you'd send an email)
      _logger.LogInformation("Password reset token generated for user: {Email}. Token: {Token}", request.Email, token);

      return Result.Success();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password reset request for email: {Email}", request.Email);
      return Result.Failure(Error.ServerError("Auth.ForgotPasswordError", "Forgot Password Error", "An error occurred during password reset request"));
    }
  }

  public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
  {
    try
    {
      if (request.NewPassword != request.ConfirmPassword)
      {
        return Result.Failure(Error.Validation("Auth.PasswordMismatch", "Password Mismatch", "New password and confirm password do not match"));
      }

      var user = await _userManager.FindByEmailAsync(request.Email);
      if (user == null)
      {
        return Result.Failure(Error.NotFound("Auth.UserNotFound", "User Not Found", "User not found"));
      }

      var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
      if (!result.Succeeded)
      {
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        return Result.Failure(Error.Validation("Auth.ResetPasswordFailed", "Reset Password Failed", errors));
      }

      _logger.LogInformation("Password reset successfully for user: {Email}", request.Email);
      return Result.Success();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password reset for email: {Email}", request.Email);
      return Result.Failure(Error.ServerError("Auth.ResetPasswordError", "Reset Password Error", "An error occurred during password reset"));
    }
  }

  public async Task<Result<UserDto>> GetCurrentUserAsync(string userId, CancellationToken cancellationToken = default)
  {
    try
    {
      var user = await _userManager.FindByIdAsync(userId);
      if (user == null)
      {
        return Result.Failure<UserDto>(Error.NotFound("Auth.UserNotFound", "User Not Found", "User not found"));
      }

      var userDto = MapToUserDto(user);
      return Result.Success(userDto);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error retrieving current user: {UserId}", userId);
      return Result.Failure<UserDto>(Error.ServerError("Auth.GetUserError", "Get User Error", "An error occurred while retrieving user information"));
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
