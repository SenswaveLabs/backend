namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public static class PostDeviceSharingsErrors
{
    public static Error DeviceNotFound =>
        Error.NotFound("DeviceNotFound", "Device with provided id not found in the database");

    public static Error UserNotFound =>
        Error.NotFound("UserNotFound", "User with provided email not found in the database");
}