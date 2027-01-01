namespace Senswave.Devices.Application.Devices.Services;

public static class DeviceContentErrors
{
    public static readonly Error OperationNotFound = Error.NotFound("OperationNotFound", "Operation not found.");

    public static readonly Error WidgetNotFound = Error.NotFound("WidgetNotFound", "Widget not found.");

    public static readonly Error FailedToSave =
        Error.ServerError("TransactionError", "Unexpected error occurred. Please try again.");
}
