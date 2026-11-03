namespace Senswave.Devices.Application.Devices.Features.GetDevices;

internal static class GetDevicesErrors
{
    public static Error NoAccess => Error.Failure("NoAccess", "No devices found.");
}
