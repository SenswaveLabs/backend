namespace Senswave.Automations.Domain.Enums;

/// <summary>What happened when a trigger received a value.</summary>
public enum TriggerRunOutcome
{
    /// <summary>The value is the same as the last one, so the trigger did not fire.</summary>
    NotChanged,

    /// <summary>The trigger fired but not all conditions are met.</summary>
    ConditionsNotMet,

    Allowed,
    Cooldown,
    AutomationDailyLimit,
    HomeDailyLimit
}
