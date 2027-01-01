namespace Senswave.Integration.DataSource.Subscriptions;

public record SubscriptionItem
{
    public Guid Id { get; init; }
    public string Topic { get; init; } = string.Empty;
}
