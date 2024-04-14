using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.PostBroker;

public class PostBrokerConnectionErrors
{
    public static Error NameAlreadyUsed => Error.Conflict("NameAlreadyUsed", "Name already used by other broker.");
    public static Error BrokerAlreadyUsed => Error.Conflict("BrokerAlreadyUsed", "Broker is already used.");
}
