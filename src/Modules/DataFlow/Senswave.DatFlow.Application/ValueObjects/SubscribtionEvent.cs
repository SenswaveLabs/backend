namespace Senswave.DataFlow.Domain.ValueObjects;

public class SubscribtionEvent
{
    public DateTime CreatedAtUtc { get; set; }
    public string Payload { get; set; } = string.Empty;
}
