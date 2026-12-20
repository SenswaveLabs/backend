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
        DateTime? lastTriggeredAtUtc, DateOnly? runsDayUtc, int runsToday, DateTime nowUtc, LimitsOptions limits)
    {
        if (lastTriggeredAtUtc is { } last && last > nowUtc.AddSeconds(-limits.TriggerCooldownSeconds))
            return TriggerRunOutcome.Cooldown;

        if (runsDayUtc == DateOnly.FromDateTime(nowUtc) && runsToday >= limits.RunsPerAutomationPerDay)
            return TriggerRunOutcome.AutomationDailyLimit;

        return TriggerRunOutcome.Allowed;
    }

    public static TriggerRunOutcome CheckHome(DateOnly? runsDayUtc, int runsToday, DateTime nowUtc, LimitsOptions limits)
    {
        if (runsDayUtc == DateOnly.FromDateTime(nowUtc) && runsToday >= limits.RunsPerHomePerDay)
            return TriggerRunOutcome.HomeDailyLimit;

        return TriggerRunOutcome.Allowed;
    }
}
