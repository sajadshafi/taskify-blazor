using MediatR;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string Description,
    DateTime? EndDate
) : IRequest<Result<ProjectDto>>;