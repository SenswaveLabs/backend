//using System.Text.Json;
//using Microsoft.Extensions.Logging;
//using Moq;
//using Senswave.Automations.Application.Services;
//using Senswave.Automations.Domain.Enums;
//using Senswave.Automations.Domain.ValueObjects;
//using Xunit;

//namespace Senswave.Automations.UnitTests.Automations.Validation;

//[Trait("Collection", "UnitTests")]
//public class TextTests
//{
//    [Fact]
//    public async Task ValidateTextCondition()
//    {
//        var mockLogger = Mock.Of<ILogger<AutomationConditionValidator>>()!;
//        var validator = new AutomationConditionValidator(mockLogger);

//        var validJson = ToCondition("{\"requiredValue\":  \"(12,13,21)\"}");
        
//        var inValidJsonKey = ToCondition("{\"mustValue\":  \"(12,13,21)\"}");
//        var inValidValueType = ToCondition("{\"mustValue\":  123}");

//        var valid = await validator.Validate([validJson], new CancellationToken());
//        var inValid1 = await validator.Validate([inValidJsonKey], new CancellationToken());
//        var inValid2 = await validator.Validate([inValidValueType], new CancellationToken());
        
//        Assert.True(valid.IsSuccess);
//        Assert.False(inValid1.IsSuccess);
//        Assert.False(inValid2.IsSuccess);
//    }
    
//    private AutomationCondition ToCondition(string config)
//        => new AutomationCondition
//        {
//            OperationId = Guid.NewGuid(),
//            ConditionConfiguration = JsonDocument.Parse(config),
//            ConditionType = AutomationConditionType.TextCondition
//        };
//}