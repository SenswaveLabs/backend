using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;


namespace Senswave.Devices.UnitTests.Operations.Types.Text;

[Trait("Collection", "UnitTests")]
public class MessageProcessingTests
{
    [Fact]
    public void TextMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"isJson\": false, \"jsonFieldName\": []}",
            OperationType = OperationType.TextValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "THIS IS SPARTA");
        var value2 = processor.ProcessMessage(operation, "{\"value\": \"THIS IS NOT SPARTA\", \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("THIS IS SPARTA", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("{\"value\": \"THIS IS NOT SPARTA\", \"Value\": \"off\"}", value2.Data);
    }

    [Fact]
    public void JsonTextMessageProcessed()
    {
        //Arrange
        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true}",
            OperationType = OperationType.TextValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "{\"value\": \"THIS IS SPARTA\", \"Value\": \"off\"}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": \"THIS IS NOT SPARTA\", \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("THIS IS SPARTA", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("THIS IS NOT SPARTA", value2.Data);
    }

}
