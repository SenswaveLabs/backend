using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.ChangeTopic;

public record ChangeTopicResponse: BaseInternalResponse
{
    public Guid NewSubsciptionId { get; set;  } = Guid.Empty;
}