namespace Senswave.DataSources.Application.Connection.Features.StartConnection;

internal class StartConnectionErrors
{
    public static Error ConnectionNotFound => Error.NotFound("ConnectionNotFound", "Broker not found.");
    public static Error FailedToStopConnection => Error.ServerError("FailedToStopConnection", "Failed to stop connection.");
}
