namespace Senswave.Integration.DataSource.Subscription;

/*
 * Message sending to DataSource module to create subscription
 */
public record CreateSubscriptionRequest
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public Guid BrokerId { get; set; } = Guid.Empty;
    
    public string Topic { get; set; }
}