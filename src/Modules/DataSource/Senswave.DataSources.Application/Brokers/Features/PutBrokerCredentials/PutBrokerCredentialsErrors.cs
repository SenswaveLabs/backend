using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.PutBrokerCredentials;

internal class PutBrokerCredentialsErrors
{
    public static Error NotFound = Error.NotFound("BrokerNotFound", "Broker not found");
}
