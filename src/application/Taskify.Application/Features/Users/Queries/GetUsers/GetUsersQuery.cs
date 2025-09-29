using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery : IQuery<IEnumerable<GetUserResponse>>;
