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

    [Theory]
    [MemberData(nameof(MissingOrNonBooleanValues))]
    public void RequiresTrueOrFalse(JsonObject configuration)
    {
        // Act
        var result = Factory.Create(Entity(ConditionType.Boolean, configuration));

        // Assert
        Assert.True(result.IsFailure);
    }

    public static TheoryData<JsonObject> MissingOrNonBooleanValues => [
        [],
        new JsonObject { ["value"] = null },
        new JsonObject { ["value"] = "true" },
    ];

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
