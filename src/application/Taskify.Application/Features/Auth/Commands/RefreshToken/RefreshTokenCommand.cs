using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(
    string Token,
    string RefreshToken) : ICommand<AuthResponse>;
