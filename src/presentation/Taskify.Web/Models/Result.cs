namespace Taskify.Web.Models;

public enum ErrorType
{
    None = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    ServerError = 4,
    Unauthorized = 5,
    Forbidden = 6
}

public sealed record Error(string Code, string Description, ErrorType Type = ErrorType.ServerError)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);
    public static readonly Error NullValue = new("Error.NullValue", "A null value was provided", ErrorType.Validation);

    public static implicit operator string(Error error) => error.Code;

    // Factory methods for different error types
    public static Error Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);

    public static Error NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);

    public static Error Unauthorized(string code, string description) =>
        new(code, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string description) =>
        new(code, description, ErrorType.Forbidden);

    public static Error ServerError(string code, string description) =>
        new(code, description, ErrorType.ServerError);
}

public class Result
{
    public bool IsSuccess { get; set; }
    public bool IsFailure => !IsSuccess;
    public List<Error> Errors { get; set; } = [];

    public static Result Success() => new() { IsSuccess = true, Errors = [] };
    public static Result Failure(List<Error> errors) => new() { IsSuccess = false, Errors = errors };

    public static Result<TValue> Success<TValue>(TValue value) =>
        new() { Value = value, IsSuccess = true, Errors = [] };

    public static Result<TValue> Failure<TValue>(List<Error> errors) =>
        new() { Value = default, IsSuccess = false, Errors = errors };
}

public class Result<TValue> : Result
{
    public TValue? Value { get; set; }
}