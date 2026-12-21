using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Triggers.Types.Operation;
using System.Text.Json.Nodes;
using Xunit;

namespace Senswave.Automations.UnitTests.Triggers;

[Trait("Collection", "UnitTests")]
public class OperationTriggerTests
{
    private readonly AutomationTrigger _entity = new() { Type = TriggerType.Operation, OperationId = Guid.NewGuid() };

    private OperationTrigger Trigger => new(_entity, new OperationTriggerConfiguration { OperationId = _entity.OperationId!.Value });

    [Fact]
    public void FirstValueFiresWhenTheOperationHadNoValue()
    {
        Trigger.SetInitialValue(null);

        Assert.True(Trigger.TryFire(JsonValue.Create(true)));
    }

    [Fact]
    public void ValueThatWasAlreadyThereDoesNotFire()
    {
        Trigger.SetInitialValue(JsonValue.Create(true));

        Assert.False(Trigger.TryFire(JsonValue.Create(true)));
    }

    [Fact]
    public void ChangedValueFiresAndIsRemembered()
    {
        Trigger.SetInitialValue(JsonValue.Create(21.5));

        Assert.True(Trigger.TryFire(JsonValue.Create(22)));
        Assert.False(Trigger.TryFire(JsonValue.Create(22)));
        Assert.Equal("22", _entity.LastValue);
    }

    [Fact]
    public void NumbersWithTheSameValueAreEqual()
    {
        Trigger.SetInitialValue(JsonValue.Create(1.0));

        Assert.False(Trigger.TryFire(JsonValue.Create(1)));
    }

    [Fact]
    public void TextIsComparedWithItsQuotes()
    {
        Trigger.SetInitialValue(JsonValue.Create("Heat"));

        Assert.False(Trigger.TryFire(JsonValue.Create("Heat")));
        Assert.True(Trigger.TryFire(JsonValue.Create("Cool")));
    }
}
