using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Domain.Runs;

/// <summary>
/// Limits for automation runs. The database applies the same rules atomically; these methods
/// name the reason when a run is blocked.
/// </summary>
public static class AutomationRunRules
{
    public static TriggerRunOutcome CheckAutomation(
        AutomationRunState state, DateTime nowUtc, LimitsOptions limits)
    {
        if (state.IsCoolingDown(nowUtc, limits.TriggerCooldownSeconds))
            return TriggerRunOutcome.Cooldown;

        if (state.Daily.IsAtLimit(DateOnly.FromDateTime(nowUtc), limits.RunsPerAutomationPerDay))
            return TriggerRunOutcome.AutomationDailyLimit;

        return TriggerRunOutcome.Allowed;
    }

    public static TriggerRunOutcome CheckHome(DailyRuns runs, DateTime nowUtc, LimitsOptions limits)
    {
        if (runs.IsAtLimit(DateOnly.FromDateTime(nowUtc), limits.RunsPerHomePerDay))
            return TriggerRunOutcome.HomeDailyLimit;

        return TriggerRunOutcome.Allowed;
    }
}
