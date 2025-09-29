using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Common.Models;
using Taskify.Application.Contracts;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Repositories;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, CreateUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<CreateUserResponse>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating user with username: {UserName}", request.UserName);

        // Check if username is already taken
        if (await _userRepository.IsUserNameTakenAsync(request.UserName, cancellationToken))
        {
            _logger.LogWarning("Username {UserName} is already taken", request.UserName);
            return Result.Failure<CreateUserResponse>(Error.Conflict("User.UserNameTaken", "Username taken", "The username is already taken"));
        }

        // Check if email is already taken
        if (await _userRepository.IsEmailTakenAsync(request.Email, cancellationToken))
        {
            _logger.LogWarning("Email {Email} is already taken", request.Email);
            return Result.Failure<CreateUserResponse>(Error.Conflict("User.EmailTaken", "Email taken", "The email is already taken"));
        }

        if (!Enum.TryParse<UserRoleType>(request.Role, out var role))
        {
            _logger.LogWarning("Invalid role specified: {Role}", request.Role);
            return Result.Failure<CreateUserResponse>(Error.Validation("User.InvalidRole", "Invalid role", "The specified role is invalid"));
        }

        var user = new User(
            request.UserName,
            request.Email,
            request.FirstName,
            request.LastName,
            role,
            request.PhoneNumber);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User created successfully with ID: {UserId}", user.Id);

        return Result.Success(new CreateUserResponse(user.Id));
    }
}
