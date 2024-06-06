namespace Senswave.Integration.DataSource.ChangeTopic;

public record ChangeTopicRequest
{
    public Guid OldSubscriptionId { get; set; } = Guid.Empty;
    
    public string NewTopic { get; set; } = string.Empty;
}