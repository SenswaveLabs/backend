namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBroker;

public static class DeleteBrokerConnectionErrors
{
    public static Error FailedToRemoveBroker
        => Error.ServerError("FailedToRemoveBroker", "Failed to remove broker from the database.");
    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "The BrokerConnection with provided Id does not appear in the database");
    public static Error FailedToStopClient
        => Error.ServerError("FailedToStopClient", "Failed to stop the client of the broker.");
}
