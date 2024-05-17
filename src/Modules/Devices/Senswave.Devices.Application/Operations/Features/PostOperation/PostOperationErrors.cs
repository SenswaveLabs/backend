namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationErrors
{
    public static Error DeviceNotFound => Error.NotFound("DeviceNotFound", "Device not found");

    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Home does not have default broker");
}