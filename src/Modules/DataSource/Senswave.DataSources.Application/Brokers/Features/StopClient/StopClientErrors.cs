namespace Senswave.DataSources.Application.Brokers.Features.StopClient;

internal class StartClientErrors
{
    public static Error ConnectionNotFound => Error.NotFound("ConnectionNotFound", "Broker not found.");
    public static Error ClientIsNotRunning => Error.Failure("ClientIsNotRunning");
}
