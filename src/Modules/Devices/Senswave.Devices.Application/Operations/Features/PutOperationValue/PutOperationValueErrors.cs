namespace Senswave.Devices.Application.Operations.Features.PutOperationValue;

internal class PutOperationValueErrors
{
    public static Error OperationNotFound => Error.NotFound("OperationNotFound");

    public static Error OperationValueProcessingError => Error.Failure("OperationValueProcessingError", "Failed to prepare message to be send to device.");

    internal static Error FailedToPublishMessage(string message) => Error.Failure("FailedToPublishMessage", $"Failed to publish message to device. Reason: {message}");
}
