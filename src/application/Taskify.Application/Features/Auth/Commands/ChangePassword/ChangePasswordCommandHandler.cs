using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Contracts;
using Taskify.Application.Helpers;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommand>
{
    private readonly UserManager<User> _userManager;
    private readonly AuthHelpers _authHelpers;
    private readonly ILogger<ChangePasswordCommandHandler> _logger;

    public ChangePasswordCommandHandler(
        UserManager<User> userManager,
        ILogger<ChangePasswordCommandHandler> logger,
        AuthHelpers authHelpers)
    {
        _userManager = userManager;
        _logger = logger;
        _authHelpers = authHelpers;
    }

    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        Guid? userId = _authHelpers.GetCurrentUserId();
        if (userId == null)
        {
            return Result.Failure(
                [Error.Unauthorized("Auth.Unauthorized", "You are not authorized to change the password")]);
        }
        _logger.LogInformation("Processing change password request for user: {UserId}", userId);

        if (request.NewPassword != request.ConfirmPassword)
        {
            return Result.Failure(
                [Error.Validation("Auth.PasswordMismatch", "New password and confirm password do not match")]);
        }

        var user = await _userManager.FindByIdAsync(userId.ToString()!);
        if (user == null)
        {
            _logger.LogWarning("User not found for change password: {UserId}", userId);
            return Result.Failure(
                [Error.NotFound("Auth.UserNotFound", "User not found")]);
        }

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            List<Error> errors = [..result.Errors.Select(e => new Error(e.Code, e.Description, ErrorType.Validation))];
            _logger.LogWarning("Change password failed for user: {UserId}. Errors: {Errors}", userId, errors);
            return Result.Failure(errors);
        }

        _logger.LogInformation("Password changed successfully for user: {UserId}", userId);
        return Result.Success();
    }
}
