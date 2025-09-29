using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string Password,
    string ConfirmPassword,
    string? PhoneNumber = null) : ICommand<AuthResponse>;
