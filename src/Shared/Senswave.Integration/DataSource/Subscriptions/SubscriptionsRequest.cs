namespace Senswave.Integration.DataSource.Subscriptions;
/*
 * Message
 * Ask DataSource about one page of the subscriptions of a broker, ordered by topic
 */
public record SubscriptionsRequest
{
    public Guid BrokerId { get; init; }
    public int Page { get; init; } = 1;
    public int Size { get; init; } = 10;
}
