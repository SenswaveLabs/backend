using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Extensions;

public static class OperationExtensions
{
    public static Result<OperationValue> GetLatestValue(this Operation operation)
    {
        if (!operation.Values.Any()) 
            return Result<OperationValue>.Failure(Error.Failure("OperationHasNoValues", "Operation has no operation values yet."));

        var latest = operation.Values
            .OrderByDescending(x => x.ProcessedAtUtc)
            .First();

        return Result<OperationValue>.Success(latest);
    }
}
