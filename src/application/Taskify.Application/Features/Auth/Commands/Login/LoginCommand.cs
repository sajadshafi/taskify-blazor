using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password) : ICommand<AuthResponse>;
