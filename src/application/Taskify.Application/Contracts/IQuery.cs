using MediatR;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Contracts;

/// <summary>
/// Represents a query that returns a Result with a value
/// </summary>
/// <typeparam name="T">The type of value returned</typeparam>
public interface IQuery<T> : IRequest<Result<T>>
{
}
