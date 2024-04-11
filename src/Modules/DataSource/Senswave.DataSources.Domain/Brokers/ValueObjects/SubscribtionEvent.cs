using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.ValueObjects;

public class SubscribtionEvent 
{
    public Subscribtion Subscribtion { get; set; }
    public string Payload { get; set; } = string.Empty;
    public DateTime ReceivedAtUtc { get; set; }
}
