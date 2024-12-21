namespace Senswave.Devices.Application.ShareDevices.Features.DeviceSharings;

public static class DeviceSharingsErrors
{
    public static Error DeviceNotFound =>
        Error.NotFound("DeviceNotFound", "Device with provided id not found in the database");
}