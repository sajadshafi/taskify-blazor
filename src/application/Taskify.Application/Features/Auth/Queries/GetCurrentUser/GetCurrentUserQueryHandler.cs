using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, UserDto>
{
  private readonly UserManager<User> _userManager;
  private readonly ILogger<GetCurrentUserQueryHandler> _logger;

  public GetCurrentUserQueryHandler(
      UserManager<User> userManager,
      ILogger<GetCurrentUserQueryHandler> logger)
  {
    _userManager = userManager;
    _logger = logger;
  }

  public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Getting current user info for user: {UserId}", request.UserId);

      var user = await _userManager.FindByIdAsync(request.UserId);
      if (user == null)
      {
        _logger.LogWarning("User not found: {UserId}", request.UserId);
        return Result.Failure<UserDto>(
            Error.NotFound("Auth.UserNotFound", "User Not Found", "User not found"));
      }

      var userDto = MapToUserDto(user);

      _logger.LogInformation("Successfully retrieved current user info for user: {UserId}", request.UserId);
      return Result.Success(userDto);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error occurred while getting current user info for user: {UserId}", request.UserId);
      return Result.Failure<UserDto>(
          Error.ServerError("GetCurrentUser.Error", "Get Current User Error", "An error occurred while retrieving user information"));
    }
  }

  private static UserDto MapToUserDto(User user)
  {
    return new UserDto(
        user.Id,
        user.UserName!,
        user.Email!,
        user.FirstName,
        user.LastName,
        user.FullName,
        user.PhoneNumber,
        user.IsActive,
        user.Role,
        user.CreatedAt);
  }
}
