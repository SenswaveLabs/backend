using FluentValidation.Results;
using Senswave.Abstractions.Resulting;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Extensions;

public static class ResultExtensions
{
    public static Result<JsonObject> ToResult(this ValidationResult result)
    {
        var errors = result.Errors
            .Select(x => new Error(x.ErrorCode, ErrorType.Validation, x.ErrorMessage))
            .ToArray();

        return Result<JsonObject>.Failure(errors);
    }
}
