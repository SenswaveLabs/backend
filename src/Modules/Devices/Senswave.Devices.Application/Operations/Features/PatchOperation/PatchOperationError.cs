namespace Senswave.Devices.Application.Operations.Features.PatchOperation;

public class PatchOperationError
{
    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Operation with provided id not found in the database");
    
    public static Error DeviceNotFound =>
        Error.NotFound("DeviceNotFound", "Device with provided id not found in the database");

    public static Error HomeConflict =>
        Error.Conflict("HomeConflict", "Device with provided id does not belong to previous home");
    
    public static Error PreviousSubscriptionNotFound =>
        Error.ServerError("PreviousSubscriptionNotFound", "Server can not found subscription");

}