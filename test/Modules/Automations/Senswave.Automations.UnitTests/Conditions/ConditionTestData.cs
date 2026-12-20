using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using System.Text.Json.Nodes;
using Xunit;

namespace Senswave.Automations.UnitTests.Conditions;

internal static class ConditionTestData
{
    public static readonly ConditionFactory Factory = new();

    public static AutomationCondition Entity(ConditionType type, JsonObject configuration) => new()
    {
        OperationId = Guid.NewGuid(),
        Type = type,
        Configuration = configuration
    };

    public static ICondition Create(ConditionType type, JsonObject configuration)
    {
        var result = Factory.Create(Entity(type, configuration));
        Assert.True(result.IsSuccess);
        return result.Data;
    }
}
