using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Brokers.GetBroker;

internal class GetBrokerErrors
{
    public static Error NotFound = Error.NotFound("BrokerNotFound", "Broker not found");

}
