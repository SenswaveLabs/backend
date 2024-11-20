using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Operations.Types;

public interface IOperation
{
    Result<OperationAssembledModel> AssembleMessage(string value);
    Result<string> ProcessMessage(string payload);
}
