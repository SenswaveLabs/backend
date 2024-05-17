namespace Senswave.Integration.Shared;

public record BaseResponse
{
    public InternalRequestStatus MessageStatusCode { get; set; }

    public bool IsFailure => MessageStatusCode == InternalRequestStatus.Failure;
}