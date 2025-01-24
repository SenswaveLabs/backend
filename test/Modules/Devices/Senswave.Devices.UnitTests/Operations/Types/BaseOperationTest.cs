using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Services;

namespace Senswave.Devices.UnitTests.Operations.Types;

public abstract class BaseOperationTest
{
    protected readonly IOperationService service;

    public BaseOperationTest()
    {
        var logger = Mock.Of<ILogger<IOperationService>>();
        service = new OperationService(logger);
    }
}
