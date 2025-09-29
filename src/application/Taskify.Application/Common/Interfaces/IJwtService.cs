namespace Taskify.Application.Common.Interfaces;

public interface IJwtService
{
  string GenerateAccessToken(Guid userId, string email, string userName, string role);
  string GenerateRefreshToken();
  Task<bool> ValidateTokenAsync(string token);
  Guid? GetUserIdFromToken(string token);
}
