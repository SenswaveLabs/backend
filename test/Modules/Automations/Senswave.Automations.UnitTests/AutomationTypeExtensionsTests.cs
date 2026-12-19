using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Extensions;
using Xunit;

namespace Senswave.Automations.UnitTests;

[Trait("Collection", "UnitTests")]
public class AutomationTypeExtensionsTests
{
    [Theory]
    [InlineData("Boolean", ConditionType.Boolean)]
    [InlineData("Number", ConditionType.Number)]
    [InlineData("Text", ConditionType.Text)]
    [InlineData("Option", ConditionType.Option)]
    [InlineData("", ConditionType.Empty)]
    [InlineData("BooleanCondition", ConditionType.Invalid)]
    public void ParsesConditionTypes(string value, ConditionType expected) =>
        Assert.Equal(expected, value.ToConditionType());

    [Theory]
    [InlineData("Operation", ResultType.Operation)]
    [InlineData("", ResultType.Empty)]
    [InlineData("Webhook", ResultType.Invalid)]
    public void ParsesResultTypes(string value, ResultType expected) =>
        Assert.Equal(expected, value.ToResultType());
}
