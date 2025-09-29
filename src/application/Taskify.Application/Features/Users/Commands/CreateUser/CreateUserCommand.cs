using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    string? PhoneNumber = null) : ICommand<CreateUserResponse>;
