using Senswave.Automations.Domain.Enums;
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

    [Fact]
    public void FirstRunIsAllowed() =>
        Assert.Equal(TriggerRunOutcome.Allowed, AutomationRunRules.CheckAutomation(null, null, 0, Now, Limits));

    [Fact]
    public void RunInsideCooldownIsBlocked() =>
        Assert.Equal(TriggerRunOutcome.Cooldown,
            AutomationRunRules.CheckAutomation(Now.AddSeconds(-29), Today, 1, Now, Limits));

    [Fact]
    public void RunWhenCooldownEndsIsAllowed() =>
        Assert.Equal(TriggerRunOutcome.Allowed,
            AutomationRunRules.CheckAutomation(Now.AddSeconds(-30), Today, 1, Now, Limits));

    [Fact]
    public void RunOverDailyLimitIsBlocked() =>
        Assert.Equal(TriggerRunOutcome.AutomationDailyLimit,
            AutomationRunRules.CheckAutomation(Now.AddMinutes(-5), Today, 20, Now, Limits));

    [Fact]
    public void NewDayResetsAutomationLimit() =>
        Assert.Equal(TriggerRunOutcome.Allowed,
            AutomationRunRules.CheckAutomation(Now.AddHours(-13), Today.AddDays(-1), 20, Now, Limits));

    [Fact]
    public void CooldownIsReportedBeforeDailyLimit() =>
        Assert.Equal(TriggerRunOutcome.Cooldown,
            AutomationRunRules.CheckAutomation(Now.AddSeconds(-1), Today, 20, Now, Limits));

    [Fact]
    public void HomeOverDailyLimitIsBlocked() =>
        Assert.Equal(TriggerRunOutcome.HomeDailyLimit, AutomationRunRules.CheckHome(Today, 100, Now, Limits));

    [Fact]
    public void HomeUnderDailyLimitIsAllowed() =>
        Assert.Equal(TriggerRunOutcome.Allowed, AutomationRunRules.CheckHome(Today, 99, Now, Limits));

    [Fact]
    public void NewDayResetsHomeLimit() =>
        Assert.Equal(TriggerRunOutcome.Allowed, AutomationRunRules.CheckHome(Today.AddDays(-1), 100, Now, Limits));
}
