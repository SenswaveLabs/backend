
namespace Senswave.Integration.DataSource.Subscription;

using Senswave.Integration.DataSource.Subscription;
public record SubscriptionResponse
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
    public SubscriptionStatusCode StatusCode { get; set; }

    public bool IsFailure()
    {
        return StatusCode == SubscriptionStatusCode.Failure;
    }
}