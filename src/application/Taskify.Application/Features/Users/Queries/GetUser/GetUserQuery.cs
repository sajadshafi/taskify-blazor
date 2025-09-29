using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;

namespace Taskify.Application.Features.Users.Queries.GetUser;

public record GetUserQuery(Guid Id) : IQuery<GetUserResponse>;
