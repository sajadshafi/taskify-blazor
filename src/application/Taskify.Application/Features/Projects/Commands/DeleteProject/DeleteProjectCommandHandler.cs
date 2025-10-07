using MediatR;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.SharedKernel.Repositories;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, Result>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteProjectCommandHandler> _logger;

    public DeleteProjectCommandHandler(
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteProjectCommandHandler> logger)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Deleting project with ID: {ProjectId}", request.Id);

            var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken);

            if (project == null)
            {
                _logger.LogWarning("Project with ID {ProjectId} not found", request.Id);
                return Result.Failure([Error.NotFound("Projects.NotFound", "Project not found")]);
            }

            _projectRepository.Remove(project);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Successfully deleted project {ProjectId}", request.Id);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting project {ProjectId}", request.Id);
            return Result.Failure([Error.ServerError("Projects.DeleteError", "An error occurred while deleting the project")]);
        }
    }
}