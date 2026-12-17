namespace Senswave.Integration.DataSource.BrokerSubscriptions;

/// <summary>
/// Asks the DataSources module for all subscriptions of a broker.
/// </summary>
public record BrokerSubscriptionsRequest
{
    public Guid BrokerId { get; set; } = Guid.Empty;
}
