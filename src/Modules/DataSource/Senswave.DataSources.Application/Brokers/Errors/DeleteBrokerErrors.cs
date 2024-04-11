using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Application.Brokers.Errors;

public static class DeleteBrokerConnectionErrors
{
    public static Error BrokerNotFound => Error.NotFound("BrokerNotFound",
        "The BrokerConnection with provided Id does not appear in the database");

}