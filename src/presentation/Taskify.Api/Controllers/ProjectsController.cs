using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Taskify.Application.Features.Projects.Commands.CreateProject;
using Taskify.Application.Features.Projects.Commands.DeleteProject;
using Taskify.Application.Features.Projects.Commands.UpdateProject;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.Application.Features.Projects.Queries.GetProject;
using Taskify.Application.Features.Projects.Queries.GetProjects;
using Taskify.SharedKernel.Results;

namespace Taskify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IMediator mediator, ILogger<ProjectsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects([FromQuery] GetProjectsQuery query, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting projects with filters");

        var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess
             ? Ok(result)
             : result.ToProblemDetails();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting project with ID: {ProjectId}", id);

        var query = new GetProjectQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto dto, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating new project with key: {ProjectKey}", dto.Key);

        var command = new CreateProjectCommand(
            dto.Name,
            dto.Description,
            dto.Key,
            dto.StartDate,
            dto.EndDate
        );

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateProjectDto dto, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating project with ID: {ProjectId}", id);

        var command = new UpdateProjectCommand(id, dto.Name, dto.Description, dto.EndDate);
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting project with ID: {ProjectId}", id);

        var command = new DeleteProjectCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();
    }
}