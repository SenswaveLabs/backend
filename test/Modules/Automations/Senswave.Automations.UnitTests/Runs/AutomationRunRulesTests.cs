using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Runs;
using Xunit;

namespace Senswave.Automations.UnitTests.Runs;

[Trait("Collection", "UnitTests")]
public class AutomationRunRulesTests
{
    private static readonly LimitsOptions Limits = new()
    {
        TriggerCooldownSeconds = 30,
        RunsPerAutomationPerDay = 20,
        RunsPerHomePerDay = 100
    };

    private static readonly DateTime Now = new(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now);

    private static AutomationRunState State(DateTime lastTriggeredAtUtc, DateOnly dayUtc, int count) =>
        new() { LastTriggeredAtUtc = lastTriggeredAtUtc, Daily = new(dayUtc, count) };

    [Fact]
    public void FirstRunIsAllowed() =>
        AssertAllowed(AutomationRunRules.CheckAutomation(AutomationRunState.None, Now, Limits));

    [Fact]
    public void RunInsideCooldownIsBlocked() =>
        AssertBlocked(AutomationRunErrors.Cooldown,
            AutomationRunRules.CheckAutomation(State(Now.AddSeconds(-29), Today, 1), Now, Limits));

    [Fact]
    public void RunWhenCooldownEndsIsAllowed() =>
        AssertAllowed(
            AutomationRunRules.CheckAutomation(State(Now.AddSeconds(-30), Today, 1), Now, Limits));

    [Fact]
    public void RunOverDailyLimitIsBlocked() =>
        AssertBlocked(AutomationRunErrors.AutomationDailyLimit,
            AutomationRunRules.CheckAutomation(State(Now.AddMinutes(-5), Today, 20), Now, Limits));

    [Fact]
    public void NewDayResetsAutomationLimit() =>
        AssertAllowed(
            AutomationRunRules.CheckAutomation(State(Now.AddHours(-13), Today.AddDays(-1), 20), Now, Limits));

    [Fact]
    public void CooldownIsReportedBeforeDailyLimit() =>
        AssertBlocked(AutomationRunErrors.Cooldown,
            AutomationRunRules.CheckAutomation(State(Now.AddSeconds(-1), Today, 20), Now, Limits));

    [Fact]
    public void HomeOverDailyLimitIsBlocked() =>
        AssertBlocked(AutomationRunErrors.HomeDailyLimit, AutomationRunRules.CheckHome(new(Today, 100), Now, Limits));

    [Fact]
    public void HomeUnderDailyLimitIsAllowed() =>
        AssertAllowed(AutomationRunRules.CheckHome(new(Today, 99), Now, Limits));

    [Fact]
    public void NewDayResetsHomeLimit() =>
        AssertAllowed(AutomationRunRules.CheckHome(new(Today.AddDays(-1), 100), Now, Limits));

    private static void AssertAllowed(Senswave.Abstractions.Resulting.Result result) => Assert.True(result.IsSuccess);

    private static void AssertBlocked(Senswave.Abstractions.Resulting.Error reason, Senswave.Abstractions.Resulting.Result result) =>
        Assert.Equal(reason, Assert.Single(result.Errors));
}
