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

public sealed record Error(string Code, string Name, string Description, ErrorType Type = ErrorType.ServerError)
{
    public static readonly Error None = new(string.Empty, string.Empty, string.Empty, ErrorType.None);
    public static readonly Error NullValue = new("Error.NullValue", "Null value", "A null value was provided", ErrorType.Validation);

    public static implicit operator string(Error error) => error.Code;

    // Factory methods for different error types
    public static Error Validation(string code, string name, string description) =>
        new(code, name, description, ErrorType.Validation);

    public static Error NotFound(string code, string name, string description) =>
        new(code, name, description, ErrorType.NotFound);

    public static Error Conflict(string code, string name, string description) =>
        new(code, name, description, ErrorType.Conflict);

    public static Error Unauthorized(string code, string name, string description) =>
        new(code, name, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string name, string description) =>
        new(code, name, description, ErrorType.Forbidden);

    public static Error ServerError(string code, string name, string description) =>
        new(code, name, description, ErrorType.ServerError);
}

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("A successful result cannot have an error.");
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException("A failed result must have an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);

    public static Result<TValue> Success<TValue>(TValue value) =>
        new(value, true, Error.None);

    public static Result<TValue> Failure<TValue>(Error error) =>
        new(default, false, error);

    public static Result<TValue> Create<TValue>(TValue? value) =>
        value is not null ? Success(value) : Failure<TValue>(Error.NullValue);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    protected internal Result(TValue? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result can not be accessed.");

    public static implicit operator Result<TValue>(TValue? value) => Create(value);
}