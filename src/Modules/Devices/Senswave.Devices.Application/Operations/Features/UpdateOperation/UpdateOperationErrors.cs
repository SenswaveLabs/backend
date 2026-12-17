namespace Senswave.Devices.Application.Operations.Features.UpdateOperation;

public static class UpdateOperationErrors
{
    public static Error OperationNotFound
        => Error.NotFound("OperationNotFound", "Operation not found.");

    public static Error BrokerNotFound
        => Error.NotFound("BrokerNotFound", "Home does not have default broker.");

    public static Error DataSourceReferenceNotFound
        => Error.NotFound("DataSourceReferenceNotFound", "Data point not found.");

    public static Error OneDataSourceAllowed
        => Error.Validation("OneDataSourceAllowed", "Send either dataSourceReferenceId or topic, not both.");
}
