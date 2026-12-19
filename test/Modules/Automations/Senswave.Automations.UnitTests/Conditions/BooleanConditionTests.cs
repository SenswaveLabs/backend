using Senswave.Automations.Domain.Enums;
using System.Text.Json.Nodes;
using Xunit;
using static Senswave.Automations.UnitTests.Conditions.ConditionTestData;

namespace Senswave.Automations.UnitTests.Conditions;

[Trait("Collection", "UnitTests")]
public class BooleanConditionTests
{
    [Fact]
    public void ChecksOnlyMatchingBooleans()
    {
        // Arrange
        var isOn = Create(ConditionType.Boolean, new JsonObject { ["value"] = true });
        var isOff = Create(ConditionType.Boolean, new JsonObject { ["value"] = false });

        // Act & Assert
        Assert.True(isOn.Check(JsonValue.Create(true)));
        Assert.False(isOn.Check(JsonValue.Create(false)));
        Assert.True(isOff.Check(JsonValue.Create(false)));
        Assert.False(isOn.Check(JsonValue.Create("true")));
    }

    [Fact]
    public async Task RequiresValue()
    {
        // Arrange
        var condition = Create(ConditionType.Boolean, []);

        // Act
        var result = await condition.Validate(CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public void AllowsBooleanOperationsAndChecksItsValue()
    {
        // Arrange
        var condition = Create(ConditionType.Boolean, new JsonObject { ["value"] = true });

        // Assert
        Assert.Equal(["Boolean"], condition.AllowedOperationTypes);
        Assert.True(condition.ValuesToCheck.Single().GetValue<bool>());
    }
}
