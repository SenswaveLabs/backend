using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.UnitTests.Extensions;

namespace Senswave.Devices.UnitTests.Operations.Types.Boolean;

[Trait("Collection", "UnitTests")]
public class MessageAssemblyTests
{
    [Fact]
    public void BooleanTextedMessageAssembled()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"treatAsString\": false, \"isJson\": false}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        //Act

        var value1 = processor.AssembleMessage(operation, "false");
        var value2 = processor.AssembleMessage(operation, "true");
        var value3 = processor.AssembleMessage(operation, "x");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(false, value1.Data.Payload);
        Assert.True(value2.IsSuccess);
        Assert.Equal(true, value2.Data.Payload);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void BooleanMessageAssembled()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"treatAsString\": true, \"isJson\": false}",
            OperationType = OperationType.BooleanValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        //Act

        var value1 = processor.AssembleMessage(operation, "false");
        var value2 = processor.AssembleMessage(operation, "true");
        var value3 = processor.AssembleMessage(operation, "x");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("false", value1.Data.Payload);
        Assert.True(value2.IsSuccess);
        Assert.Equal("true", value2.Data.Payload);
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void JsonBooleanTextedMessageAssembled()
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

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        var expectedFalse = "{\r\n  \"value\": false\r\n}"
            .NormalizeJson();
        var expectedTrue = "{\r\n  \"value\": true\r\n}"
            .NormalizeJson();

        //Act
        var value1 = processor.AssembleMessage(operation, "false");
        var value2 = processor.AssembleMessage(operation, "true");
        var value3 = processor.AssembleMessage(operation, "x");

        // Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expectedFalse, value1.Data.Payload.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expectedTrue, value2.Data.Payload.ToString()!.NormalizeJson());
        Assert.False(value3.IsSuccess);
    }

    [Fact]
    public void JsonBooleanMessageAssembled()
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

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        var expectedFalse = "{\r\n  \"value\": \"false\"\r\n}"
            .NormalizeJson();
        var expectedTrue = "{\r\n  \"value\": \"true\"\r\n}"
            .NormalizeJson();

        //Act
        var value1 = processor.AssembleMessage(operation, "false");
        var value2 = processor.AssembleMessage(operation, "true");
        var value3 = processor.AssembleMessage(operation, "x");

        // Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expectedFalse, value1.Data.Payload.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expectedTrue, value2.Data.Payload.ToString()!.NormalizeJson());
        Assert.False(value3.IsSuccess);
    }

}
