using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery() : IQuery<UserDto>;
