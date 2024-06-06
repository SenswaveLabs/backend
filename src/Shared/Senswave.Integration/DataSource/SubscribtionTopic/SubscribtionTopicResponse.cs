using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.Topic;

public record SubscribtionTopicResponse : BaseInternalResponse
{
    public string Topic { get; set; } = string.Empty;
}