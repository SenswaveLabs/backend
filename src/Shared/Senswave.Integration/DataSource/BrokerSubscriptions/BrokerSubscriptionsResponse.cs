using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.BrokerSubscriptions;

public record BrokerSubscriptionsResponse : BaseInternalResponse
{
    public List<BrokerSubscription> Subscriptions { get; set; } = [];
}
