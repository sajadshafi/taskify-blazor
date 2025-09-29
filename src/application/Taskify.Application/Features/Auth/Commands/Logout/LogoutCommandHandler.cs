using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : ICommandHandler<LogoutCommand>
{
  private readonly SignInManager<User> _signInManager;
  private readonly ILogger<LogoutCommandHandler> _logger;

  public LogoutCommandHandler(
      SignInManager<User> signInManager,
      ILogger<LogoutCommandHandler> logger)
  {
    _signInManager = signInManager;
    _logger = logger;
  }

  public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Processing logout request for user: {UserId}", request.UserId);

      await _signInManager.SignOutAsync();

      _logger.LogInformation("User logged out successfully: {UserId}", request.UserId);
      return Result.Success();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during logout for user: {UserId}", request.UserId);
      return Result.Failure(
          Error.ServerError("Auth.LogoutError", "Logout Error", "An error occurred during logout"));
    }
  }
}
