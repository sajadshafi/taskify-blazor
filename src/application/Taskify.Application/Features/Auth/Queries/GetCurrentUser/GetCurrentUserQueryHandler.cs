using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;
using Taskify.Application.Helpers;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, UserDto>
{
    private readonly UserManager<User> _userManager;
    private readonly ILogger<GetCurrentUserQueryHandler> _logger;
    private readonly AuthHelpers _authHelpers;

    public GetCurrentUserQueryHandler(
        UserManager<User> userManager,
        ILogger<GetCurrentUserQueryHandler> logger,
        AuthHelpers authHelpers)
    {
        _userManager = userManager;
        _logger = logger;
        _authHelpers = authHelpers;
    }

    public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting current user info for user");

        Guid? userId = _authHelpers.GetCurrentUserId();

        if (userId == null)
        {
            _logger.LogWarning("No authenticated user found in context");
            return Result.Failure<UserDto>(
                [Error.Unauthorized("Auth.Unauthenticated", "No authenticated user found")]);
        }

        var user = await _userManager.FindByIdAsync(userId.ToString()!);
        if (user == null)
        {
            _logger.LogWarning("User not found: {UserId}", userId);
            return Result.Failure<UserDto>(
                [Error.NotFound("Auth.UserNotFound", "User not found")]);
        }

        var userDto = MapToUserDto(user);

        _logger.LogInformation("Successfully retrieved current user info for user: {UserId}", userId);
        return Result.Success(userDto);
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
