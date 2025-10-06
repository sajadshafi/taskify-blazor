namespace Taskify.Web.Models;

// Enums
public enum UserRoleType
{
    SuperAdmin = 0,
    Admin = 1,
    TeamLead = 2,
    Member = 3
}

// Request/Response Models
public record LoginRequest(
    string Email,
    string Password);

public record RegisterRequest(
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string Password,
    string ConfirmPassword,
    string? PhoneNumber = null);

public record AuthResponse(
    string Token,
    string RefreshToken,
    DateTime Expires,
    UserDto User);

public record UserDto(
    Guid Id,
    string UserName,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    string? PhoneNumber,
    bool IsActive,
    UserRoleType Role,
    DateTime CreatedAt);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword);

public record ForgotPasswordRequest(
    string Email);

public record ResetPasswordRequest(
    string Email,
    string Token,
    string NewPassword,
    string ConfirmPassword);

public record RefreshTokenRequest(
    string Token,
    string RefreshToken);