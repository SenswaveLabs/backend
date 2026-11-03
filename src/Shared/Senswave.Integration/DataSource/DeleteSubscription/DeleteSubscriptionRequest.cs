namespace Senswave.Integration.DataSource.DeleteSubscription;

/// <summary>Internal compensation request for a subscription created by a failed operation workflow.</summary>
public record DeleteSubscriptionRequest
{
    public Guid SubscriptionId { get; init; }
}
