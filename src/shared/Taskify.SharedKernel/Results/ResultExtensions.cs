using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Taskify.SharedKernel.Results;

public static class ResultExtensions
{
    public static ObjectResult ToProblemDetails(this Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException("Cannot convert successful result to problem details");
        }

        ErrorType? errorType = result?.Errors?.FirstOrDefault()?.ErrorType;
        var problemDetails = new ProblemDetails
        {
            Title = errorType?.GetTitle() ?? "Internal Server Error",
            Type = errorType?.GetProblemType() ?? "",
            Status = errorType?.GetStatusCode() ?? StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = problemDetails.Status
        };
    }

    public static ObjectResult ToProblemDetails<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException("Cannot convert successful result to problem details");
        }

        ErrorType? errorType = result?.Errors?.FirstOrDefault()?.ErrorType;
        var problemDetails = new ProblemDetails
        {
            Title = errorType?.GetTitle() ?? "Internal Server Error",
            Type = errorType?.GetProblemType() ?? "",
            Status = errorType?.GetStatusCode() ?? StatusCodes.Status500InternalServerError
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = problemDetails.Status
        };
    }

    private static string GetProblemType(this ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
        ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
        ErrorType.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
        ErrorType.Forbidden => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
        ErrorType.ServerError => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
        _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
    };

    private static int GetStatusCode(this ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.ServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status500InternalServerError
    };

    private static string GetTitle(this ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => "Bad Request",
        ErrorType.NotFound => "Not Found",
        ErrorType.Conflict => "Conflict",
        ErrorType.Unauthorized => "UnAuthorized",
        ErrorType.Forbidden => "Forbidden",
        ErrorType.ServerError => "Internal Server Error",
        _ => "Internal Server Error"
    };
}
