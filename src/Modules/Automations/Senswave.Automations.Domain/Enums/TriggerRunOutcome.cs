namespace Senswave.Automations.Domain.Enums;

public enum TriggerRunOutcome
{
    NotChanged,

    ConditionsNotMet,

    Allowed,
    Cooldown,
    AutomationDailyLimit,
    HomeDailyLimit
}
