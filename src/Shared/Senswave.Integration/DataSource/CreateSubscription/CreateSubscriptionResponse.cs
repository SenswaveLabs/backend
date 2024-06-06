namespace Senswave.Integration.DataSource.Subscription;
using Senswave.Integration.Shared;

public record CreateSubscriptionResponse : BaseInternalResponse
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
}