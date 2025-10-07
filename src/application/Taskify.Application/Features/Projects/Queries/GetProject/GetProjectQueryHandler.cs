using MediatR;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Queries.GetProject;

public class GetProjectQueryHandler : IRequestHandler<GetProjectQuery, Result<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<GetProjectQueryHandler> _logger;

    public GetProjectQueryHandler(IProjectRepository projectRepository, ILogger<GetProjectQueryHandler> logger)
    {
        _projectRepository = projectRepository;
        _logger = logger;
    }

    public async Task<Result<ProjectDto>> Handle(GetProjectQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Getting project with ID: {ProjectId}", request.Id);

            var project = await _projectRepository.GetWithDetailsAsync(request.Id, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project with ID {ProjectId} not found", request.Id);
                return Result.Failure<ProjectDto>([Error.NotFound("Projects.NotFound", "Project not found")]);
            }

            var projectDto = new ProjectDto(
                project.Id,
                project.Name,
                project.Description,
                project.Key,
                project.Status.ToString(),
                project.StartDate,
                project.EndDate,
                project.OwnerId,
                project.Owner.Email ?? string.Empty, // You might want to use DisplayName if available
                project.Members.Count,
                project.Tasks.Count,
                project.Documents.Count,
                project.CreatedAt,
                project.UpdatedAt
            );

            _logger.LogInformation("Successfully retrieved project {ProjectId}", request.Id);
            return Result.Success(projectDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting project {ProjectId}", request.Id);
            return Result.Failure<ProjectDto>([Error.ServerError("Projects.GetError", "An error occurred while retrieving the project")]);
        }
    }
}