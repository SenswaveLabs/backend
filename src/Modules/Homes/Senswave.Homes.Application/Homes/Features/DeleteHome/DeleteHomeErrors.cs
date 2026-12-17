namespace Senswave.Homes.Application.Homes.Features.DeleteHome;

public class DeleteHomeErrors
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Home not found in the database");

    public static Error AutomationsRemoveFailed => Error.ServerError("HomeAutomationsRemoveFailed",
        "Failed to delete automations of the home. Please try again.");

    public static Error DevicesRemoveFailed => Error.ServerError("HomeDevicesRemoveFailed",
        "Failed to delete devices of the home. Please try again.");
}
