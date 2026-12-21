using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Domain.Runs;

/// <summary>
/// One attempt to run an automation because a trigger received a value. The caller holds the lock
/// on the automation for all steps, and the lock on its home for <see cref="Complete"/>, so the
/// state that the rules read cannot change between the check and the write.
/// </summary>
public sealed class AutomationRun(Automation automation, DateTime nowUtc, LimitsOptions limits)
{
    public Result CheckAutomation() => AutomationRunRules.CheckAutomation(automation.RunState, nowUtc, limits);

    public Result Complete()
    {
        var home = automation.HomesReference;
        var allowed = AutomationRunRules.CheckHome(home.DailyRuns, nowUtc, limits);

        if (allowed.IsFailure)
            return allowed;

        automation.RunState = automation.RunState.RegisterRun(nowUtc);
        home.DailyRuns = home.DailyRuns.Register(DateOnly.FromDateTime(nowUtc));

        return Result.Success();
    }
}
