namespace Senswave.Devices.Application.Operations.Features.PostOperation;

public class PostOperationErrors
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Home with provided Guid not found");

    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Home does not have default broker");
}