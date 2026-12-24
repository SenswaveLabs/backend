namespace Senswave.DataSources.Application.Brokers.Sessions.GetSessionsV2;

public static class GetSessionsV2Errors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Broker not found.");
}
