
using Senswave.Integration.Shared;

namespace Senswave.Integration.DataSource.CreateSubscription;

public record CreateSubscriptionResponse : BaseInternalResponse
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
    public bool Created { get; set; }
}
