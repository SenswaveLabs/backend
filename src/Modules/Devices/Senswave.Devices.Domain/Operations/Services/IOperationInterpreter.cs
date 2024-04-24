using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationInterpreter
{
    IResult<string> PrepareMessage(Operation operation, string value);
}
