namespace Senswave.DataSources.Application.Connection.Features.StopConnection;

internal class StopConnectionErrors
{
    public static Error ConnectionNotFound => Error.NotFound("ConnectionNotFound","Broker not found.");
}
