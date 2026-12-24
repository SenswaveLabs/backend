namespace Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

internal static class DisplayDevicesV2Errors
{
    public static Error DeviceParsingFailed(Error? cause) =>
        Error.Failure("DeviceParsingFailed", cause?.Description ?? "Failed to read the device.");
}
