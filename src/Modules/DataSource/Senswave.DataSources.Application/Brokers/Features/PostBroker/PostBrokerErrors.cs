namespace Senswave.DataSources.Application.Brokers.Features.PostBroker;

public class PostBrokerErrors
{
    public static Error NameAlreadyUsed => Error.Conflict("NameAlreadyUsed", "Name already used by other broker.");
    public static Error BrokerAlreadyUsed => Error.Conflict("BrokerAlreadyUsed", "Broker is already used.");
    public static Error ClientNameInUser => Error.Conflict("ClientNameInUse", "Client name is used for this broker, couldn't add new connection due to possible steal session problem.");
}
