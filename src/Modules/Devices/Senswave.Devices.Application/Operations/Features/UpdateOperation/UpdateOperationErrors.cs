namespace Senswave.Devices.Application.Operations.Features.UpdateOperation;

public static class UpdateOperationErrors
{
    public static Error OperationNotFound
        => Error.NotFound("OperationNotFound", "Operation not found.");

    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "Home has no data source. Create a data source and link it to the home first.");

    public static Error DataSourceReferenceNotFound
        => Error.NotFound("DataSourceReferenceNotFound", "Data point not found.");
}
