using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommand : IRequest<Result>
{
  public string Email { get; set; } = string.Empty;
}

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
{
  private readonly UserManager<User> _userManager;
  private readonly ILogger<ForgotPasswordCommandHandler> _logger;

  public ForgotPasswordCommandHandler(UserManager<User> userManager, ILogger<ForgotPasswordCommandHandler> logger)
  {
    _userManager = userManager;
    _logger = logger;
  }

  public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
  {
    try
    {
      if (string.IsNullOrWhiteSpace(request.Email))
      {
        return Result.Failure(new Error("ForgotPassword.EmailRequired", "Email Required", "Email is required", ErrorType.Validation));
      }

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
}
