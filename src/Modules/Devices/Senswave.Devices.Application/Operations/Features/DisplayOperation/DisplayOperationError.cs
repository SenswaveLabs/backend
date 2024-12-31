namespace Senswave.Devices.Application.Operations.Features.DisplayOperation;

public static class DisplayOperationError
{
    public static Error OperationNotFound => Error.NotFound("OperationNotFound", "Operation not found");

    public static Error TopicNotFound => Error.NotFound("TopicNotFound", "Topic not found");
}