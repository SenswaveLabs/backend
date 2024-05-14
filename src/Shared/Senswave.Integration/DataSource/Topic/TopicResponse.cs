using Senswave.Integration.DataSource.Shared;

namespace Senswave.Integration.DataSource.Topic;

public record TopicResponse: BaseResponse
{
    public string Topic { get; set; } = string.Empty;
}