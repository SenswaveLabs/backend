using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationMessageAssembler
{
    Result<object> AssembleMessage(Operation operation, string value);
}
