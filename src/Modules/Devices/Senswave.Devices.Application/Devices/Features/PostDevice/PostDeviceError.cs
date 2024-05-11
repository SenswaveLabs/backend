namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceError
{
    public static Error NameAlreadyUsed => Error.Conflict("NameAlreadyUsed", "Device with provided name has already exists in this home");
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Can not add device to not existing home");
    public static Error BrokerNotAssigned => Error.Conflict("BrokerNotAssigned", "Can not add device to home without assigned broker");
}