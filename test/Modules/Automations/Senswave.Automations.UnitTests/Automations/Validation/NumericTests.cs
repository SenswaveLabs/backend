//using System.Text.Json;
//using Microsoft.Extensions.Logging;
//using Moq;
//using Senswave.Automations.Application.Services;
//using Senswave.Automations.Domain.Enums;
//using Senswave.Automations.Domain.ValueObjects;
//using Xunit;

//namespace Senswave.Automations.UnitTests.Automations.Validation;

//[Trait("Collection", "UnitTests")]
//public class NumericTests
//{
//    [Fact]
//    public async Task ValidateNumericCondition()
//    {
//        var mockLogger = Mock.Of<ILogger<AutomationConditionValidator>>()!;
//        var validator = new AutomationConditionValidator(mockLogger);
        
//        var validJson = ToCondition("{\"minValue\":  37, \"maxValue\":  38}");
//        var onlyMaxValueProvided = ToCondition("{\"maxValue\":  37}");
//        var onlyMinValueProvided = ToCondition("{\"minValue\":  21}");

//        var invalidJson = ToCondition("{\"mValue\":  12, \"bigValue\":  13}");
//        var maxAndMinValueMixed = ToCondition("{\"minValue\":  38, \"maxValue\":  37}");

//        var valid = await validator.Validate([validJson, onlyMaxValueProvided, onlyMinValueProvided],
//            new CancellationToken());

//        var inValid1 = await validator.Validate([invalidJson], new CancellationToken());
//        var inValid2 = await validator.Validate([maxAndMinValueMixed], new CancellationToken());
        
//        // Assert.True(valid.IsSuccess);
//        Assert.False(inValid1.IsSuccess);
//        Assert.False(inValid2.IsSuccess);
//    }

//    private AutomationCondition ToCondition(string config)
//        => new AutomationCondition
//        {
//            OperationId = Guid.NewGuid(),
//            ConditionConfiguration = JsonDocument.Parse(config),
//            ConditionType = AutomationConditionType.NumberCondition
//        };


//}