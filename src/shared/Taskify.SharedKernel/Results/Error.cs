namespace Taskify.SharedKernel.Results;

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
