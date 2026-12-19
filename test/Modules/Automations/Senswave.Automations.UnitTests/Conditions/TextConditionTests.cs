using Senswave.Automations.Domain;
using Senswave.Automations.Domain.Enums;
using System.Text.Json.Nodes;
using Xunit;
using static Senswave.Automations.UnitTests.Conditions.ConditionTestData;

namespace Senswave.Automations.UnitTests.Conditions;

[Trait("Collection", "UnitTests")]
public class TextConditionTests
{
    [Fact]
    public void ChecksExactText()
    {
        var condition = Create(ConditionType.Text, new JsonObject { ["value"] = "żółć" });
        Assert.True(condition.Check(JsonValue.Create("żółć")));
        Assert.False(condition.Check(JsonValue.Create("zolc")));
        Assert.False(condition.Check(JsonValue.Create(1)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(AutomationValueLimits.MaxTextLength + 1)]
    public async Task RejectsEmptyOrTooLongValue(int length)
    {
        var condition = Create(ConditionType.Text, new JsonObject { ["value"] = new string('a', length) });
        Assert.True((await condition.Validate(CancellationToken.None)).IsFailure);
    }

    [Fact]
    public async Task AcceptsValueOfMaximumLength()
    {
        var condition = Create(ConditionType.Text, new JsonObject { ["value"] = new string('a', AutomationValueLimits.MaxTextLength) });
        Assert.True((await condition.Validate(CancellationToken.None)).IsSuccess);
    }

    [Fact]
    public void AllowsTextAndHexColor()
    {
        var condition = Create(ConditionType.Text, new JsonObject { ["value"] = "#FF0000" });
        Assert.Equal(["Text", "HexColor"], condition.AllowedOperationTypes);
    }
}
