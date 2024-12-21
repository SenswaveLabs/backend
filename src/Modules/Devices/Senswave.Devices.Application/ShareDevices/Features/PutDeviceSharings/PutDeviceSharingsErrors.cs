namespace Senswave.Devices.Application.ShareDevices.Features.PutDeviceSharings;

public static class PutDeviceSharingsErrors
{
    public static Error FailedToGetHomeUsers => Error.Failure("FailedToGetHomeUsers");
    public static Error DeviceNotFound => Error.NotFound("DeviceNotFound");

    public static Error UserNotFound => Error.NotFound("UserNotFound");

    public static Error NoAccess => Error.Failure("NoAccess");

    public static Error SharingCreationFailed => Error.ServerError("SharingCreationFailed");

    public static Error HomeNotShared => Error.Failure("HomeNotShared");

    public static Error SelfSharing => Error.Failure("SelfSharing");
}