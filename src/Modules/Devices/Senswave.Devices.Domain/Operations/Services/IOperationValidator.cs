using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationValidator
{
    Task<Result<string>> Validate(OperationType operationType, string configuration);
}
