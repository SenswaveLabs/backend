using Senswave.Automations.Domain.Enums;
using System.Text.Json.Nodes;
using Xunit;
using static Senswave.Automations.UnitTests.Conditions.ConditionTestData;

namespace Senswave.Automations.UnitTests.Conditions;

[Trait("Collection", "UnitTests")]
public class OptionConditionTests
{
    [Fact]
    public void MatchesAnyListedOption()
    {
        var condition = Create(ConditionType.Option, new JsonObject { ["values"] = new JsonArray("Eco", "Comfort") });
        Assert.True(condition.Check(JsonValue.Create("Eco")));
        Assert.True(condition.Check(JsonValue.Create("Comfort")));
        Assert.False(condition.Check(JsonValue.Create("Boost")));
        Assert.False(condition.Check(JsonValue.Create(1)));
    }

    [Theory]
    [MemberData(nameof(InvalidConfigurations))]
    public async Task RequiresOneOrMoreDistinctNames(JsonObject configuration)
    {
        var condition = Create(ConditionType.Option, configuration);
        Assert.True((await condition.Validate(CancellationToken.None)).IsFailure);
    }

    public static TheoryData<JsonObject> InvalidConfigurations => [
        [],
        new JsonObject { ["values"] = new JsonArray() },
        new JsonObject { ["values"] = new JsonArray("Eco", "Eco") },
        new JsonObject { ["values"] = new JsonArray("") },
    ];

    [Fact]
    public void AllowsOptionsAndChecksEveryName()
    {
        var condition = Create(ConditionType.Option, new JsonObject { ["values"] = new JsonArray("Eco", "Comfort") });
        Assert.Equal(["Options"], condition.AllowedOperationTypes);
        Assert.Equal(["Eco", "Comfort"], condition.ValuesToCheck.Select(x => x.GetValue<string>()));
    }
}
