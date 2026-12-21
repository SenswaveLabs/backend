namespace Senswave.Automations.Application.Features.DeleteTrigger;

public static class DeleteTriggerErrors
{
    public static Error AutomationTriggerNotFound => Error.NotFound("AutomationTriggerNotFound",
        "Automation trigger with provided id not found or user has no access to it");

    public static Error DeleteLastTrigger => Error.Validation("DeleteLastTrigger",
        "User can not delete the last trigger of an automation");

    public static Error CanNotDeleteTrigger => Error.ServerError("CanNotDeleteTrigger",
        "Can not perform automation trigger deletion from database");
}
