namespace Senswave.DataSources.Application.Brokers.Features.DeleteBroker;

public static class DeleteBrokerConnectionErrors
{
    public static Error BrokerNotFound 
        => Error.NotFound("BrokerNotFound", "The BrokerConnection with provided Id does not appear in the database");
    public static Error ConnectionExists 
        => Error.Failure("ConnectionExists", "Connection exists for this broker. First disconnect connection.");
    public static Error BrokerIsUsed 
        => Error.Conflict("BrokerIsUsed", "Cannot remove broker used in homes.");
}