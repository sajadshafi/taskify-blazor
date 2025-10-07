using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Taskify.Application.Common.Models;
using Taskify.Application.Features.Auth.Commands.ChangePassword;
using Taskify.Application.Features.Auth.Commands.Login;
using Taskify.Application.Features.Auth.Commands.Logout;
using Taskify.Application.Features.Auth.Commands.RefreshToken;
using Taskify.Application.Features.Auth.Commands.Register;
using Taskify.Application.Features.Auth.Queries.GetCurrentUser;
using Taskify.SharedKernel.Results;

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
        var command = new LoginCommand(request.Email, request.Password);
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {

        var command = new RegisterCommand(
            request.UserName,
            request.Email,
            request.FirstName,
            request.LastName,
            request.Password,
            request.ConfirmPassword,
            request.PhoneNumber);

        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var command = new RefreshTokenCommand(
            request.Token,
            request.RefreshToken);

        var result = await _mediator.Send(command);


        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();

    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var command = new LogoutCommand();
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? Ok(result)
            : result.ToProblemDetails();

    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        var query = new GetCurrentUserQuery();
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblemDetails();
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var command = new ChangePasswordCommand(
            request.CurrentPassword,
            request.NewPassword,
            request.ConfirmPassword);

        var result = await _mediator.Send(command);

        return result.IsSuccess
        ? Ok(result)
        : result.ToProblemDetails();
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        // TODO: Implement forgot password command
        await Task.CompletedTask;
        return Ok(new { message = "If an account with that email exists, a password reset link has been sent" });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        // TODO: Implement reset password command
        await Task.CompletedTask;
        return Ok(new { message = "Password reset successfully" });
    }
}
