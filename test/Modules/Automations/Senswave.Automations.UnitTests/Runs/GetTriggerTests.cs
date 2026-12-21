using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Triggers;
using Xunit;

namespace Senswave.Automations.UnitTests.Runs;

[Trait("Collection", "UnitTests")]
public class GetTriggerTests
{
    private static readonly TriggerFactory Factory = new();
    private static readonly Guid Operation = Guid.NewGuid();

    private static Automation AutomationWith(TriggerType type) => new()
    {
        Triggers = [new AutomationTrigger { Type = type, OperationId = Operation }]
    };

    [Fact]
    public void ReturnsTheTriggerOnTheOperation()
    {
        var result = AutomationWith(TriggerType.Operation).GetTrigger(Operation, Factory);

        Assert.True(result.IsSuccess);
        Assert.Equal(Operation, result.Data.OperationId);
    }

    [Fact]
    public void AutomationWithoutTriggerOnTheOperationFails()
    {
        var result = AutomationWith(TriggerType.Operation).GetTrigger(Guid.NewGuid(), Factory);

        Assert.Equal(AutomationRunErrors.NoTrigger, Assert.Single(result.Errors));
    }

    [Fact]
    public void TriggerThatCannotBeCreatedFails()
    {
        var result = AutomationWith(TriggerType.Invalid).GetTrigger(Operation, Factory);

        Assert.Equal(AutomationRunErrors.InvalidTrigger, Assert.Single(result.Errors));
    }
}
