namespace Senswave.Devices.Application.Devices.Services;

public static class DeviceAccessErrors
{
    public static readonly Error NoAccess = Error.NotFound("UserHasNoAccessToDevice", "User does not have access to this device.");
}
