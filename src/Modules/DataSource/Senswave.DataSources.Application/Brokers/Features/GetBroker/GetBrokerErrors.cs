using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.GetBroker;

internal class GetBrokerErrors
{
    public static Error NotFound = Error.NotFound("BrokerNotFound", "Broker not found");

}
