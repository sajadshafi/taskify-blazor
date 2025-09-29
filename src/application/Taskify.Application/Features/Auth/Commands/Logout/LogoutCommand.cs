using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string UserId) : ICommand;
