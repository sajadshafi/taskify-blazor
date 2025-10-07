using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Taskify.Application.Exceptions;

namespace Taskify.Api.Middleware
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(
                exception, "Exception occurred: {Message}", exception.Message);

            var problemDetails = HandleException(exception);
            httpContext.Response.StatusCode = problemDetails?.Status ?? StatusCodes.Status500InternalServerError;
            await httpContext.Response
                .WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }

        private ProblemDetails HandleException(Exception exception)
        {
            return exception switch
            {
                ValidationException validationException => HandleValidationException(validationException),
                _ => HandleGenericException(exception)
            };
        }

        private static ProblemDetails HandleValidationException(ValidationException exception)
        {
            return new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Extensions = new Dictionary<string, object?>
                {
                    { "errors", exception.Errors }
                }
            };
        }

        private static ProblemDetails HandleGenericException(Exception exception)
        {
            return new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Server error"
            };
        }
    }
}
