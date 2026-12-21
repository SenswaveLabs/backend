namespace Senswave.Automations.Domain.Runs;

public static class AutomationRunOutcomes
{
    /// <summary>
    /// Maps the result of one automation run to its outcome. Returns <c>null</c> when the trigger
    /// did not fire: the automation is gone, has no trigger on the operation or the value did not
    /// change. Such events are not runs, so they are not counted.
    /// </summary>
    public static AutomationRunOutcome? From(Result run)
    {
        if (run.IsSuccess)
            return AutomationRunOutcome.Executed;

        return run.Errors.FirstOrDefault()?.Code switch
        {
            "AutomationNotFound" or "NoTrigger" or "ValueNotChanged" => null,
            "ConditionsNotMet" => AutomationRunOutcome.NotExecuted,
            "AutomationDisabled" or "Cooldown" or "AutomationDailyLimit" or "HomeDailyLimit" => AutomationRunOutcome.Skipped,
            _ => AutomationRunOutcome.Failed
        };
    }
}
