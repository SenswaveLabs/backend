using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.Application.Operations.Services.Interpreters;

public class OperationInterpreter(ILogger<OperationInterpreter> logger) : IOperationInterpreter
{
    public IResult<string> PrepareMessage(Operation operation, string value)
    {


        throw new NotImplementedException();
    }
}
