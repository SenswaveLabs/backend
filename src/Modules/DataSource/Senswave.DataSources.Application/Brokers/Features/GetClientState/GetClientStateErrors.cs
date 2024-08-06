namespace Senswave.DataSources.Application.Brokers.Features.GetClientState;

internal sealed class GetClientStateErrors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Broker not found.");
    public static Error FailedToGetStatus => Error.NotFound("FailedToGetStatus");
}
