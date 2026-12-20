namespace Senswave.Automations.Application.Services;

public static class AutomationValueErrors
{
    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Operation with provided id does not found in the database");

    public static Error InvalidConditionConfiguration =>
        Error.Validation("InvalidConditionConfiguration", "Condition configuration is not valid.");

    public static Error InvalidResultConfiguration =>
        Error.Validation("InvalidResultConfiguration", "Result configuration is not valid.");

    public static Error InvalidTriggerConfiguration =>
        Error.Validation("InvalidTriggerConfiguration", "Trigger configuration is not valid.");

    public static Error ConditionNotSupportedForOperation =>
        Error.Validation("ConditionNotSupportedForOperation", "Condition type does not fit the operation type.");

    public static Error ValueNotAcceptedByOperation =>
        Error.Validation("ValueNotAcceptedByOperation", "The operation does not accept the provided value.");
}
