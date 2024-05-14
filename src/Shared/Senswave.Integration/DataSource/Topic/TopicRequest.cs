namespace Senswave.Integration.DataSource.Topic;
/*
 * Message
 * Ask DataSource about the string Topic, having subscriptionId
 */
public record TopicRequest
{
    public Guid SubscriptionId { get; set; } = Guid.Empty; 
}