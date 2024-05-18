using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services.MessageAssemblers;
using Senswave.Devices.Domain.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.UnitTests.Extensions;

namespace Senswave.Devices.UnitTests.Operations.Services;

public class SimpleOperationProcessorTests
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        var expectedOff = "{\r\n  \"value\": false\r\n}"
            .NormalizeJson();
        var expectedOn = "{\r\n  \"value\": true\r\n}"
            .NormalizeJson();

        //Act
        var value1 = processor.PrepareMessage(operation, "off");
        var value2 = processor.PrepareMessage(operation, "on");
        var value3 = processor.PrepareMessage(operation, "x");

        // Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expectedOff, value1.Data.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expectedOn, value2.Data.ToString()!.NormalizeJson());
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        var expectedOff = "{\r\n  \"value\": \"0\"\r\n}"
            .NormalizeJson();
        var expectedOn = "{\r\n  \"value\": \"1\"\r\n}"
            .NormalizeJson();
       
        //Act
        var value1 = processor.PrepareMessage(operation, "off");
        var value2 = processor.PrepareMessage(operation, "on");
        var value3 = processor.PrepareMessage(operation, "x");

        // Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expectedOff, value1.Data.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expectedOn, value2.Data.ToString()!.NormalizeJson());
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);
        var expectedSparta = "{\r\n  \"value\": \"THIS IS SPARTA\"\r\n}".NormalizeJson();
        var expectedNotSparta = "{\r\n  \"value\": \"THIS IS NOT SPARTA\"\r\n}".NormalizeJson();
        //Act

        var value1 = processor.PrepareMessage(operation, "THIS IS SPARTA");
        var value2 = processor.PrepareMessage(operation, "THIS IS NOT SPARTA");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expectedSparta, value1.Data.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expectedNotSparta, value2.Data.ToString()!.NormalizeJson());
    }

    [Fact]
    public void JsonNumericMessageProcessed()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\", \"value2\"], \"numericType\": true, \"numericTypeCheck\": true , \"minNumericValue\": 0, \"maxNumericValue\": 100}",
            OperationType = OperationType.NumberValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        var expected100 = "{\r\n  \"value\": {\r\n    \"value2\": 100\r\n  }\r\n}".NormalizeJson();
        var expected105 = "{\r\n  \"value\": {\r\n    \"value2\": 100\r\n  }\r\n}".NormalizeJson();
        var expected0 = "{\r\n  \"value\": {\r\n    \"value2\": 0\r\n  }\r\n}".NormalizeJson();
        var expectedMinus1 = "{\r\n  \"value\": {\r\n    \"value2\": 0\r\n  }\r\n}".NormalizeJson();

        //Act
        var value1 = processor.PrepareMessage(operation, "100");
        var value2 = processor.PrepareMessage(operation, "105");
        var value3 = processor.PrepareMessage(operation, "0");
        var value4 = processor.PrepareMessage(operation, "-1");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expected100, value1.Data.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expected105, value2.Data.ToString()!.NormalizeJson());
        Assert.True(value3.IsSuccess);
        Assert.Equal(expected0, value3.Data.ToString()!.NormalizeJson());
        Assert.True(value4.IsSuccess);
        Assert.Equal(expectedMinus1, value4.Data.ToString()!.NormalizeJson());
    }

    [Fact]
    public void BooleanMessageProcessed()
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        //Act

        var value1 = processor.PrepareMessage(operation, "off");
        var value2 = processor.PrepareMessage(operation, "on");
        var value3 = processor.PrepareMessage(operation, "x");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("0", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("1", value2.Data);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void BooleanMessageProcessedTexted()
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        //Act

        var value1 = processor.PrepareMessage(operation, "off");
        var value2 = processor.PrepareMessage(operation, "on");
        var value3 = processor.PrepareMessage(operation, "x");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(false, value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal(true, value2.Data);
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        //Act

        var value1 = processor.PrepareMessage(operation, "THIS IS SPARTA");
        var value2 = processor.PrepareMessage(operation, "THIS IS NOT SPARTA");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("THIS IS SPARTA", value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal("THIS IS NOT SPARTA", value2.Data);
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

        var logger = Mock.Of<ILogger<SimpleMessageAssembler>>()!;
        var processor = new SimpleMessageAssembler(logger);

        //Act
        var value1 = processor.PrepareMessage(operation, "100");
        var value2 = processor.PrepareMessage(operation, "105");
        var value3 = processor.PrepareMessage(operation, "0");
        var value4 = processor.PrepareMessage(operation, "-1");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(100, value1.Data);
        Assert.True(value2.IsSuccess);
        Assert.Equal(100, value2.Data);
        Assert.True(value3.IsSuccess);
        Assert.Equal(0, value3.Data);
        Assert.True(value4.IsSuccess);
        Assert.Equal(0, value4.Data);
    }
}
