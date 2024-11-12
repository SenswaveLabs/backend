using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
namespace Senswave.Devices.UnitTests.Operations.Types.Integer;

[Trait("Collection", "UnitTests")]
public class MessageProcessingTests
{
    [Fact]
    public void JsonNumericMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\", \"value\"], \"isJson\": true,  \"numericType\": true, \"numericTypeCheck\": true , \"minValue\": -2, \"maxValue\": 100}",
            OperationType = OperationType.IntegerValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act
        var value1 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 100}}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 105}}");
        var value3 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 0}}");
        var value4 = processor.ProcessMessage(operation, "{\"value\": {\"value\": -3}}");
        var value5 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 76}}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("100", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("100", value2.Data);
        Assert.True(value3.IsSuccess);
        Assert.Equal("0", value3.Data);
        Assert.True(value4.IsSuccess);
        Assert.Equal("-2", value4.Data);
        Assert.True(value5.IsSuccess);
        Assert.Equal("76", value5.Data);
    }

    [Fact]
    public void NumericMessageProcessed()
    {
        //Arrange
        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"numericType\": true, \"isJson\": false, \"numericTypeCheck\": true , \"minValue\": -1, \"maxValue\": 100}",
            OperationType = OperationType.IntegerValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageProcessor>>()!;
        var processor = new OperationMessageProcessor(logger);

        //Act
        var value1 = processor.ProcessMessage(operation, "100");
        var value2 = processor.ProcessMessage(operation, "105");
        var value3 = processor.ProcessMessage(operation, "0");
        var value4 = processor.ProcessMessage(operation, "-1");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("100", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("100", value2.Data);
        Assert.True(value3.IsSuccess);
        Assert.Equal("0", value3.Data);
        Assert.True(value4.IsSuccess);
        Assert.Equal("-1", value4.Data);
    }
}
