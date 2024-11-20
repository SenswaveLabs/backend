using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationMessageAssembler
{
    Result<OperationAssembledModel> AssembleMessage(Operation operation, string value);
}
