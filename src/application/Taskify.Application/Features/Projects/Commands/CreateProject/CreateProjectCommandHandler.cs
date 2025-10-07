using MediatR;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.Application.Helpers;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Repositories;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Result<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateProjectCommandHandler> _logger;
    private readonly AuthHelpers _authHelpers;

    public CreateProjectCommandHandler(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateProjectCommandHandler> logger,
        AuthHelpers authHelpers)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _authHelpers = authHelpers;
    }

    public async Task<Result<ProjectDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating project with key: {ProjectKey}", request.Key);
        Guid? userId = _authHelpers.GetCurrentUserId();

        if (userId == null)
        {
            _logger.LogWarning("Unauthorized attempt to create project");
            return Result.Failure<ProjectDto>([Error.Unauthorized("Auth.Unauthorized", "User is not authenticated")]);
        }

        // Check if project key already exists
        var keyExists = await _projectRepository.IsKeyTakenAsync(request.Key, cancellationToken);
        if (keyExists)
        {
            _logger.LogWarning("Project with key {ProjectKey} already exists", request.Key);
            return Result.Failure<ProjectDto>([Error.Conflict("Projects.KeyExists", "A project with this key already exists")]);
        }

        // Check if owner exists
        var owner = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (owner == null)
        {
            _logger.LogWarning("Owner with ID {OwnerId} not found", userId);
            return Result.Failure<ProjectDto>([Error.NotFound("Users.NotFound", "Owner not found")]);
        }

        var project = new Project(
            Guid.NewGuid(),
            request.Name,
            request.Description,
            request.Key,
            userId.Value!,
            request.StartDate,
            request.EndDate
        );

        await _projectRepository.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Get the created project with details
        var createdProject = await _projectRepository.GetWithDetailsAsync(project.Id, cancellationToken);

        var projectDto = new ProjectDto(
            createdProject!.Id,
            createdProject.Name,
            createdProject.Description,
            createdProject.Key,
            createdProject.Status.ToString(),
            createdProject.StartDate,
            createdProject.EndDate,
            createdProject.OwnerId,
            createdProject.Owner.Email ?? string.Empty,
            createdProject.Members.Count,
            createdProject.Tasks.Count,
            createdProject.Documents.Count,
            createdProject.CreatedAt,
            createdProject.UpdatedAt
        );

        _logger.LogInformation("Successfully created project {ProjectId} with key {ProjectKey}",
            project.Id, request.Key);

        return Result.Success(projectDto);
    }
}