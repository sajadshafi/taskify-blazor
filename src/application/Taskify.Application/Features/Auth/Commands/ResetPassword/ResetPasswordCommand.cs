using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommand : IRequest<Result>
{
  public string Email { get; set; } = string.Empty;
  public string Token { get; set; } = string.Empty;
  public string NewPassword { get; set; } = string.Empty;
  public string ConfirmPassword { get; set; } = string.Empty;
}

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
{
  private readonly UserManager<User> _userManager;
  private readonly ILogger<ResetPasswordCommandHandler> _logger;

  public ResetPasswordCommandHandler(UserManager<User> userManager, ILogger<ResetPasswordCommandHandler> logger)
  {
    _userManager = userManager;
    _logger = logger;
  }

  public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
  {
      if (request.NewPassword != request.ConfirmPassword)
      {
        return Result.Failure([new Error("ResetPassword.PasswordMismatch", "New password and confirmation do not match", ErrorType.Validation)]);
      }

      if (string.IsNullOrWhiteSpace(request.Email) ||
          string.IsNullOrWhiteSpace(request.Token) ||
          string.IsNullOrWhiteSpace(request.NewPassword))
      {
        return Result.Failure([new Error("ResetPassword.RequiredFields", "Email, token, and new password are required", ErrorType.Validation)]);
      }

      var user = await _userManager.FindByEmailAsync(request.Email);
      if (user == null)
      {
        return Result.Failure([Error.NotFound("Auth.UserNotFound", "User not found")]);
      }

      var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
      if (!result.Succeeded)
      {
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        return Result.Failure([Error.Validation("Auth.ResetPasswordFailed", errors)]);
      }

      _logger.LogInformation("Password reset successfully for user: {Email}", request.Email);
        return Result.Success();
  }
}
