using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Errors;

public class PostBrokerConnectionErrors
{
    public static Error NameAlreadyUsed => Error.Conflict("NameAlreadyUsed", "Name already used by other broker.");
    public static Error BrokerAlreadyUsed => Error.Conflict("BrokerAlreadyUsed", "Broker is already used.");
}
