namespace Senswave.Integration.Homes.DefaultBroker;

public record DefaultBrokerResponse
{
    public Guid DefaultBrokerId { get; set; } = Guid.Empty;
    public bool IsCorrect { get; set; } = false;
}