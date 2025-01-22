//using System.Text.Json;
//using Microsoft.Extensions.Logging;
//using Moq;
//using Senswave.Automations.Application.Services;
//using Senswave.Automations.Domain.Enums;
//using Senswave.Automations.Domain.ValueObjects;

//using Xunit;

//namespace Senswave.Automations.UnitTests.Automations.Validation;

//[Trait("Collection", "UnitTests")]
//public class BooleanTests
//{
//    [Fact]
//    public async Task ValidateBooleanCondition()
//    {
//        // Arrange
//        var mockLogger = Mock.Of<ILogger<AutomationConditionValidator>>()!;
//        var validator = new AutomationConditionValidator(mockLogger);
        
//        var correctTrueJson = ToCondition("{\"isOn\":  true}");
//        var correctFalseJson = ToCondition("{\"isOn\":  false}");
        
//        var inCorrectTrueJson = ToCondition("{\"isOkey\":  true}");
//        var inCorrectFalseJson = ToCondition("{\"isOkey\":  false}");
//        var inCorrectJsonValue = ToCondition("{\"isOn\": \"badConfig\"}");
        
        
//        // Act
//        var valid = await validator.Validate([correctTrueJson, correctFalseJson], new CancellationToken());
//        var inValid1 = await validator.Validate([inCorrectTrueJson], new CancellationToken());
//        var inValid2 = await validator.Validate([inCorrectFalseJson], new CancellationToken());
//        var inValid3 = await validator.Validate([inCorrectJsonValue], new CancellationToken());
//        var inValid4 = await validator.Validate([correctTrueJson, correctFalseJson, inCorrectJsonValue], new CancellationToken());
        
//        // Assert
//        Assert.True(valid.IsSuccess);
//        Assert.False(inValid1.IsSuccess);
//        Assert.False(inValid2.IsSuccess);
//        Assert.False(inValid3.IsSuccess);
//        Assert.False(inValid4.IsSuccess);
//    }

    
//    private AutomationCondition ToCondition(string config)
//        => new AutomationCondition
//        {
//            ConditionConfiguration = JsonDocument.Parse(config),
//            ConditionType = AutomationConditionType.BooleanCondition,
//            OperationId = Guid.NewGuid()
//        };
//}