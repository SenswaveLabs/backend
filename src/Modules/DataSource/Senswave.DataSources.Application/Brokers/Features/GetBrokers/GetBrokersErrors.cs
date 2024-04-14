using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Features.GetBrokers;

public static class GetBrokerConnectionsErrors
{
    public static Error NoConnectionsFound => Error.NotFound("NoConnectionsFound", "No connections found.");
}
