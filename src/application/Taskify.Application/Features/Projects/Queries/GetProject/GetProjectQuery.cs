using MediatR;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Queries.GetProject;

public record GetProjectQuery(Guid Id) : IRequest<Result<ProjectDto>>;