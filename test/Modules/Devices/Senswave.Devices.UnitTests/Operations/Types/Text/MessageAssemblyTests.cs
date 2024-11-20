using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.UnitTests.Extensions;

namespace Senswave.Devices.UnitTests.Operations.Types.Text;

[Trait("Collection", "UnitTests")]
public class MessageAssemblyTests
{
    [Fact]
    public void TextMessageAssembled()
    {
        //Arrange

        var operation = new Operation()
        {
            Id = Guid.NewGuid(),
            OperationConfiguration = "{\"isJson\": false}",
            OperationType = OperationType.TextValue,
            IsJsonMatch = false,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);

        //Act

        var value1 = processor.AssembleMessage(operation, "THIS IS SPARTA");
        var value2 = processor.AssembleMessage(operation, "THIS IS NOT SPARTA");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal("THIS IS SPARTA", value1.Data.Payload);
        Assert.True(value2.IsSuccess);
        Assert.Equal("THIS IS NOT SPARTA", value2.Data.Payload);
    }

    [Fact]
    public void JsonTextMessageAssembled()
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

        var logger = Mock.Of<ILogger<OperationMessageAssembler>>()!;
        var processor = new OperationMessageAssembler(logger);
        var expectedSparta = "{\r\n  \"value\": \"THIS IS SPARTA\"\r\n}".NormalizeJson();
        var expectedNotSparta = "{\r\n  \"value\": \"THIS IS NOT SPARTA\"\r\n}".NormalizeJson();
        //Act

        var value1 = processor.AssembleMessage(operation, "THIS IS SPARTA");
        var value2 = processor.AssembleMessage(operation, "THIS IS NOT SPARTA");

        //Assert
        Assert.True(value1.IsSuccess);
        Assert.Equal(expectedSparta, value1.Data.Payload.ToString()!.NormalizeJson());
        Assert.True(value2.IsSuccess);
        Assert.Equal(expectedNotSparta, value2.Data.Payload.ToString()!.NormalizeJson());
    }
}
