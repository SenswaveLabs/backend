namespace Senswave.DataSources.Application.Connection.Features.ConnectionStatus;

internal sealed class ConnectionStatusErrors
{
    public static Error ConnectionNotFound => Error.NotFound("ConnectionNotFound", "Broker not found.");
}
