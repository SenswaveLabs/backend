using Senswave.Abstractions.Resulting;

namespace Senswave.Shared.Resulting;

public class ValidationResult(string[] errors) : Result(false, ValidationError), IValidationResult
{
    public static Error ValidationError { get; } = Resulting.Error.Validation("Item.Validation", "Problems found in basic validation of item.");

    public string[] ValidationErrors { get; } = errors;

    public static ValidationResult Failure(string[] errors) => new(errors);
}

public class ValidationResult<T>(string[] errors) : Result<T>(false, ValidationResult.ValidationError), IValidationResult
{
    public string[] ValidationErrors { get; } = errors;

    public static ValidationResult<T> Failure(string[] errors) => new(errors);
}