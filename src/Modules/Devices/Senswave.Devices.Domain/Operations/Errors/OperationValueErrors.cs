namespace Senswave.Devices.Domain.Operations.Errors;

public static class OperationValueErrors
{
    public static Error NoValues => Error.Failure("OperationHasNoValues", "Operation has no operation values yet.");

    public static Error FailedToSave => Error.ServerError("FailedToSaveOperationValues", "Failed to save operation values.");
}
