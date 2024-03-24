namespace Senswave.Abstractions.Resulting;

public interface IValidationResult : IResult
{
    string[] ValidationErrors { get; }
}
