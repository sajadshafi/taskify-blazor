using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommand>
{
  private readonly UserManager<User> _userManager;
  private readonly ILogger<ChangePasswordCommandHandler> _logger;

  public ChangePasswordCommandHandler(
      UserManager<User> userManager,
      ILogger<ChangePasswordCommandHandler> logger)
  {
    _userManager = userManager;
    _logger = logger;
  }

  public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Processing change password request for user: {UserId}", request.UserId);

      if (request.NewPassword != request.ConfirmPassword)
      {
        return Result.Failure(
            Error.Validation("Auth.PasswordMismatch", "Password Mismatch", "New password and confirm password do not match"));
      }

      var user = await _userManager.FindByIdAsync(request.UserId);
      if (user == null)
      {
        _logger.LogWarning("User not found for change password: {UserId}", request.UserId);
        return Result.Failure(
            Error.NotFound("Auth.UserNotFound", "User Not Found", "User not found"));
      }

      var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
      if (!result.Succeeded)
      {
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        _logger.LogWarning("Change password failed for user: {UserId}. Errors: {Errors}", request.UserId, errors);
        return Result.Failure(
            Error.Validation("Auth.ChangePasswordFailed", "Change Password Failed", errors));
      }

      _logger.LogInformation("Password changed successfully for user: {UserId}", request.UserId);
      return Result.Success();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password change for user: {UserId}", request.UserId);
      return Result.Failure(
          Error.ServerError("Auth.ChangePasswordError", "Change Password Error", "An error occurred during password change"));
    }
  }
}
