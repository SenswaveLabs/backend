namespace Senswave.Integration.DataSource.BrokerSubscriptions;

public record BrokerSubscription
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;

    public string Topic { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}
