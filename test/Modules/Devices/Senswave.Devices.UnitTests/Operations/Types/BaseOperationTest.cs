using Microsoft.Extensions.Time.Testing;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;

namespace Senswave.Devices.UnitTests.Operations.Types;

public abstract class BaseOperationTest
{
    protected readonly OperationFactory factory;

    protected readonly FakeTimeProvider time = new(new DateTimeOffset(2026, 3, 14, 15, 9, 26, TimeSpan.Zero));

    public BaseOperationTest()
    {
        var logger = Mock.Of<ILogger<OperationFactory>>();
        var operationLogger = Mock.Of<ILogger<IOperation>>();
        factory = new OperationFactory(time, operationLogger, logger);
    }
}
