namespace Senswave.Devices.Application.Devices.Features.GetDevice;

public static class GetDeviceErrors
{
    public static Error DeviceNotFound => Error.NotFound("DeviceNotFound", "Device not found.");
}