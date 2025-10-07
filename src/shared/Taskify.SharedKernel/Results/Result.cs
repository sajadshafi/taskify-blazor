namespace Taskify.SharedKernel.Results;

public class Result
{
    protected Result(bool isSuccess, List<Error> errors)
    {
        if (isSuccess && errors.Count > 0)
        {
            throw new InvalidOperationException("A successful result cannot have an error.");
        }

        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public List<Error> Errors { get; set; } = [];

    public Dictionary<string, object> MetaData = [];

    public static Result Success() => new(true, []);
    public static Result Failure(List<Error> errors) => new(false, errors);

    public static Result<TValue> Success<TValue>(TValue value) =>
        new(value, true, []);

    public static Result<TValue> Failure<TValue>(List<Error> errors) =>
        new(default, false, errors);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    protected internal Result(TValue? value, bool isSuccess, List<Error> errors)
        : base(isSuccess, errors)
    {
        _value = value;
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result can not be accessed.");
}
