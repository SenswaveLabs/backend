namespace Senswave.Integration.DataSource.Shared;

public record BaseResponse
{
    public MessageStatusCode MessageStatusCode { get; set; }

    public bool IsFailure()
    {
        return MessageStatusCode == MessageStatusCode.Failure;
    }
}