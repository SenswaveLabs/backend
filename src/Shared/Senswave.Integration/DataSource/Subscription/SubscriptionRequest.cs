namespace Senswave.Integration.DataSource.Subscription;

public record SubscriptionRequest
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid BrokerId { get; set; } = Guid.Empty;
    
    public string Topic { get; set; }
}