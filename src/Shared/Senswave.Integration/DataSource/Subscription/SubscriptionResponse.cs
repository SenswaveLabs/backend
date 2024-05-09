namespace Senswave.Integration.DataSource.Access;

public record SubscriptionResponse
{
    public Guid SubscriptionId { get; set; } = Guid.Empty;
    public bool IsCorrect { get; set; } = false;
}