using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Errors;

public static class GetBrokerConnectionsErrors
{
    public static Error NoConnectionsFound => Error.NotFound("NoConnectionsFound", "No connections found.");
}
