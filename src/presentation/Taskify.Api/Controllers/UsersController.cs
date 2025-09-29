using MediatR;
using Microsoft.AspNetCore.Mvc;
using Taskify.Application.Features.Users.Commands.CreateUser;
using Taskify.Application.Features.Users.Queries.GetUser;
using Taskify.SharedKernel.Results;

namespace Taskify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
  private readonly IMediator _mediator;
  private readonly ILogger<UsersController> _logger;

  public UsersController(IMediator mediator, ILogger<UsersController> logger)
  {
    _mediator = mediator;
    _logger = logger;
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> GetUser(Guid id, CancellationToken cancellationToken)
  {
    _logger.LogInformation("Getting user with ID: {UserId}", id);

    var query = new GetUserQuery(id);
    var result = await _mediator.Send(query, cancellationToken);

    if (result.IsFailure)
    {
      _logger.LogWarning("Failed to get user {UserId}: {Error}", id, result.Error.Description);
      return result.ToProblemDetails();
    }

    _logger.LogInformation("Successfully retrieved user {UserId}", id);
    return Ok(result.Value);
  }

  [HttpPost]
  public async Task<IActionResult> CreateUser(CreateUserCommand command, CancellationToken cancellationToken)
  {
    _logger.LogInformation("Creating new user with email: {Email}", command.Email);

    var result = await _mediator.Send(command, cancellationToken);

    if (result.IsFailure)
    {
      _logger.LogWarning("Failed to create user with email {Email}: {Error}", command.Email, result.Error.Description);
      return result.ToProblemDetails();
    }

    _logger.LogInformation("Successfully created user {UserId} with email {Email}", result.Value.Id, command.Email);
    return CreatedAtAction(nameof(GetUser), new { id = result.Value.Id }, result.Value);
  }
}
