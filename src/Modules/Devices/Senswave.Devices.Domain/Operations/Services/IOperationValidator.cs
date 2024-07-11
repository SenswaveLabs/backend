using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Enums;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationValidator
{
    Task<IResult<string>> Validate(OperationType operationType, string configuration);
}
