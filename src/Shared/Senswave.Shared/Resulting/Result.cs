using Senswave.Abstractions.Resulting;

namespace Senswave.Shared.Resulting;

public class Result : IResult
{
    public IError Error { get; }
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Resulting.Error.None)
            throw new ArgumentException("Success result cannot have an error.", nameof(error));

        if (!isSuccess && error == Resulting.Error.None)
            throw new ArgumentException("Failure result must have an error.", nameof(error));

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, Resulting.Error.None);
    public static Result Failure(Error error) => new(false, error);
}

public class Result<T> : Result, IResult<T>
{
    public T Data { get; }

    protected Result(bool isSuccess, Error error, T value = default!)
        : base(isSuccess, error)
    {
        Data = value;
    }

    public static Result<T> Success(T value) => new(true, Resulting.Error.None, value);
    public new static Result<T> Failure(Error error) => new(false, error, default!);
}

