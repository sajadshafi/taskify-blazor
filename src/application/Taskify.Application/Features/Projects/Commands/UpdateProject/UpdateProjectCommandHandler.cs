using MediatR;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.SharedKernel.Repositories;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, Result<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateProjectCommandHandler> _logger;

    public UpdateProjectCommandHandler(
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateProjectCommandHandler> logger)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<ProjectDto>> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Updating project with ID: {ProjectId}", request.Id);

            var project = await _projectRepository.GetWithDetailsAsync(request.Id, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project with ID {ProjectId} not found", request.Id);
                return Result.Failure<ProjectDto>([Error.NotFound("Projects.NotFound", "Project not found")]);
            }

            // Validate end date if provided
            if (request.EndDate.HasValue && request.EndDate.Value <= project.StartDate)
            {
                _logger.LogWarning("Invalid end date for project {ProjectId}", request.Id);
                return Result.Failure<ProjectDto>([Error.Validation("Projects.InvalidEndDate", "End date must be after start date")]);
            }

            project.UpdateDetails(request.Name, request.Description, request.EndDate);

            _projectRepository.Update(project);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var projectDto = new ProjectDto(
                project.Id,
                project.Name,
                project.Description,
                project.Key,
                project.Status.ToString(),
                project.StartDate,
                project.EndDate,
                project.OwnerId,
                project.Owner.Email ?? string.Empty,
                project.Members.Count,
                project.Tasks.Count,
                project.Documents.Count,
                project.CreatedAt,
                project.UpdatedAt
            );

            _logger.LogInformation("Successfully updated project {ProjectId}", request.Id);
            return Result.Success(projectDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating project {ProjectId}", request.Id);
            return Result.Failure<ProjectDto>([Error.ServerError("Projects.UpdateError", "An error occurred while updating the project")]);
        }
    }
}