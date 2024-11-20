using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.UnitTests.Extensions;

namespace Senswave.Devices.UnitTests.Operations.Types.Number;

[Trait("Collection", "UnitTests")]
public class MessageAssemblyTests
{
    [Fact]
    public void JsonNumericMessageAssembled()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"jsonFieldName\": [\"value\", \"value2\"], \"isJson\": true, \"numericTypeCheck\": true , \"minValue\": -1.0, \"maxValue\": 100.0}",
            OperationType = OperationType.NumberValue,
            IsJsonMatch = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        var expected100 = "{\r\n  \"value\": {\r\n    \"value2\": 100.0\r\n  }\r\n}".NormalizeJson();
        var provided105 = "{\r\n  \"value\": {\r\n    \"value2\": 100.0\r\n  }\r\n}".NormalizeJson();
        var expected0 = "{\r\n  \"value\": {\r\n    \"value2\": 0.0\r\n  }\r\n}".NormalizeJson();
        var providedMinus3 = "{\r\n  \"value\": {\r\n    \"value2\": -1.0\r\n  }\r\n}".NormalizeJson();

        //Act
        var value1 = processor.AssembleMessage(operation, "100.0");
        var value2 = processor.AssembleMessage(operation, "105.0");
        var value3 = processor.AssembleMessage(operation, "0.0");
        var value4 = processor.AssembleMessage(operation, "-3.0");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expected100, value1.Data.Payload.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(provided105, value2.Data.Payload.ToString()!.NormalizeJson());
        Assert.True(value3.IsSuccess);
        Assert.Equal(expected0, value3.Data.Payload.ToString()!.NormalizeJson());
        Assert.True(value4.IsSuccess);
        Assert.Equal(providedMinus3, value4.Data.Payload.ToString()!.NormalizeJson());
    }

    [Fact]
    public void NumericMessageAssembled()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"numericType\": true, \"isJson\": false, \"numericTypeCheck\": true , \"minValue\": 0.0, \"maxValue\": 100.0}",
            OperationType = OperationType.NumberValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        //Act
        var value1 = processor.AssembleMessage(operation, "100.0");
        var value2 = processor.AssembleMessage(operation, "105.0");
        var value3 = processor.AssembleMessage(operation, "0.0");
        var value4 = processor.AssembleMessage(operation, "-1.0");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(100.0, value1.Data.Payload);
        Assert.True(value2.IsSuccess);
        Assert.Equal(100.0, value2.Data.Payload);
        Assert.True(value3.IsSuccess);
        Assert.Equal(0.0, value3.Data.Payload);
        Assert.True(value4.IsSuccess);
        Assert.Equal(0.0, value4.Data.Payload);
    }
}
