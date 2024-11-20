using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senswave.Devices.UnitTests.Operations.Types.Integer;

[Trait("Collection", "UnitTests")]
public class ValidationTests
{
    [Fact]
    public async Task ValidateIntegerOperation()
    {
        // Arange
        var mockLogger = Mock.Of<ILogger<OperationConfigurationValidator>>()!;
        var validator = new OperationConfigurationValidator(mockLogger);

        var validOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"numericTypeCheck\": false}";
        var validRangedOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true, \"numericTypeCheck\": true, \"minValue\": 0, \"maxValue\": 123}";
        var validNotJsonOperationConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": false, \"numericTypeCheck\": true, \"minValue\": 0, \"maxValue\": 123}";
        var ingnoresOverflowConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": true,  \"fakeField2\": true}";

        var missingEntryInOperationConfiguration = "{\"isJson\": true}";
        var tooLongConfigurationConfiguration = "{\"jsonFieldName\": [\"tolongfieldnametopersistindatbaseforoperation\"],\"isJson\": true}";
        var invalidRangedConfiguration = "{\"jsonFieldName\": [\"value\"], \"isJson\": false, \"numericTypeCheck\": true, \"minValue\": 0}";
        var invalidRangedConfiguration2 = "{\"jsonFieldName\": [\"value\"], \"isJson\": false, \"numericTypeCheck\": true, \"minValue\": 0, \"maxValue\": -123}";

        //Act
        var validConfig = await validator.Validate(OperationType.NumberValue, validOperationConfiguration);
        var validNotJsonConfig = await validator.Validate(OperationType.NumberValue, validNotJsonOperationConfiguration);
        var validRanged = await validator.Validate(OperationType.NumberValue, validRangedOperationConfiguration);

        var misssingConfig = await validator.Validate(OperationType.NumberValue, missingEntryInOperationConfiguration);
        var tooLongConfig = await validator.Validate(OperationType.NumberValue, tooLongConfigurationConfiguration);
        var ignoresOverflow = await validator.Validate(OperationType.NumberValue, ingnoresOverflowConfiguration);
        var invalidRanged = await validator.Validate(OperationType.NumberValue, invalidRangedConfiguration);
        var invalidRanged2 = await validator.Validate(OperationType.NumberValue, invalidRangedConfiguration2);

        //Assert
        Assert.True(validConfig.IsSuccess);
        Assert.True(validNotJsonConfig.IsSuccess);
        Assert.True(validRanged.IsSuccess);
        Assert.True(ignoresOverflow.IsSuccess);
        Assert.DoesNotContain("fakeField2", ignoresOverflow.Data);

        Assert.True(misssingConfig.IsFailure);
        Assert.True(tooLongConfig.IsFailure);
        Assert.True(invalidRanged.IsFailure);
        Assert.True(invalidRanged2.IsFailure);
    }
}
