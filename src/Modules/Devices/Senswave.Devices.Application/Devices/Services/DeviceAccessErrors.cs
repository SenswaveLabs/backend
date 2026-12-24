namespace Senswave.Devices.Application.Devices.Services;

public static class DeviceAccessErrors
{
    public static readonly Error DeviceNotFound = Error.NotFound("DeviceNotFound", "Device not found.");
    public static readonly Error HomeNotFound = Error.NotFound("HomeNotFound", "Home not found.");
    public static readonly Error AccessDenied = Error.Forbidden("AccessDenied", "User does not have the right to do this");
}
