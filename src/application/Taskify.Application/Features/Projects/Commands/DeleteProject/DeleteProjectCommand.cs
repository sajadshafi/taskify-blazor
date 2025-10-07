using MediatR;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(Guid Id) : IRequest<Result>;