using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Services;

public interface IOperationMessageProcessor
{
    Result<string> ProcessMessage(Operation operation, string payload);
}
