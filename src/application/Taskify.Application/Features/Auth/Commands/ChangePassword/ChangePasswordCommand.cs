using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Auth.Commands.ChangePassword;

public record ChangePasswordCommand(
    string UserId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword) : ICommand;
