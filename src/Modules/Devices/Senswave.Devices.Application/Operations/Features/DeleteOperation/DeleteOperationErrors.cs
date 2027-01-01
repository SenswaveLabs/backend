namespace Senswave.Devices.Application.Operations.Features.DeleteOperation;

public static class DeleteOperationErrors
{
    public static Error OperationNotFound =>
        Error.NotFound("OperationNotFound", "Operation with provided Id not found in the database");
}
