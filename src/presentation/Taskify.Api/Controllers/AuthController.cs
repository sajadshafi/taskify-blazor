using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Taskify.Application.Common.Models;
using Taskify.Application.Features.Auth.Commands.Login;
using Taskify.Application.Features.Auth.Commands.Register;
using Taskify.Application.Features.Auth.Queries.GetCurrentUser;

namespace Taskify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly IMediator _mediator;
  private readonly ILogger<AuthController> _logger;

  public AuthController(IMediator mediator, ILogger<AuthController> logger)
  {
    _mediator = mediator;
    _logger = logger;
  }

  [HttpPost("login")]
  [AllowAnonymous]
  public async Task<IActionResult> Login([FromBody] LoginRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      var command = new LoginCommand(request.Email, request.Password);
      var result = await _mediator.Send(command);

      if (result.IsSuccess)
      {
        return Ok(result.Value);
      }

      return Unauthorized(new { message = result.Error.Description });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during login");
      return StatusCode(500, new { message = "An error occurred during login" });
    }
  }

  [HttpPost("register")]
  [AllowAnonymous]
  public async Task<IActionResult> Register([FromBody] RegisterRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      var command = new RegisterCommand(
          request.UserName,
          request.Email,
          request.FirstName,
          request.LastName,
          request.Password,
          request.ConfirmPassword,
          request.PhoneNumber);

      var result = await _mediator.Send(command);

      if (result.IsSuccess)
      {
        return CreatedAtAction(nameof(GetCurrentUser), new { }, result.Value);
      }

      if (result.Error.Type == SharedKernel.Results.ErrorType.Conflict)
      {
        return Conflict(new { message = result.Error.Description });
      }

      if (result.Error.Type == SharedKernel.Results.ErrorType.Validation)
      {
        return BadRequest(new { message = result.Error.Description });
      }

      return StatusCode(500, new { message = result.Error.Description });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during registration");
      return StatusCode(500, new { message = "An error occurred during registration" });
    }
  }

  [HttpPost("refresh")]
  [AllowAnonymous]
  public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      var command = new Taskify.Application.Features.Auth.Commands.RefreshToken.RefreshTokenCommand(
          request.Token,
          request.RefreshToken);

      var result = await _mediator.Send(command);

      if (result.IsSuccess)
      {
        return Ok(result.Value);
      }

      return Unauthorized(new { message = result.Error.Description });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during token refresh");
      return StatusCode(500, new { message = "An error occurred during token refresh" });
    }
  }

  [HttpPost("logout")]
  [Authorize]
  public async Task<IActionResult> Logout()
  {
    try
    {
      var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
      if (string.IsNullOrEmpty(userId))
      {
        return Unauthorized();
      }

      var command = new Taskify.Application.Features.Auth.Commands.Logout.LogoutCommand(userId);
      var result = await _mediator.Send(command);

      if (result.IsSuccess)
      {
        return Ok(new { message = "Logged out successfully" });
      }

      return StatusCode(500, new { message = result.Error.Description });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during logout");
      return StatusCode(500, new { message = "An error occurred during logout" });
    }
  }

  [HttpGet("me")]
  [Authorize]
  public async Task<IActionResult> GetCurrentUser()
  {
    try
    {
      var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
      if (string.IsNullOrEmpty(userId))
      {
        return Unauthorized();
      }

      var query = new GetCurrentUserQuery(userId);
      var result = await _mediator.Send(query);

      if (result.IsSuccess)
      {
        return Ok(result.Value);
      }

      if (result.Error.Type == SharedKernel.Results.ErrorType.NotFound)
      {
        return NotFound(new { message = result.Error.Description });
      }

      return StatusCode(500, new { message = result.Error.Description });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error getting current user");
      return StatusCode(500, new { message = "An error occurred while getting user information" });
    }
  }

  [HttpPost("change-password")]
  [Authorize]
  public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
      if (string.IsNullOrEmpty(userId))
      {
        return Unauthorized();
      }

      var command = new Taskify.Application.Features.Auth.Commands.ChangePassword.ChangePasswordCommand(
          userId,
          request.CurrentPassword,
          request.NewPassword,
          request.ConfirmPassword);

      var result = await _mediator.Send(command);

      if (result.IsSuccess)
      {
        return Ok(new { message = "Password changed successfully" });
      }

      if (result.Error.Type == SharedKernel.Results.ErrorType.Validation)
      {
        return BadRequest(new { message = result.Error.Description });
      }

      return StatusCode(500, new { message = result.Error.Description });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error changing password");
      return StatusCode(500, new { message = "An error occurred while changing password" });
    }
  }

  [HttpPost("forgot-password")]
  [AllowAnonymous]
  public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      // TODO: Implement forgot password command
      await Task.CompletedTask;
      return Ok(new { message = "If an account with that email exists, a password reset link has been sent" });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during forgot password");
      return StatusCode(500, new { message = "An error occurred during forgot password request" });
    }
  }

  [HttpPost("reset-password")]
  [AllowAnonymous]
  public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
  {
    try
    {
      if (!ModelState.IsValid)
      {
        return BadRequest(ModelState);
      }

      // TODO: Implement reset password command
      await Task.CompletedTask;
      return Ok(new { message = "Password reset successfully" });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password reset");
      return StatusCode(500, new { message = "An error occurred during password reset" });
    }
  }
}
