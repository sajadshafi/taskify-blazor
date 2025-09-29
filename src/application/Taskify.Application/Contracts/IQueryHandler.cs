using MediatR;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Contracts;

/// <summary>
/// Represents a handler for queries that return a Result with a value
/// </summary>
/// <typeparam name="TQuery">The query type</typeparam>
/// <typeparam name="TResult">The result type</typeparam>
public interface IQueryHandler<in TQuery, TResult> : IRequestHandler<TQuery, Result<TResult>>
    where TQuery : IQuery<TResult>
{
}
