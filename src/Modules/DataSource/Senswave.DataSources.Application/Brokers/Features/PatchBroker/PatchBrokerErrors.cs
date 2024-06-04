namespace Senswave.DataSources.Application.Brokers.Features.PatchBroker;

internal class PatchBrokerErrors
{
    public static Error NotFound 
        => Error.NotFound("BrokerNotFound", "Broker not found");
    public static Error ConnectionExists 
        => Error.Failure("ConnectionExists", "Connection exists for this broker. First disconnect connection.");
    public static Error NameAlreadyUsed 
        => Error.Conflict("NameAlreadyUsed", "Name already used by other broker.");
    public static Error BrokerAlreadyUsed 
        => Error.Conflict("BrokerAlreadyUsed", "Broker is already used.");
    public static Error ClientNameInUser 
        => Error.Conflict("ClientNameInUse", "Client name is used for this broker, couldn't add new connection due to possible steal session problem.");
}
