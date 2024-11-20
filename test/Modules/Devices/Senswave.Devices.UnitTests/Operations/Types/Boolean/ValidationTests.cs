
using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.UnitTests.Operations.Types.Boolean;

[Trait("Collection", "UnitTests")]
public class ValidationTests
{
    [Fact]
    public async Task ValidateBooleanOperation()
    {
        // Arange
        var mockLogger = Mock.Of<ILogger<OperationConfigurationValidator>>()!;
        var validator = new OperationConfigurationValidator(mockLogger);

        var validOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"treatAsString\": false}";
        var validNotJsonOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": false, \"treatAsString\": true}";
        var ingnoresOverflowConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"treatAsString\": true , \"fakeField\": true}";

        var missingEntryInOperationConfiguration = "{\"isJson\": true, \"treatAsString\": true}";
        var tooLongConfigurationConfiguration = "{\"jsonFieldName\": [\"tolongfieldnametopersistindatbaseforoperation\"],\"isJson\": true, \"treatAsString\": true}";

        //Act
        var validConfig = await validator.Validate(OperationType.BooleanValue, validOperationConfiguration);
        var validNotJsonConfig = await validator.Validate(OperationType.BooleanValue, validNotJsonOperationConfiguration);
        var misssingConfig = await validator.Validate(OperationType.BooleanValue, missingEntryInOperationConfiguration);
        var tooLongConfig = await validator.Validate(OperationType.BooleanValue, tooLongConfigurationConfiguration);
        var ignoresOverflow = await validator.Validate(OperationType.BooleanValue, ingnoresOverflowConfiguration);

        //Assert
        Assert.True(validConfig.IsSuccess);
        Assert.True(validNotJsonConfig.IsSuccess);
        Assert.True(ignoresOverflow.IsSuccess);
        Assert.DoesNotContain("fakeField", ignoresOverflow.Data);

        Assert.True(misssingConfig.IsFailure);
        Assert.True(tooLongConfig.IsFailure);
    }
}
