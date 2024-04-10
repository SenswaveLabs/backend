using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Domain.BrokerConnections.Errors;

public static class DeleteBrokerConnectionErrors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound",
        "The BrokerConnection with provided Id does not appear in the database");

}