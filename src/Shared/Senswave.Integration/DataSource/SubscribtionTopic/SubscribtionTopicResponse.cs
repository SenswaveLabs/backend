using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.Topic;

public record SubscribtionTopicResponse : BaseResponse
{
    public string Topic { get; set; } = string.Empty;
}