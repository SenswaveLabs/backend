namespace Senswave.DataSources.Application.Brokers.Clients.GetClientState;

internal sealed class ClientStateErrors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Broker not found.");
    public static Error FailedToGetStatus => Error.NotFound("FailedToGetStatus");
}
