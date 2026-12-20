using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Triggers.Types.Operation;
using Xunit;

namespace Senswave.Automations.UnitTests.Triggers;

[Trait("Collection", "UnitTests")]
public class OperationTriggerTests
{
    private static OperationTrigger Trigger(Guid? operationId) =>
        new(new AutomationTrigger { Type = TriggerType.Operation, OperationId = operationId }, new OperationTriggerConfiguration());

    [Fact]
    public async Task ValidatesWithOperation()
    {
        Assert.True((await Trigger(Guid.NewGuid()).Validate(CancellationToken.None)).IsSuccess);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FailsWithoutOperation(bool emptyGuid)
    {
        Assert.True((await Trigger(emptyGuid ? Guid.Empty : null).Validate(CancellationToken.None)).IsFailure);
    }

    [Fact]
    public void ExposesTypeAndOperation()
    {
        var id = Guid.NewGuid();
        var trigger = Trigger(id);
        Assert.Equal(TriggerType.Operation, trigger.Type);
        Assert.Equal(id, trigger.OperationId);
        Assert.Equal(id, trigger.ToEntity().OperationId);
    }
}
