namespace Senswave.Devices.Application.Devices.Features.UpdateDevice;

public class UpdateDeviceErrors
{
    public static Error FailedToUpdate => Error.Failure("FailedToUpdate");

    public static Error HomeNotFound =>
        Error.NotFound("HomeNotFound", "Home with provided id not found in the database.");

    public static Error BrokerNotAssigned =>
        Error.Conflict("BrokerNotAssigned", "Home with provided id does not have any datasource.");

    public static Error DeviceNotFound =>
        Error.NotFound("DeviceNotFound", "Device with provided id not found in the database.");

    public static Error NameAlreadyUsed =>
        Error.Conflict("NameAlreadyUsed", "Provided name has been assigned to another device.");

    public static Error RoomNotFound =>
        Error.NotFound("RoomNotFound", "Room with provided id not found in the database.");
    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Not found operation for device.");
    public static Error InvalidOperationType =>
        Error.NotFound("InvalidOperationType", "Operation is not boolean operation.");
}