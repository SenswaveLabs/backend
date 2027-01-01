namespace Senswave.Automations.Domain.Runs;

public static class AutomationRunErrors
{
    public static Error AutomationNotFound =>
        Error.NotFound("AutomationNotFound", "The automation no longer exists.");

    public static Error Disabled =>
        Error.Failure("AutomationDisabled", "The automation is disabled.");

    public static Error Incomplete =>
        Error.Conflict("AutomationIncomplete", "An automation needs at least one trigger and one result to be enabled.");

    public static Error NoTrigger =>
        Error.NotFound("NoTrigger", "The automation has no trigger on the operation.");

    public static Error InvalidTrigger =>
        Error.Failure("InvalidTrigger", "The stored trigger cannot be created.");

    public static Error ValueNotChanged =>
        Error.Failure("ValueNotChanged", "The value is the same as the last one.");

    public static Error ConditionsNotMet =>
        Error.Failure("ConditionsNotMet", "Not all conditions of the automation are met.");

    public static Error ConditionValueMissing =>
        Error.Failure("ConditionValueMissing", "The operation of a condition has no last value.");

    public static Error InvalidCondition =>
        Error.Failure("InvalidCondition", "The stored condition cannot be created.");

    public static Error Cooldown =>
        Error.Failure("Cooldown", "The automation ran too recently.");

    public static Error AutomationDailyLimit =>
        Error.Failure("AutomationDailyLimit", "The automation reached its daily run limit.");

    public static Error HomeDailyLimit =>
        Error.Failure("HomeDailyLimit", "The home reached its daily run limit.");
}
