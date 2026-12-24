namespace Senswave.Devices.Domain.Devices;

public static class DeviceErrors
{
    public static Error NotFound => Error.NotFound("DeviceNotFound", "Device not found.");
}
