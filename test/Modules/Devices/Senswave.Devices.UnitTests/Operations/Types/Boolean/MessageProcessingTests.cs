using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.UnitTests.Operations.Types.Boolean;

[Trait("Collection", "UnitTests")]
public class MessageProcessingTests
{
    [Fact]
    public void JsonBooleanTextedMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"treatAsString\": true}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "{\"value\": \"false\", \"Value\": \"off\"}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": \"true\", \"Value\": \"off\"}");
        var value3 = processor.ProcessMessage(operation, "{\"value\": \"onn\", \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("false", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("true", value2.Data);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void JsonBooleanMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"treatAsString\": false}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "{\"value\": false, \"Value\": \"off\"}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": true, \"Value\": \"off\"}");
        var value3 = processor.ProcessMessage(operation, "{\"value\": \"onn\", \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("false", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("true", value2.Data);
        Assert.False(value3.IsSuccess);
    }


    [Fact]
    public void BooleanMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"treatAsString\": false}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "false");
        var value2 = processor.ProcessMessage(operation, "true");
        var value3 = processor.ProcessMessage(operation, "xd");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("false", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("true", value2.Data);
        Assert.False(value3.IsSuccess);
    }
}
