namespace Senswave.Integration.DataSource.Subscription;

using Senswave.Integration.DataSource.Subscription;
using Senswave.Integration.Shared;

public record SubscriptionResponse: BaseResponse
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
}