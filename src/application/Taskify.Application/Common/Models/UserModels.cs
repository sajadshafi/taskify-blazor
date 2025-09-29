namespace Taskify.Application.Common.Models;

public record CreateUserRequest(
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    string? PhoneNumber = null);

public record UpdateUserRequest(
    string FirstName,
    string LastName,
    string? PhoneNumber = null);

public record GetUserResponse(
    Guid Id,
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    bool IsActive,
    string Role,
    DateTime CreatedAt);

public record CreateUserResponse(Guid Id);

public record UpdateUserResponse(bool Success);
