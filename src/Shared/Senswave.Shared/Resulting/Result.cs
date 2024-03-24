using Senswave.Abstractions.Resulting;

namespace Senswave.Shared.Resulting;

public class Result : IResult
{
    public IError[] Errors { get; }
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    protected Result(bool isSuccess, Error[] errors)
    {
        foreach (var error in errors)
        {
            if (isSuccess && error != Error.None)
                throw new ArgumentException("Success result cannot have an error.", nameof(isSuccess));

            if (!isSuccess && error == Error.None)
                throw new ArgumentException("Failure result must have an error.", nameof(errors));
        }
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static Result Success() => new(true, [Error.None]);
    public static Result Failure(Error[] errors) => new(false, errors);
}

public class Result<T> : Result, IResult<T>
{
    public T Data { get; }

    protected Result(bool isSuccess, Error[] errors, T value = default!) : base(isSuccess, errors)
    {
        Data = value;
    }

    public static Result<T> Success(T value) => new(true, [Error.None], value);
    public new static Result<T> Failure(Error[] errors) => new(false, errors);
}

