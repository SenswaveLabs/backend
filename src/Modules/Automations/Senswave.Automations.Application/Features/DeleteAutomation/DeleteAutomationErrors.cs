namespace Senswave.Automations.Application.Features.DeleteAutomation;

public static class DeleteAutomationErrors
{
    public static Error CanNotDeleteAutomation => Error.Failure("CanNotDeleteAutomation",
        "Can not perform automation deletion due to problem with database");

    public static Error CanNotDeleteHomeReference => Error.Failure("CanNotDeleteHomeReference",
        "Can not delete home reference due to problem with database");
}
