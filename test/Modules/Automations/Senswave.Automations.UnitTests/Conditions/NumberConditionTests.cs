using Senswave.Automations.Domain.Enums;
using System.Text.Json.Nodes;
using Xunit;
using static Senswave.Automations.UnitTests.Conditions.ConditionTestData;

namespace Senswave.Automations.UnitTests.Conditions;

[Trait("Collection", "UnitTests")]
public class NumberConditionTests
{
    [Theory]
    [InlineData(20, true)]
    [InlineData(22.5, true)]
    [InlineData(25, true)]
    [InlineData(19.99, false)]
    [InlineData(25.01, false)]
    public void ChecksInclusiveRange(double value, bool expected)
    {
        // Arrange
        var condition = Create(ConditionType.Number, new JsonObject { ["min"] = 20, ["max"] = 25 });

        // Act & Assert
        Assert.Equal(expected, condition.Check(JsonValue.Create(value)));
    }

    [Fact]
    public void RejectsNonNumbers()
    {
        var condition = Create(ConditionType.Number, new JsonObject { ["min"] = 20, ["max"] = 25 });
        Assert.False(condition.Check(JsonValue.Create("22")));
    }

    [Theory]
    [MemberData(nameof(InvalidConfigurations))]
    public async Task RequiresBothBoundsWithMinBelowMax(JsonObject configuration)
    {
        // Arrange
        var condition = Create(ConditionType.Number, configuration);

        // Act
        var result = await condition.Validate(CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }

    public static TheoryData<JsonObject> InvalidConfigurations => [
        new JsonObject { ["min"] = 20 },
        new JsonObject { ["max"] = 20 },
        new JsonObject { ["min"] = 20, ["max"] = 20 },
        new JsonObject { ["min"] = 25, ["max"] = 20 },
    ];

    [Fact]
    public void AllowsNumberAndIntegerAndChecksBothBounds()
    {
        var condition = Create(ConditionType.Number, new JsonObject { ["min"] = 20, ["max"] = 25 });
        Assert.Equal(["Number", "Integer"], condition.AllowedOperationTypes);
        Assert.Equal([20d, 25d], condition.ValuesToCheck.Select(x => x.GetValue<double>()));
    }
}
