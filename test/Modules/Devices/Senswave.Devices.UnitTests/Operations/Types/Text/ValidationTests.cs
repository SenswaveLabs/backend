using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Enums;
namespace Senswave.Devices.UnitTests.Operations.Types.Text;

[Trait("Collection", "UnitTests")]
public class ValidationTests
{
    [Fact]
    public async Task ValidateTextOperation()
    {
        // Arange
        var mockLogger = Mock.Of<ILogger<OperationConfigurationValidator>>()!;
        var validator = new OperationConfigurationValidator(mockLogger);

        var validOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true}";
        var validNotJsonOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": false}";
        var ingnoresOverflowConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"fakeField\": true}";

        var missingEntryInOperationConfiguration = "{\"isJson\": true}";
        var tooLongConfigurationConfiguration = "{\"jsonFieldName\": [\"tolongfieldnametopersistindatbaseforoperation\"],\"isJson\": true}";

        //Act
        var validConfig = await validator.Validate(OperationType.TextValue, validOperationConfiguration);
        var validNotJsonConfig = await validator.Validate(OperationType.TextValue, validNotJsonOperationConfiguration);
        var misssingConfig = await validator.Validate(OperationType.TextValue, missingEntryInOperationConfiguration);
        var tooLongConfig = await validator.Validate(OperationType.TextValue, tooLongConfigurationConfiguration);
        var ignoresOverflow = await validator.Validate(OperationType.TextValue, ingnoresOverflowConfiguration);

        //Assert
        Assert.True(validConfig.IsSuccess);
        Assert.True(validNotJsonConfig.IsSuccess);
        Assert.True(ignoresOverflow.IsSuccess);
        Assert.DoesNotContain("fakeField", ignoresOverflow.Data);

        Assert.True(misssingConfig.IsFailure);
        Assert.True(tooLongConfig.IsFailure);
    }
}
