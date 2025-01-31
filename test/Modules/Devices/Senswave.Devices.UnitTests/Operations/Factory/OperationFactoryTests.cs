using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;

namespace Senswave.Devices.UnitTests.Operations.Factory;

[Trait("Collection", "UnitTests")]
public class OperationFactoryTests
{
    private readonly OperationFactory factory;

    public OperationFactoryTests()
    {
        var logger = Mock.Of<ILogger<OperationFactory>>();
        var operationLogger = Mock.Of<ILogger<IOperation>>();
        factory = new OperationFactory(operationLogger, logger);
    }

    [Fact]
    public void ValidateEmptyType()
    {
        // Arrange
        var operation = new Operation()
        {
            DataReferenceId = Guid.NewGuid(),
            DeviceId = Guid.NewGuid(),

            Id = Guid.NewGuid(),
            Configuration = new()
            {
                ["isJson"] = false,
            },
            Name = "TestOperation",
            Type = OperationType.Empty,
        };

        // Act
        var implementation = factory.Create(operation);

        // Assert
        Assert.False(implementation.IsSuccess);
    }

    [Fact]
    public void ValidateInvalidType()
    {
        // Arrange
        var operation = new Operation()
        {
            DataReferenceId = Guid.NewGuid(),
            DeviceId = Guid.NewGuid(),

            Id = Guid.NewGuid(),
            Configuration = new()
            {
                ["isJson"] = false,
            },
            Name = "TestOperation",
            Type = OperationType.Invalid,
        };

        // Act
        var implementation = factory.Create(operation);

        // Assert
        Assert.False(implementation.IsSuccess);
    }
}
