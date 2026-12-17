namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBrokerV2;

internal static class DeleteBrokerV2Errors
{
    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "Broker was not found.");

    public static Error FailedToRemoveBroker
        => Error.ServerError("FailedToRemoveBroker", "Failed to remove broker from the database.");
}
