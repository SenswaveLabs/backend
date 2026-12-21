using Senswave.Automations.Domain.Options;

namespace Senswave.Automations.Domain.Runs;

public static class AutomationRunRules
{
    public static Result CheckAutomation(AutomationRunState state, DateTime nowUtc, LimitsOptions limits)
    {
        if (state.IsCoolingDown(nowUtc, limits.TriggerCooldownSeconds))
            return Result.Failure(AutomationRunErrors.Cooldown);

        if (state.Daily.IsAtLimit(DateOnly.FromDateTime(nowUtc), limits.RunsPerAutomationPerDay))
            return Result.Failure(AutomationRunErrors.AutomationDailyLimit);

        return Result.Success();
    }

    public static Result CheckHome(DailyRuns runs, DateTime nowUtc, LimitsOptions limits)
    {
        if (runs.IsAtLimit(DateOnly.FromDateTime(nowUtc), limits.RunsPerHomePerDay))
            return Result.Failure(AutomationRunErrors.HomeDailyLimit);

        return Result.Success();
    }
}
