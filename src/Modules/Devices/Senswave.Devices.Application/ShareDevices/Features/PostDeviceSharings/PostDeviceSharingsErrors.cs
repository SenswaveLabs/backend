namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public static class PostDeviceSharingsErrors
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound");

    public static Error UserNotFound => Error.NotFound("UserNotFound");

    public static Error NoAccess => Error.Failure("NoAccess");

    public static Error SharingCreationFailed => Error.ServerError("SharingCreationFailed");

    public static Error HomeNotShared => Error.Failure("HomeNotShared");

    public static Error SelfSharing => Error.Failure("SelfSharing");
}