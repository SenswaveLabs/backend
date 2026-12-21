using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Runs;
using Xunit;

namespace Senswave.Automations.UnitTests.Runs;

[Trait("Collection", "UnitTests")]
public class AutomationRunOutcomesTests
{
    public static TheoryData<Error, AutomationRunOutcome?> Errors => new()
    {
        { AutomationRunErrors.AutomationNotFound, null },
        { AutomationRunErrors.NoTrigger, null },
        { AutomationRunErrors.ValueNotChanged, null },
        { AutomationRunErrors.ConditionsNotMet, AutomationRunOutcome.NotExecuted },
        { AutomationRunErrors.Disabled, AutomationRunOutcome.Skipped },
        { AutomationRunErrors.Cooldown, AutomationRunOutcome.Skipped },
        { AutomationRunErrors.AutomationDailyLimit, AutomationRunOutcome.Skipped },
        { AutomationRunErrors.HomeDailyLimit, AutomationRunOutcome.Skipped },
        { AutomationRunErrors.ConditionValueMissing, AutomationRunOutcome.Failed },
        { AutomationRunErrors.InvalidCondition, AutomationRunOutcome.Failed },
        { AutomationRunErrors.InvalidTrigger, AutomationRunOutcome.Failed },
        { Error.Unknown, AutomationRunOutcome.Failed }
    };

    [Fact]
    public void SuccessfulRunIsExecuted()
    {
        // Act
        var outcome = AutomationRunOutcomes.From(Result.Success());

        // Assert
        Assert.Equal(AutomationRunOutcome.Executed, outcome);
    }

    [Theory]
    [MemberData(nameof(Errors))]
    public void FailedRunMapsByItsFirstError(Error error, AutomationRunOutcome? expected)
    {
        // Act
        var outcome = AutomationRunOutcomes.From(Result.Failure(error));

        // Assert
        Assert.Equal(expected, outcome);
    }
}
