using MediatR;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Contracts;

/// <summary>
/// Represents a command that returns a Result
/// </summary>
public interface ICommand : IRequest<Result>
{
}

/// <summary>
/// Represents a command that returns a Result with a value
/// </summary>
/// <typeparam name="T">The type of value returned</typeparam>
public interface ICommand<T> : IRequest<Result<T>>
{
}
