namespace Senswave.Integration.DataSource.Subscriptions;

public record SubscriptionsResponse
{
    public List<SubscriptionItem> Items { get; init; } = [];
    public int TotalCount { get; init; }
}
