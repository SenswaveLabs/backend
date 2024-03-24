namespace Senswave.Abstractions.Resulting;

public interface IResult
{
    public IError[] Errors { get; }
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
}

public interface IResult<TResponse> : IResult
{
    public TResponse Data { get; }
}

