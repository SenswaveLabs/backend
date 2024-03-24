namespace Senswave.Abstractions.Resulting;

public interface IError
{
    public string Code { get; }
    public ErrorType Type { get; }
    public string Description { get; }
}
