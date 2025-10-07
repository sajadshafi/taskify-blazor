using Taskify.SharedKernel.Results;

namespace Taskify.Application.Exceptions
{
    public sealed class ValidationException(IEnumerable<Error> errors) : Exception
    {
        public IEnumerable<Error> Errors { get; init; } = [.. errors];
    }
}
