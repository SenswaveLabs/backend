namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteSubscribtionV2;

internal static class DeleteSubscribtionV2Errors
{
    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "Broker was not found.");

    public static Error SubscribtionNotFound
        => Error.NotFound("SubscribtionNotFound", "Subscribtion was not found.");

    public static Error FailedToDeleteSubscribtion
        => Error.ServerError("FailedToDeleteSubscribtion", "Failed to delete subscribtion.");
}
