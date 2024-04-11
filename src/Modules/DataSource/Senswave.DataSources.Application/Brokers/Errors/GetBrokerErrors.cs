using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Errors;

public static class GetBrokerConnectionsErrors
{
    public static Error NoConnectionsFound => Error.NotFound("NoConnectionsFound", "No connections found.");
}
