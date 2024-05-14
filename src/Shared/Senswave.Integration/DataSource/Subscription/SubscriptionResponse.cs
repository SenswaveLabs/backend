
using Senswave.Integration.DataSource.Shared;

namespace Senswave.Integration.DataSource.Subscription;

using Senswave.Integration.DataSource.Subscription;
public record SubscriptionResponse: BaseResponse
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
}