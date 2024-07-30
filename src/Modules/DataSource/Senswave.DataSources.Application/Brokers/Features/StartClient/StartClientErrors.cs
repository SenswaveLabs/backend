namespace Senswave.DataSources.Application.Brokers.Features.StartClient;

internal class StartClientErrors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound", "Broker not found.");
    public static Error FailedToStopConnection => Error.ServerError("FailedToStopClient", "Failed to stop client.");
    public static Error ClientIsRunning => Error.ServerError("ClientIsRunning", "First stop client.");
    public static Error FailedToStartSession => Error.Failure("FailedToStartSession");
}
