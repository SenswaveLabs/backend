namespace Senswave.Abstractions.Resulting;

public interface IError
{
    int StatusCode { get; }
    string Code { get; }
    string Message { get; }
}
