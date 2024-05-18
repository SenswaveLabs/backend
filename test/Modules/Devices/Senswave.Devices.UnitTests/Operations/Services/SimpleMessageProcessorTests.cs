using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services.MessageProcessors;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.UnitTests.Operations.Services;

public class SimpleMessageProcessorTests
{
    [Fact]
    public void JsonBooleanMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"treatAsString\": false}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "{\"value\": false, \"Value\": \"off\"}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": true, \"Value\": \"off\"}");
        var value3 = processor.ProcessMessage(operation, "{\"value\": xd, \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("off", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("on", value2.Data);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void JsonBooleanMessageProcessedTexted()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"treatAsString\": true, \"onValue\": \"1\", \"offValue\": \"0\"}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "{\"value\": \"0\", \"Value\": \"off\"}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": \"1\", \"Value\": \"off\"}");
        var value3 = processor.ProcessMessage(operation, "{\"value\": \"onn\", \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("off", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("on", value2.Data);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void JsonTextMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"onValue\": \"1\", \"offValue\": \"0\"}",
            OperationType = OperationType.TextValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "{\"value\": \"THIS IS SPARTA\", \"Value\": \"off\"}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": \"THIS IS NOT SPARTA\", \"Value\": \"off\"}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("THIS IS SPARTA", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("THIS IS NOT SPARTA", value2.Data);
    }

    [Fact]
    public void JsonNumericMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\", \"value\"], \"numericType\": true, \"numericTypeCheck\": true , \"minNumericValue\": \"0\", \"maxNumericValue\": \"100\"}",
            OperationType = OperationType.NumberValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

        //Act
        var value1 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 100}}");
        var value2 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 105}}");
        var value3 = processor.ProcessMessage(operation, "{\"value\": {\"value\": 0}}");
        var value4 = processor.ProcessMessage(operation, "{\"value\": {\"value\": \"-1\"}}");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("100", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("100", value2.Data);
        Assert.True(value3.IsSuccess);
        Assert.Equal("0", value3.Data);
        Assert.True(value4.IsSuccess);
        Assert.Equal("0", value4.Data);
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

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "false");
        var value2 = processor.ProcessMessage(operation, "true");
        var value3 = processor.ProcessMessage(operation, "xd");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("off", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("on", value2.Data);
        Assert.False(value3.IsSuccess);
    }


    [Fact]
    public void BooleanMessageProcessedTexted()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"treatAsString\": true, \"onValue\": \"1\", \"offValue\": \"0\"}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

        //Act

        var value1 = processor.ProcessMessage(operation, "0");
        var value2 = processor.ProcessMessage(operation, "1");
        var value3 = processor.ProcessMessage(operation, "123");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("off", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("on", value2.Data);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void TextMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"onValue\": \"1\", \"offValue\": \"0\"}",
            OperationType = OperationType.TextValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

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
    public void NumericMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"numericType\": true, \"numericTypeCheck\": true , \"minNumericValue\": 0, \"maxNumericValue\": 100}",
            OperationType = OperationType.NumberValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageProcessor>>()!;
        var processor = new SimpleMessageProcessor(logger);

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
        Assert.Equal("0", value4.Data);
    }
}
