namespace Senswave.DataSources.Application.Brokers.Features.StopClient;

internal class StartClientErrors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Broker not found.");
    public static Error ClientIsNotRunning => Error.Failure("ClientIsNotRunning");
}
