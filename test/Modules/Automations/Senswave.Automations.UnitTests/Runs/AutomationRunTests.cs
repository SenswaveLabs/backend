using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Runs;
using Xunit;

namespace Senswave.Automations.UnitTests.Runs;

[Trait("Collection", "UnitTests")]
public class AutomationRunTests
{
    private static readonly LimitsOptions Limits = new()
    {
        TriggerCooldownSeconds = 30,
        RunsPerAutomationPerDay = 3,
        RunsPerHomePerDay = 4
    };

    private static readonly DateTime Now = new(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now);

    private readonly Automation _automation = new() { HomesReference = new HomeReference() };

    private AutomationRun Run(DateTime? nowUtc = null) => new(_automation, nowUtc ?? Now, Limits);

    [Fact]
    public void AllowedRunIsCountedOnTheAutomationAndTheHome()
    {
        var run = Run();

        AssertAllowed(run.CheckAutomation());
        AssertAllowed(run.Complete());

        Assert.Equal(Now, _automation.RunState.LastTriggeredAtUtc);
        Assert.Equal(1, _automation.RunState.Daily.CountOn(Today));
        Assert.Equal(1, _automation.HomesReference.DailyRuns.CountOn(Today));
    }

    [Fact]
    public void RunInsideTheCooldownIsBlocked()
    {
        Run().Complete();

        AssertBlocked(AutomationRunErrors.Cooldown, Run(Now.AddSeconds(29)).CheckAutomation());
        AssertAllowed(Run(Now.AddSeconds(30)).CheckAutomation());
    }

    [Fact]
    public void RunOverTheAutomationLimitIsBlockedUntilTheNextDay()
    {
        _automation.RunState = new() { LastTriggeredAtUtc = Now.AddHours(-1), Daily = new(Today, 3) };

        AssertBlocked(AutomationRunErrors.AutomationDailyLimit, Run().CheckAutomation());
        AssertAllowed(Run(Now.AddDays(1)).CheckAutomation());
    }

    [Fact]
    public void RunOverTheHomeLimitIsBlockedAndNotCounted()
    {
        _automation.HomesReference.DailyRuns = new(Today, 4);

        AssertBlocked(AutomationRunErrors.HomeDailyLimit, Run().Complete());

        Assert.Null(_automation.RunState.LastTriggeredAtUtc);
        Assert.Equal(0, _automation.RunState.Daily.CountOn(Today));
        Assert.Equal(4, _automation.HomesReference.DailyRuns.CountOn(Today));
    }

    [Fact]
    public void FirstRunOfANewDayStartsTheCountersAgain()
    {
        _automation.RunState = new() { LastTriggeredAtUtc = Now.AddDays(-1), Daily = new(Today.AddDays(-1), 3) };
        _automation.HomesReference.DailyRuns = new(Today.AddDays(-1), 4);

        AssertAllowed(Run().Complete());

        Assert.Equal(new DailyRuns(Today, 1), _automation.RunState.Daily);
        Assert.Equal(new DailyRuns(Today, 1), _automation.HomesReference.DailyRuns);
    }

    private static void AssertAllowed(Senswave.Abstractions.Resulting.Result result) => Assert.True(result.IsSuccess);

    private static void AssertBlocked(Senswave.Abstractions.Resulting.Error reason, Senswave.Abstractions.Resulting.Result result) =>
        Assert.Equal(reason, Assert.Single(result.Errors));
}
