using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Operations.Types;

public interface IOperation
{
    Result<object> AssembleMessage(string value);
    Result<string> ProcessMessage(string payload);
}
