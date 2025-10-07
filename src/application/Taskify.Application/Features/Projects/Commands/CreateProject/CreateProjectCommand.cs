using MediatR;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string Description,
    string Key,
    DateTime StartDate,
    DateTime? EndDate
) : IRequest<Result<ProjectDto>>;