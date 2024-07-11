using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Operations.Types;

public interface IOperation
{
    IResult<object> AssembleMessage(string value);
    IResult<string> ProcessMessage(string payload);
}
