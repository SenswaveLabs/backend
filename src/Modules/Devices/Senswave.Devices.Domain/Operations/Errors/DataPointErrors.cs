namespace Senswave.Devices.Domain.Operations.Errors;

public static class DataPointErrors
{
    public static Error NotFound => Error.NotFound("DataPointNotFound", "Data point not found.");
}
