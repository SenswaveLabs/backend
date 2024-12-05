namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceError
{
    public static Error FailedToCreate => Error.Failure("FailedToCreate");
    public static Error NoAccess => Error.Failure("NoAccess");
    public static Error NameAlreadyUsed => Error.Conflict("NameAlreadyUsed", "Device with provided name has already exists in this home");
}