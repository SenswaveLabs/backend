using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Triggers;
using Xunit;

namespace Senswave.Automations.UnitTests.Runs;

[Trait("Collection", "UnitTests")]
public class GetTriggerToFireTests
{
    private static readonly TriggerFactory Factory = new();
    private static readonly Guid Operation = Guid.NewGuid();

    private static Automation AutomationWith(TriggerType type, bool isEnabled = true) => new()
    {
        IsEnabled = isEnabled,
        Triggers = [new AutomationTrigger { Type = type, OperationId = Operation }]
    };

    [Fact]
    public void ReturnsTheTriggerOnTheOperation()
    {
        var result = AutomationWith(TriggerType.Operation).GetTriggerToFire(Operation, Factory);

        Assert.True(result.IsSuccess);
        Assert.Equal(Operation, result.Data.OperationId);
    }

    [Fact]
    public void DisabledAutomationHasNoTriggerToFire()
    {
        var result = AutomationWith(TriggerType.Operation, isEnabled: false).GetTriggerToFire(Operation, Factory);

        Assert.Equal(AutomationRunErrors.Disabled, Assert.Single(result.Errors));
    }

    [Fact]
    public void AutomationWithoutTriggerOnTheOperationHasNoTriggerToFire()
    {
        var result = AutomationWith(TriggerType.Operation).GetTriggerToFire(Guid.NewGuid(), Factory);

        Assert.Equal(AutomationRunErrors.NoTrigger, Assert.Single(result.Errors));
    }

    [Fact]
    public void TriggerThatCannotBeCreatedIsNotFired()
    {
        var result = AutomationWith(TriggerType.Invalid).GetTriggerToFire(Operation, Factory);

        Assert.Equal(AutomationRunErrors.InvalidTrigger, Assert.Single(result.Errors));
    }
}
