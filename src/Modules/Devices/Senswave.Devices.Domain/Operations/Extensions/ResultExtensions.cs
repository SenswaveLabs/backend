using FluentValidation.Results;
using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Operations.Extensions;

public static class ResultExtensions
{
    public static Result<T> ToResult<T>(this ValidationResult result)
    {
        var errors = result.Errors
            .Select(x => new Error(x.ErrorCode, ErrorType.Validation, x.ErrorMessage))
            .ToArray();

        return Result<T>.Failure(errors);
    }

    public static Result ToResult(this ValidationResult result)
    {
        var errors = result.Errors
            .Select(x => new Error(x.ErrorCode, ErrorType.Validation, x.ErrorMessage))
            .ToArray();

        return Result.Failure(errors);
    }
}
