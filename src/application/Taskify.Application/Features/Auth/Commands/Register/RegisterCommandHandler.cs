using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : ICommandHandler<RegisterCommand, AuthResponse>
{
  private readonly UserManager<User> _userManager;
  private readonly IJwtService _jwtService;
  private readonly ILogger<RegisterCommandHandler> _logger;

  public RegisterCommandHandler(
      UserManager<User> userManager,
      IJwtService jwtService,
      ILogger<RegisterCommandHandler> logger)
  {
    _userManager = userManager;
    _jwtService = jwtService;
    _logger = logger;
  }

  public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Processing registration request for email: {Email}", request.Email);

      if (request.Password != request.ConfirmPassword)
      {
        return Result.Failure<AuthResponse>(
            Error.Validation("Auth.PasswordMismatch", "Password Mismatch", "Password and confirm password do not match"));
      }

      var existingUser = await _userManager.FindByEmailAsync(request.Email);
      if (existingUser != null)
      {
        return Result.Failure<AuthResponse>(
            Error.Conflict("Auth.EmailTaken", "Email Taken", "Email is already registered"));
      }

      existingUser = await _userManager.FindByNameAsync(request.UserName);
      if (existingUser != null)
      {
        return Result.Failure<AuthResponse>(
            Error.Conflict("Auth.UserNameTaken", "Username Taken", "Username is already taken"));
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
        return Result.Failure<AuthResponse>(
            Error.Validation("Auth.RegistrationFailed", "Registration Failed", errors));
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
      _logger.LogError(ex, "Error occurred during registration for email: {Email}", request.Email);
      return Result.Failure<AuthResponse>(
          Error.ServerError("Auth.RegistrationError", "Registration Error", "An error occurred during registration"));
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
